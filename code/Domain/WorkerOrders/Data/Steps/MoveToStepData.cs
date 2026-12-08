using Godot;

[GlobalClass]
public partial class MoveToStepData : TaskStepData
{
    /// <summary>true: se coloca en una celda vecina. false: va al centro de la celda objetivo.</summary>
    [Export]
    public bool StopAdjacent {get; set;} = true;
}