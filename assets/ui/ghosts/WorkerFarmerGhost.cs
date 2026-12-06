using Godot;
using System;

public partial class WorkerFarmerGhost : Sprite2D
{
	private Worker worker;

	public void Init(Worker _worker)
	{
		worker = _worker;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (worker != null && worker.Job != null)
		{
			if (worker.Genre == Genre.Male)
				Texture = worker.Job.MaleIdleDownPose;
			else if (worker.Genre == Genre.Female)
				Texture = worker.Job.FemaleIdleDownPose;
		}
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
