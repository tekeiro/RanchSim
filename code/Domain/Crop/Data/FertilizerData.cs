using Godot;

[GlobalClass]
public partial class FertilizerData : ItemData
{
    /// <summary>Nutrientes que aporta una unidad.</summary>
    [Export] public int NutrientAmount { get; set; } = 100;
}