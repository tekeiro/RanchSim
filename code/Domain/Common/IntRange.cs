using Godot;

[GlobalClass]
public partial class IntRange : Resource
{
    [Export] public int Min { get; set; } = 0;
    [Export] public int Max { get; set; } = 1;

    public bool Contains(int value) => value >= Min && value <= Max;
    public int Clamp(int value) => Mathf.Clamp(value, Min, Max);

    public int RandomValue(RandomNumberGenerator rng) => rng.RandiRange(Min, Max);
}