using Godot;

[GlobalClass]
public partial class GameDatabase : Resource
{
	[Export]
	public Godot.Collections.Array<JobData> Jobs {get; set;} = new();

	[Export]
	public WorkerNamesData WorkerNamesData {get; set;} = null;
	
}
