using Godot;


[GlobalClass]
public partial class WorkerTaskData : GameData
{
    [Export]
    public TaskType Type {get; set;}

    [Export]
    public Godot.Collections.Array<Jobs> JobsAllowed = new();

    [Export]
    public Godot.Collections.Array<TaskStepData> Steps = new();
}