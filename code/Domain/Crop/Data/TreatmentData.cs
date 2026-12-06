using Godot;

[GlobalClass]
public partial class TreatmentData : ItemData
{
    
    [Export]
    public ThreatType Target {get; set;}

    [Export]
    public int SeverityReduction {get; set;} = 0;

    [Export]
    public int ProtectionDays {get; set;} = 0;

    [Export]
    public int HealthPenaltyPerDay {get; set;} = 0;

    [Export]
    public int WaterUseModifierPercent {get; set;} = 0;

    [Export]
    public int NutrientUseModifierPercent {get; set;} = 0;

}