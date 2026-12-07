using Godot;

[GlobalClass]
public partial class WorkStepData : TaskStepData
{
    [Export]
    public WorkStepActions Action {get; set;} 

    [Export]
    public int MinsDuration {get; set;}

    [Export]
    public string AnimName {get; set;}

    [Export]
    public int ParamIndex {get; set;} = -1;
    
}