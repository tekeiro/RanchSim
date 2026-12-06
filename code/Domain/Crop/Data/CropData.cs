using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class CropData : GameData
{
    [Export]
    public int BaseGrowthPerHour {get; set;}

    [Export]
    public int WaterUsePerHour {get; set;}

    [Export]
    public int NutrientUsePerHour {get; set;}

    [Export]
    public IntRange MoistureOptimal {get; set;}

    [Export]
    public IntRange NutrientOptimal {get; set;}

    [Export]
    public Godot.Collections.Array<CropStage> Stages {get; set;} = new();

    [Export]
    public Godot.Collections.Dictionary<ThreatType, int> ThreatResistance {get; set;} = new();

    [Export]
    public Godot.Collections.Array<Season> AllowedToGrowth {get; set;} = new();

    [Export]
    public IntRange BaseYield {get; set;}

    [Export]
    public Texture2D DeadSprite {get; set;} = null;

    [Export]
    public int OverripePenaltyPerDay {get; set;} = 0;

    [Export]
    public int OverripeNeglectPerDay {get; set;} = 0;

    [Export]
    public int MaxDaysReady {get; set;} = 0;

    [Export] 
    public ProduceData Produce { get; set; } = null!;


    public int GetThreatResistance(ThreatType threat)
    {
        return ThreatResistance.GetValueOrDefault(threat, 0);
    }


}
