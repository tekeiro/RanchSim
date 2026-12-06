using System.Collections.Generic;
using System.Numerics;
using Godot;

[GlobalClass]
public partial class ThreatData : GameData
{
    
    [Export] public ThreatType Threat { get; set; }

    /// <summary>Probabilidad base de aparecer, en ‰ por parcela y día.</summary>
    [Export] public int BaseChance { get; set; } = 0;

    /// <summary>Severidad con la que aparece.</summary>
    [Export] public int InitialSeverity { get; set; } = 100;

    /// <summary>Cuánto empeora cada día si no se trata.</summary>
    [Export] public int SeverityGrowthPerDay { get; set; } = 0;

    /// <summary>Daño a la salud por hora con severidad 1000 (se escala con la severidad).</summary>
    [Export] public int HealthDamagePerHour { get; set; } = 0;

    /// <summary>Probabilidad de contagiar a cada vecino, en ‰ por día.</summary>
    [Export] public int SpreadChance { get; set; } = 0;

    /// <summary>Modificador por estación en % (+50 = +50 %, -100 = imposible).</summary>
    [Export] public Godot.Collections.Dictionary<Season, int> SeasonModifier { get; set; } = new();

    public int GetSeasonModifierPercentage(Season season)
        => SeasonModifier.GetValueOrDefault(season, 0);
        
}

