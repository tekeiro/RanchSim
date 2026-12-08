using Godot;
using System;
using System.Collections.Generic;

public partial class WorkersController : Node2D
{

	[Export]
	public Farm Farm {get; set;} = null;

	[Export]
	public TileMapLayer Ground {get; set; } = null;


	private WorkerSystem workerSystem;
	private Dictionary<Worker, AnimatedSprite2D> Sprites = new();


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (Farm != null)
		{
			workerSystem = Farm.WorkerSystem;
			workerSystem.WorkerHired += OnWorkerHired;
			workerSystem.WorkerRemoved += OnWorkerRemoved;
		}
		
	}

	public override void _ExitTree()
	{
		if (Farm != null)
		{
			workerSystem.WorkerHired -= OnWorkerHired;
			workerSystem.WorkerRemoved -= OnWorkerRemoved;
		}
	}

	

	private void OnWorkerHired(Worker worker)
	{
		GD.Print("Called OnWorkerHired with worker: ", worker);
		var newWorker = new AnimatedSprite2D();
		newWorker.SpriteFrames = worker.Job.Frames;
		Sprites[worker] = newWorker;
		AddChild(newWorker);
	}

	private void OnWorkerRemoved(Worker worker)
	{
		GD.Print("Called OnWorkerRemoved with worker: ", worker);
		Sprites[worker]?.QueueFree();
		Sprites.Remove(worker);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		foreach (var (worker, animatedSprite) in Sprites)
		{
			animatedSprite.GlobalPosition = worker.Position;
			var animName = $"{GetAnimName(worker)}_{GetGenre(worker)}_{GetOrientation(worker)}";
			// GD.Print($"For worker {worker.Name} anim playing {animName}");
			animatedSprite.Play(animName);
		}
	}

	private string GetAnimName(Worker worker)
	{
		if (worker.IsIdle)
			return "idle";
		else if (worker.IsMoving)
			return "walk";
		else if (worker.IsResting)
			return "sit";
		else if (worker.IsWorking)
		{
			var currentTask = worker.CurrentTask;
			if (currentTask != null)
			{
				var currentStep = currentTask.CurrentStep;
				if (currentStep != null && currentStep is WorkStep workStep)
				{
					return workStep.Data.AnimName;
				}
			}
			GD.PushError($"Worker {worker.Name} couldnt animate properly due to is working but its not in WorkStep step");
			return "idle";
		}
		else
			return "";
	}

	private string GetGenre(Worker worker)
	{
		return worker.Genre == Genre.Male ? "m" : "f";
	}

	private string GetOrientation(Worker worker)
	{
		switch(worker.Orientation)
		{
			case Orientation.Down:
				return "down";
			case Orientation.Left:
				return "left";
			case Orientation.Right:
				return "right";
			case Orientation.Up:
				return "up";
			default:
				return "";
		}
	}


}
