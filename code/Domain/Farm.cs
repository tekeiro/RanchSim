using Godot;
using System;

public partial class Farm : Node
{
	private RandomNumberGenerator rng = new RandomNumberGenerator();

	
	[Export]
	public ulong Seed 
	{
		get => rng.Seed;
		set => rng.Seed = value;
	}

	[Export]
	public GameDatabase database = null;


	public GameDatabase Database => database;

	public WorkerSystem WorkerSystem {get; private set; } = null!;
	public TimeSystem TimeSystem { get; private set; } = null!;
	public EconomicsSystem Economics {get; private set;} = null!;
	public MapSystem MapSystem {get; private set;} = null!;
	public CropSystem CropSystem { get; private set; } = null!;
	public WorkerTaskSystem TaskSystem {get; private set;} = null!;

	/// <summary>
	/// Create a child RandomNumberGenerator for each system
	/// </summary>
	/// <returns>RandomNumberGenerator with a child seed</returns>
	private RandomNumberGenerator Fork() => new() { Seed = rng.Randi() | ((ulong)rng.Randi() << 32) };


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		TimeSystem = new TimeSystem();
		Economics = new EconomicsSystem(GameConstants.INITIAL_MONEY);
		MapSystem = new MapSystem();

		var jobsCatalog = new Catalog<JobData>(database.Jobs);

		WorkerSystem = new WorkerSystem(database.WorkerNamesData,
			jobsCatalog, Fork(), Economics, TimeSystem, MapSystem);
		CropSystem = new CropSystem(database, Fork(), TimeSystem);
		
		TaskSystem = new WorkerTaskSystem(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		TimeSystem.Advance(delta);
		WorkerSystem.Tick(TimeSystem.GameDeltaMinutes);
	}
	
}
