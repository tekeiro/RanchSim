using System;
using System.Collections.Generic;
using Godot;
using static GameConstants;

public class FarmPlot
{
    public Vector2I Cell { get; }

    private CropData? crop = null;
    private QualityTracker qualityTracker = new();
    private int daysReady = 0;

    // Care acumulado del día en curso (penalización por cosechar tarde)
    private long careSumToday = 0;
    private int careHoursToday = 0;

    private readonly Dictionary<ThreatType, int> threatSeverity = new();
    private readonly Dictionary<ThreatType, ActiveTreatment> activeTreatments = new();

    private readonly List<FarmPlotEvent> pendingEvents = new();
    private NeedsLevel reportedWaterLevel = NeedsLevel.Ok;
    private NeedsLevel reportedNutrientLevel = NeedsLevel.Ok;

    // ===================== ESTADO =====================
    public int Moisture { get; private set; } = 0;
    public int Nutrient { get; private set; } = 0;
    public NeedsLevel WaterLevel { get; private set; } = NeedsLevel.Ok;
    public NeedsLevel NutrientLevel { get; private set; } = NeedsLevel.Ok;

    public int StageIndex { get; private set; } = 0;
    public int GrowthPoints { get; private set; } = 0;
    public int Health { get; private set; } = 0;
    public int LastCare { get; private set; } = 0;

    public CropData? Crop => crop;
    public bool HasCrop => crop != null;
    public bool IsDead => HasCrop && Health <= 0;
    public bool IsAlive => HasCrop && Health > 0;
    public bool IsReadyToHarvest => IsAlive && StageIndex >= crop!.Stages.Count - 1;
    public bool IsGrowing => IsAlive && !IsReadyToHarvest;
    public CropStage? CurrentStage => HasCrop ? crop!.Stages[StageIndex] : null;

    public Quality Quality => qualityTracker.GetQuality();
    public int QualityPoints => qualityTracker.GetQualityPoints();

    public IReadOnlyDictionary<ThreatType, int> Threats => threatSeverity;
    public IEnumerable<ActiveTreatment> ActiveTreatments => activeTreatments.Values;

    public event Action<FarmPlot> PlotChanged;

    public FarmPlot(Vector2I cell)
    {
        Cell = cell;
    }

    public int GetThreatSeverity(ThreatType threat) => threatSeverity.GetValueOrDefault(threat, 0);
    public bool HasThreat(ThreatType threat) => threatSeverity.ContainsKey(threat);
    public bool IsProtectedAgainst(ThreatType threat) => activeTreatments.ContainsKey(threat);

    public int GetOptimalMaxWater() => HasCrop ? crop!.MoistureOptimal.Max : STAT_MAX;
    public int GetOptimalMaxNutrient() => HasCrop ? crop!.NutrientOptimal.Max : STAT_MAX;


    // ===================== CICLO DE VIDA =====================
    public bool Plant(CropData newCrop)
    {
        if (HasCrop) return false;

        crop = newCrop;
        Health = STAT_MAX;
        StageIndex = 0;
        GrowthPoints = 0;
        qualityTracker = new();
        daysReady = 0;
        ResetDailyCare();

        UpdateNeedLevels();   // el rango óptimo ha cambiado
        AddEvent(FarmPlotEventType.Planted);
        PlotChanged?.Invoke(this);
        return true;
    }

    public ItemStack? Harvest(RandomNumberGenerator rng)
    {
        if (!IsReadyToHarvest) return null;

        int qualityPoints = qualityTracker.GetQualityPoints();
        int amount = RollYield(crop!.BaseYield, qualityPoints, rng);
        var stack = new ItemStack(crop.Produce, amount, QualityTracker.FromPoints(qualityPoints));

        RemoveCrop();
        PlotChanged?.Invoke(this);
        return stack;
    }

    public bool ClearDeadCrop()
    {
        if (!IsDead) return false;
        RemoveCrop();
        PlotChanged?.Invoke(this);
        return true;
    }

    private void RemoveCrop()
    {
        crop = null;
        Health = 0;
        StageIndex = 0;
        GrowthPoints = 0;
        LastCare = 0;
        qualityTracker = new();
        daysReady = 0;
        ResetDailyCare();

        // Plagas y hongos son de la planta: se van con ella. Las malas hierbas se quedan en el suelo.
        threatSeverity.Remove(ThreatType.Pest);
        threatSeverity.Remove(ThreatType.Fungus);

        UpdateNeedLevels();
        AddEvent(FarmPlotEventType.Emptied);
        PlotChanged?.Invoke(this);
    }


    // ===================== ACCIONES DE LOS GRANJEROS =====================
    public void ApplyWater(int amount)
    {
        Moisture = ClampStat(Moisture + amount);
        UpdateNeedLevels();
        PlotChanged?.Invoke(this);
    }

    public void ApplyNutrients(int amount)
    {
        Nutrient = ClampStat(Nutrient + amount);
        UpdateNeedLevels();
        PlotChanged?.Invoke(this);
    }

    public void ApplyTreatment(TreatmentData treatment)
    {
        var target = treatment.Target;

        if (threatSeverity.TryGetValue(target, out int severity))
        {
            int newSeverity = severity - treatment.SeverityReduction;
            if (newSeverity <= 0)
            {
                threatSeverity.Remove(target);
                AddEvent(FarmPlotEventType.ThreatCured, target);
            }
            else
            {
                threatSeverity[target] = newSeverity;
            }
        }

        // Un tratamiento activo por amenaza: el nuevo sustituye al anterior y reinicia los días
        activeTreatments[target] = new ActiveTreatment(treatment);
        PlotChanged?.Invoke(this);
    }


    // ===================== AMENAZAS (las llama CropSystem) =====================
    /// <summary>Intenta que aparezca una amenaza. Devuelve false si no es posible.</summary>
    public bool TryInfest(ThreatType threat, int severity)
    {
        if (IsProtectedAgainst(threat)) return false;
        if (HasThreat(threat)) return false;
        // Plagas y hongos necesitan una planta viva; las malas hierbas salen en cualquier suelo
        if (threat != ThreatType.Weed && !IsAlive) return false;

        threatSeverity[threat] = ClampStat(severity);
        AddEvent(FarmPlotEventType.ThreatAppeared, threat);
        PlotChanged?.Invoke(this);
        return true;
    }

    /// <summary>Empeora una amenaza ya instalada (no hace nada si está protegida).</summary>
    public void WorsenThreat(ThreatType threat, int amount)
    {
        if (amount <= 0 || IsProtectedAgainst(threat)) return;
        if (threatSeverity.TryGetValue(threat, out int severity))
        {
            threatSeverity[threat] = ClampStat(severity + amount);
            PlotChanged?.Invoke(this);
        }
    }


    // ===================== SIMULACIÓN =====================
    public void OnHourPassed(IReadOnlyDictionary<ThreatType, ThreatData> threats)
    {
        if (!IsAlive)
        {
            // Suelo vacío o con planta muerta: solo se evapora
            Moisture = ClampStat(Moisture - SOIL_EVAPORATION_PER_HOUR);
            UpdateNeedLevels();
            PlotChanged?.Invoke(this);
            return;
        }

        ConsumeResources();
        UpdateNeedLevels();

        int waterFactor = NeedFactor(Moisture, crop!.MoistureOptimal);
        int nutrientFactor = NeedFactor(Nutrient, crop.NutrientOptimal);

        ApplyHourlyDamage(threats, waterFactor, nutrientFactor);
        if (!IsAlive) {
            PlotChanged?.Invoke(this);
            return;
        }

        // B2: media de los factores
        int care = (waterFactor + nutrientFactor + Health) / 3;
        LastCare = care;
        qualityTracker.Score(care);
        careSumToday += care;
        careHoursToday++;

        if (care >= HEALTH_REGEN_MIN_CARE)
            Health = ClampStat(Health + HEALTH_REGEN_PER_HOUR);

        Grow(care);
        PlotChanged?.Invoke(this);
    }

    public void OnDayPassed()
    {
        TickTreatments();

        if (IsReadyToHarvest)
        {
            daysReady++;

            int avgCareToday = careHoursToday > 0 ? (int)(careSumToday / careHoursToday) : 0;
            int penalty = crop!.OverripePenaltyPerDay
                        + IntMath.PerMil(crop.OverripeNeglectPerDay, STAT_MAX - avgCareToday);
            qualityTracker.AddPenalty(penalty);

            if (crop.MaxDaysReady > 0 && daysReady > crop.MaxDaysReady)
                Kill();   // se pudre
        }

        ResetDailyCare();
        PlotChanged?.Invoke(this);
    }

    public void OnSeasonPassed(Season newSeason)
    {
        if (IsAlive && !crop!.AllowedToGrowth.Contains(newSeason)) 
        {
            Kill();
            PlotChanged?.Invoke(this);
        }
    }


    // ===================== SIMULACIÓN: DETALLES =====================
    private void ConsumeResources()
    {
        int waterUse = crop!.WaterUsePerHour;
        int nutrientUse = crop.NutrientUsePerHour;

        // Las malas hierbas roban recursos: hasta el doble con severidad 1000
        int weeds = GetThreatSeverity(ThreatType.Weed);
        waterUse += IntMath.PerMil(waterUse, weeds);
        nutrientUse += IntMath.PerMil(nutrientUse, weeds);

        // Efectos adversos de los tratamientos activos
        foreach (var treatment in activeTreatments.Values)
        {
            waterUse = IntMath.ApplyPercent(waterUse, treatment.Data.WaterUseModifierPercent);
            nutrientUse = IntMath.ApplyPercent(nutrientUse, treatment.Data.NutrientUseModifierPercent);
        }

        Moisture = ClampStat(Moisture - waterUse);
        Nutrient = ClampStat(Nutrient - nutrientUse);
    }

    private void ApplyHourlyDamage(IReadOnlyDictionary<ThreatType, ThreatData> threats, int waterFactor, int nutrientFactor)
    {
        int damage = 0;

        foreach (var (type, severity) in threatSeverity)
        {
            if (threats.TryGetValue(type, out var data))
                damage += IntMath.PerMil(data.HealthDamagePerHour, severity);
        }

        if (WaterLevel == NeedsLevel.Below)
            damage += IntMath.PerMil(DROUGHT_DAMAGE_PER_HOUR, STAT_MAX - waterFactor);

        if (NutrientLevel == NeedsLevel.Over)
            damage += IntMath.PerMil(NUTRIENT_BURN_DAMAGE_PER_HOUR, STAT_MAX - nutrientFactor);

        if (damage > 0) Damage(damage);
    }

    private void Grow(int care)
    {
        if (IsReadyToHarvest) return;

        GrowthPoints += IntMath.PerMil(crop!.BaseGrowthPerHour, care);

        var stage = crop.Stages[StageIndex];
        if (GrowthPoints < stage.GrowPointsToAdvance) return;

        GrowthPoints -= stage.GrowPointsToAdvance;
        StageIndex++;
        AddEvent(FarmPlotEventType.Grown);

        if (IsReadyToHarvest)
        {
            GrowthPoints = 0;
            daysReady = 0;
            AddEvent(FarmPlotEventType.ReadyToHarvest);
        }
    }

    private void TickTreatments()
    {
        List<ThreatType>? expired = null;

        foreach (var (target, treatment) in activeTreatments)
        {
            if (IsAlive && treatment.Data.HealthPenaltyPerDay > 0)
                Damage(treatment.Data.HealthPenaltyPerDay);

            treatment.DecrementDay();
            if (treatment.IsExpired)
                (expired ??= new()).Add(target);
        }

        if (expired != null)
            foreach (var target in expired) activeTreatments.Remove(target);
    }

    private void Damage(int amount)
    {
        if (!IsAlive) return;
        Health = ClampStat(Health - amount);
        if (Health == 0) OnDied();
    }

    private void Kill()
    {
        if (!IsAlive) return;
        Health = 0;
        OnDied();
    }

    private void OnDied()
    {
        UpdateNeedLevels();   // una planta muerta ya no necesita agua ni abono
        AddEvent(FarmPlotEventType.Dead);
    }

    private void ResetDailyCare()
    {
        careSumToday = 0;
        careHoursToday = 0;
    }


    // ===================== NECESIDADES =====================
    private void UpdateNeedLevels()
    {
        if (!IsAlive)
        {
            WaterLevel = NeedsLevel.Ok;
            NutrientLevel = NeedsLevel.Ok;
            return;
        }
        WaterLevel = Classify(Moisture, crop!.MoistureOptimal);
        NutrientLevel = Classify(Nutrient, crop.NutrientOptimal);
    }

    private static NeedsLevel Classify(int value, IntRange range)
        => value < range.Min ? NeedsLevel.Below
         : value > range.Max ? NeedsLevel.Over
         : NeedsLevel.Ok;

    /// <summary>1000 dentro del rango; fuera, baja según la distancia al rango.</summary>
    private static int NeedFactor(int value, IntRange range)
    {
        int distance = value < range.Min ? range.Min - value
                     : value > range.Max ? value - range.Max
                     : 0;
        return Math.Max(0, STAT_MAX - distance * CARE_PENALTY_PER_POINT_OUT_OF_RANGE);
    }

    private static int RollYield(IntRange yield, int qualityPoints, RandomNumberGenerator rng)
    {
        int span = yield.Max - yield.Min;
        int center = yield.Min + IntMath.PerMil(span, qualityPoints);
        int spread = span * YIELD_SPREAD_PERCENT / 100;
        int roll = center + rng.RandiRange(-spread, spread);
        return Math.Clamp(roll, yield.Min, yield.Max);
    }

    private static int ClampStat(int value) => Math.Clamp(value, 0, STAT_MAX);


    // ===================== EVENTOS =====================
    private void AddEvent(FarmPlotEventType type, ThreatType? threat = null)
        => pendingEvents.Add(new FarmPlotEvent(type, this, threat));

    /// <summary>Devuelve los eventos nuevos desde la última llamada y vacía la lista.</summary>
    public IReadOnlyList<FarmPlotEvent> DrainEvents()
    {
        if (WaterLevel != reportedWaterLevel)
        {
            pendingEvents.Add(new FarmPlotEvent(WaterEventFor(WaterLevel), this, null));
            reportedWaterLevel = WaterLevel;
        }
        if (NutrientLevel != reportedNutrientLevel)
        {
            pendingEvents.Add(new FarmPlotEvent(NutrientEventFor(NutrientLevel), this, null));
            reportedNutrientLevel = NutrientLevel;
        }

        if (pendingEvents.Count == 0) return Array.Empty<FarmPlotEvent>();

        var result = pendingEvents.ToArray();
        pendingEvents.Clear();
        return result;
    }

    private static FarmPlotEventType WaterEventFor(NeedsLevel level) => level switch
    {
        NeedsLevel.Below => FarmPlotEventType.NeedsWater,
        NeedsLevel.Over  => FarmPlotEventType.TooMuchWater,
        _                => FarmPlotEventType.WaterOk,
    };

    private static FarmPlotEventType NutrientEventFor(NeedsLevel level) => level switch
    {
        NeedsLevel.Below => FarmPlotEventType.NeedsNutrient,
        NeedsLevel.Over  => FarmPlotEventType.TooMuchNutrient,
        _                => FarmPlotEventType.NutrientOk,
    };
}