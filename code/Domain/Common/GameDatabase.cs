using Godot;

[GlobalClass]
public partial class GameDatabase : Resource
{
	[Export]
	public Godot.Collections.Array<JobData> Jobs {get; set;} = new();

	[Export]
	public WorkerNamesData WorkerNamesData {get; set;} = null;

	[Export]
	public Godot.Collections.Array<CropData> Crops {get; set;} = new();

	[Export]
	public Godot.Collections.Array<SeedData> Seeds {get; set;} = new();

	[Export]
	public Godot.Collections.Array<ProduceData> CropProduces {get; set;} = new();

	[Export]
	public Godot.Collections.Array<ThreatData> Threats {get; set;} = new();

	[Export]
	public Godot.Collections.Array<TreatmentData> Treatments {get; set;} = new();

	[Export]
	public Godot.Collections.Array<FertilizerData> Fertilizers {get; set;} = new();

	[Export]
	public Godot.Collections.Array<WorkerTaskData> Tasks {get; set;} = new();
	
}
