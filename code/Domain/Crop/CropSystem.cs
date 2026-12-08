using System;
using System.Collections.Generic;
using Godot;
using static GameConstants;

public class CropSystem
{
    private static readonly Vector2I[] NeighborOffsets =
        { Vector2I.Up, Vector2I.Down, Vector2I.Left, Vector2I.Right };

    private readonly Dictionary<Vector2I, FarmPlot> plots = new();
    private readonly Dictionary<ThreatType, ThreatData> threats = new();
    private readonly RandomNumberGenerator rng;
    private readonly TimeSystem timeSystem;

    // Buffers reutilizables para no crear listas cada día
    private readonly List<FarmPlotEvent> eventBuffer = new();
    private readonly List<(FarmPlot Plot, ThreatType Threat, int Severity)> newInfections = new();
    private readonly List<ThreatType> threatKeysBuffer = new();

    public event Action<FarmPlotEvent>? PlotEvent;
    public event Action<Vector2I, FarmPlot> PlotAdded;
    public event Action<Vector2I, FarmPlot> PlotRemoved;

    public IReadOnlyDictionary<Vector2I, FarmPlot> Plots => plots.AsReadOnly();

    public CropSystem(GameDatabase database, RandomNumberGenerator rng, TimeSystem timeSystem)
    {
        this.rng = rng;
        this.timeSystem = timeSystem;

        foreach (var threat in database.Threats)
        {
            if (!threats.TryAdd(threat.Threat, threat))
                GD.PushError($"CropSystem: ThreatData duplicado para {threat.Threat} ({threat.ResourcePath})");
        }

        timeSystem.HourPassed += OnHourPassed;
        timeSystem.DayPassed += OnDayPassed;
        timeSystem.SeasonPassed += OnSeasonPassed;
    }

    public FarmPlot? GetPlot(Vector2I cell) => plots.GetValueOrDefault(cell);
    public bool HasPlot(Vector2I cell) => plots.ContainsKey(cell);


    // ===================== ACCIONES =====================
    public bool Till(Vector2I cell)
    {
        if (plots.ContainsKey(cell)) return false;
        plots[cell] = new FarmPlot(cell);
        PlotAdded?.Invoke(cell, plots[cell]);
        return true;
    }

    public bool Plant(Vector2I cell, CropData crop)
    {
        if (!plots.TryGetValue(cell, out var plot)) return false;
        if (!crop.AllowedToGrowth.Contains(timeSystem.Now.Season)) return false;

        bool planted = plot.Plant(crop);
        EmitEvents(plot);
        return planted;
    }

    public bool Plant(Vector2I cell, SeedData seed) => Plant(cell, seed.Crop);

    public ItemStack? Harvest(Vector2I cell)
    {
        if (!plots.TryGetValue(cell, out var plot)) return null;

        var result = plot.Harvest(rng);
        EmitEvents(plot);
        return result;
    }

    public bool ClearDead(Vector2I cell)
    {
        if (!plots.TryGetValue(cell, out var plot)) return false;

        bool cleared = plot.ClearDeadCrop();
        EmitEvents(plot);
        return cleared;
    }

    /// <summary>Riega hasta el máximo del rango óptimo.</summary>
    public void Water(Vector2I cell)
    {
        if (!plots.TryGetValue(cell, out var plot) || !plot.IsAlive) return;

        int missing = plot.GetOptimalMaxWater() - plot.Moisture;
        if (missing <= 0) return;

        plot.ApplyWater(missing);
        EmitEvents(plot);
    }

    /// <summary>
    /// Abona hasta llegar al máximo del rango óptimo (puede pasarse por usar unidades enteras).
    /// Devuelve las unidades gastadas, para descontarlas del inventario.
    /// </summary>
    public int ApplyFertilizer(Vector2I cell, FertilizerData fertilizer)
    {
        if (!plots.TryGetValue(cell, out var plot) || !plot.IsAlive) return 0;
        if (fertilizer.NutrientAmount <= 0) return 0;

        int missing = plot.GetOptimalMaxNutrient() - plot.Nutrient;
        if (missing <= 0) return 0;

        int units = (missing + fertilizer.NutrientAmount - 1) / fertilizer.NutrientAmount; // redondeo hacia arriba
        plot.ApplyNutrients(units * fertilizer.NutrientAmount);
        EmitEvents(plot);
        return units;
    }

    public bool ApplyTreatment(Vector2I cell, TreatmentData treatment)
    {
        if (!plots.TryGetValue(cell, out var plot)) return false;

        plot.ApplyTreatment(treatment);
        EmitEvents(plot);
        return true;
    }


    // ===================== TIEMPO =====================
    private void OnHourPassed(GameTimestamp now)
    {
        foreach (var plot in plots.Values)
            plot.OnHourPassed(threats);

        EmitAllEvents();
    }

    private void OnDayPassed(GameTimestamp now)
    {
        foreach (var plot in plots.Values)
            plot.OnDayPassed();

        UpdateThreats(now.Season);
        EmitAllEvents();
    }

    private void OnSeasonPassed(GameTimestamp now)
    {
        foreach (var plot in plots.Values)
            plot.OnSeasonPassed(now.Season);

        EmitAllEvents();
    }


    // ===================== AMENAZAS =====================
    private void UpdateThreats(Season season)
    {
        // 1) Las amenazas instaladas empeoran
        foreach (var plot in plots.Values)
        {
            threatKeysBuffer.Clear();
            threatKeysBuffer.AddRange(plot.Threats.Keys);   // copia: no se modifica mientras se recorre

            foreach (var type in threatKeysBuffer)
            {
                if (!threats.TryGetValue(type, out var data)) continue;
                plot.WorsenThreat(type, ApplyResistance(data.SeverityGrowthPerDay, plot, type));
            }
        }

        // 2) Se calculan las infecciones nuevas SIN aplicarlas (para que no salten varias parcelas el mismo día)
        newInfections.Clear();

        foreach (var plot in plots.Values)
        {
            foreach (var data in threats.Values)
            {
                if (plot.HasThreat(data.Threat))
                {
                    TrySpread(plot, data);
                }
                else if (!plot.IsProtectedAgainst(data.Threat)
                         && Roll(ThreatChance(plot, data, season)))
                {
                    newInfections.Add((plot, data.Threat, data.InitialSeverity));
                }
            }
        }

        // 3) Se aplican. TryInfest ya descarta protegidas, repetidas o sin planta viva.
        foreach (var (plot, threat, severity) in newInfections)
            plot.TryInfest(threat, severity);
    }

    private void TrySpread(FarmPlot source, ThreatData data)
    {
        if (data.SpreadChance <= 0) return;

        foreach (var offset in NeighborOffsets)
        {
            if (!plots.TryGetValue(source.Cell + offset, out var neighbor)) continue;
            if (neighbor.HasThreat(data.Threat) || neighbor.IsProtectedAgainst(data.Threat)) continue;

            if (Roll(ApplyResistance(data.SpreadChance, neighbor, data.Threat)))
                newInfections.Add((neighbor, data.Threat, data.InitialSeverity));
        }
    }

    /// <summary>Probabilidad (‰) de que aparezca la amenaza hoy en esta parcela.</summary>
    private static int ThreatChance(FarmPlot plot, ThreatData data, Season season)
    {
        int chance = data.BaseChance;
        chance = IntMath.ApplyPercent(chance, data.GetSeasonModifierPercentage(season));
        chance = IntMath.ApplyPercent(chance, LocalModifierPercent(plot, data.Threat));
        return ApplyResistance(chance, plot, data.Threat);
    }

    /// <summary>Condiciones de la parcela que favorecen una amenaza.</summary>
    private static int LocalModifierPercent(FarmPlot plot, ThreatType threat) => threat switch
    {
        ThreatType.Fungus when plot.WaterLevel == NeedsLevel.Over => OVERWATER_FUNGUS_BONUS_PERCENT,
        ThreatType.Weed when plot.NutrientLevel == NeedsLevel.Over => OVERNUTRIENT_WEED_BONUS_PERCENT,
        _ => 0,
    };

    /// <summary>Reduce un valor según la resistencia del cultivo (1000 = inmune). Sin cultivo, sin resistencia.</summary>
    private static int ApplyResistance(int value, FarmPlot plot, ThreatType threat)
    {
        int resistance = plot.Crop?.GetThreatResistance(threat) ?? 0;
        return IntMath.PerMil(value, STAT_MAX - resistance);
    }

    private bool Roll(int chancePerMil) => chancePerMil > 0 && rng.RandiRange(0, 999) < chancePerMil;


    // ===================== EVENTOS =====================
    private void EmitEvents(FarmPlot plot)
    {
        foreach (var e in plot.DrainEvents())
            PlotEvent?.Invoke(e);
    }

    private void EmitAllEvents()
    {
        // Se recogen primero y se emiten después: si un suscriptor llama a Till()
        // no se modifica el diccionario mientras se recorre.
        foreach (var plot in plots.Values)
            eventBuffer.AddRange(plot.DrainEvents());

        foreach (var e in eventBuffer)
            PlotEvent?.Invoke(e);

        eventBuffer.Clear();
    }
}