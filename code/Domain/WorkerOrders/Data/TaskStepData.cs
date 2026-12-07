using Godot;

[GlobalClass]
public abstract partial class TaskStepData : Resource
{
    [Export]
    public int EnergyDecrement {get; set;}
}