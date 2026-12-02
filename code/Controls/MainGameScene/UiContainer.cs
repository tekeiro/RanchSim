using Godot;
using System;

public partial class UiContainer : CanvasLayer
{
	[Export] public Farm Farm {get; set;} = null;

	private HireWorkersWindow hireWorkersModal;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		hireWorkersModal = GetNode<HireWorkersWindow>("%HireWorkersWindow");
		hireWorkersModal.Init(Farm);
		hireWorkersModal.Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
