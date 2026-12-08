using Godot;

[GlobalClass]
public partial class SeedData : ItemData
{

    [Export]
    public Godot.Collections.Array<Season> AllowedSeasons {get; set;} = new();

    [Export] 
    public CropData Crop { get; set; } = null!;


    public bool IsAllowedInSeason(Season season)
    {
        return AllowedSeasons.Contains(season);
    }

}