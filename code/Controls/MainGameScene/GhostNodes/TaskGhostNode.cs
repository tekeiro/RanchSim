using Godot;
using System;

public partial class TaskGhostNode : Node2D
{

	private WorkerTask task;

	private Sprite2D taskGhostSprite;




	public void Init(WorkerTask theTask)
	{
		task = theTask;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		taskGhostSprite = GetNode<Sprite2D>("%TaskGhost");

		if (task != null)
		{
			if (task.Data.GhostSprite != null)
			{
				taskGhostSprite.Texture = task.Data.GhostSprite;
			}
			else if (task.Data.Type == TaskType.PlantCrop)
			{
				var item = task.TaskParams[0].Item;
				var texture = (item is SeedData seed) ? seed.Crop.Stages[0].Sprite : item.Icon;
				taskGhostSprite.Texture = texture;
			}
		}

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
