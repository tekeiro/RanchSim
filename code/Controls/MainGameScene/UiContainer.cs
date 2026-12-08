using Godot;
using System;

public partial class UiContainer : CanvasLayer
{
	[Export]
	 public Farm Farm {get; set;} = null;

	[Export]
	public MapInteraction mapInteraction {get; set;} = null;

	// ----- HOTBARS
	private HBoxContainer hotbarBtns;
	// ----- MODALES
	private HireWorkersWindow hireWorkersModal;
	private BuySeedsModal buySeedsModal;
	// ------------------------------

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// ----- HOTBARS
		hotbarBtns = GetNode<HBoxContainer>("%hotbarBtns");
		foreach(var node in hotbarBtns.GetChildren())
		{
			if (node is HotbarActionBtn hotbarAction)
			{
				hotbarAction.ActionPressed += OnHotbarActionPressed;
			}
		}
		// ----- MODALES
		hireWorkersModal = GetNode<HireWorkersWindow>("%HireWorkersWindow");
		hireWorkersModal.Init(Farm);
		hireWorkersModal.Hide();
		// ---- buy seeds ---
		buySeedsModal = GetNode<BuySeedsModal>("%BuySeedsWindow");
		buySeedsModal.Hide();
		// ------------------------------
	}

	public override void _ExitTree()
	{
		foreach(var node in hotbarBtns.GetChildren())
		{
			if (node is HotbarActionBtn hotbarAction)
			{
				hotbarAction.ActionPressed -= OnHotbarActionPressed;
			}
		}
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
				buySeedsModal.ShowModal();
				break;
		}
	}

}
