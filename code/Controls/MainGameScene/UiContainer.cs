using Godot;
using System;

public partial class UiContainer : CanvasLayer
{
	[Export]
	 public Farm Farm {get; set;} = null;

	[Export]
	public MapInteraction mapInteraction {get; set;} = null;

	// ----- HOTBARS
	private HotbarActionBtn hireWorkersBtn;
	// ----- MODALES
	private HireWorkersWindow hireWorkersModal;
	// ------------------------------

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// ----- HOTBARS
		hireWorkersBtn = GetNode<HotbarActionBtn>("%hireWorkersAction");
		hireWorkersBtn.ActionPressed += OnHotbarActionPressed;
		// ----- MODALES
		hireWorkersModal = GetNode<HireWorkersWindow>("%HireWorkersWindow");
		hireWorkersModal.Init(Farm);
		hireWorkersModal.Hide();
		// ------------------------------
	}

	public override void _ExitTree()
	{
		hireWorkersBtn.ActionPressed -= OnHotbarActionPressed;
	}

	private void OnHotbarActionPressed(HotbarActions actions)
	{
		switch(actions)
		{
			case HotbarActions.HireWorkers:
				hireWorkersModal.ShowModal(GameConstants.NUMBER_OF_CANDIDATES);
				break;
			case HotbarActions.TillPlots:
				mapInteraction.BeginTillPlot();
				break;
			case HotbarActions.PlantCrops:
				break;
		}
	}

}
