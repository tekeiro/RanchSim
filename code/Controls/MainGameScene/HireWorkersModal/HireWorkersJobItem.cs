using Godot;
using System;

public partial class HireWorkersJobItem : TextureButton
{
	
	private JobData Job {get; set;} = null;

	private TextureRect imgJobItem = null;

	public event Action<JobData> JobPressed;

	public void Init(JobData job)
	{
		Job = job;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (Job != null)
		{
			imgJobItem = GetNode<TextureRect>("imgJobIcon");
			imgJobItem.Texture = Job.Icon;
		}
		Pressed += OnButtonPressed;
	}

	public override void _ExitTree()
	{
		Pressed -= OnButtonPressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

	private void OnButtonPressed()
	{
		if (Job != null)
			JobPressed?.Invoke(Job);
	}

}
