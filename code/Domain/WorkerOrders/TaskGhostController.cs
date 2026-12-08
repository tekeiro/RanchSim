using Godot;
using System;
using System.Collections.Generic;

public partial class TaskGhostController : Node2D
{
	[Export]
	public Farm Farm {get; set;} = null;

	[Export]
	public TileMapLayer Ground {get; set; } = null;

	[Export]
	public PackedScene TaskGhostScene {get; set;} = null;


	private Dictionary<Vector2I, TaskGhostNode> nodes = new();

	private WorkerTaskSystem taskSystem;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (Farm != null)
		{
			taskSystem = Farm.TaskSystem;

			taskSystem.TaskAdded += OnTaskAdded;
			taskSystem.TaskCompleted += OnTaskCompleted;
			taskSystem.TaskRemoved += OnTaskRemoved;
		}
	}

	public override void _ExitTree()
	{
		if (Farm != null)
		{
			taskSystem.TaskAdded -= OnTaskAdded;
			taskSystem.TaskCompleted -= OnTaskCompleted;
			taskSystem.TaskRemoved -= OnTaskRemoved;
		}
	}

	private void OnTaskAdded(WorkerTask task)
	{
		if (task.TargetCell != null)
		{
			var cellPos = (Vector2I) task.TargetCell;
			var ghostNode = TaskGhostScene.Instantiate<TaskGhostNode>();
			ghostNode.Init(task);
			AddChild(ghostNode);
			ghostNode.GlobalPosition = Ground.ToGlobal(Ground.MapToLocal(cellPos));
			nodes.Add((Vector2I) task.TargetCell, ghostNode);	
		}
	}

	private void OnTaskCompleted(WorkerTask task)
	{
		if (task.TargetCell != null)
		{
			var cellPos = (Vector2I) task.TargetCell;
			if (nodes.Remove(cellPos, out var node))
				node.QueueFree();
		}
	}

	private void OnTaskRemoved(WorkerTask task)
	{
		if (task.TargetCell != null)
		{
			var cellPos = (Vector2I) task.TargetCell;
			if (nodes.Remove(cellPos, out var node))
				node.QueueFree();
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
