using Godot;
using System;
using System.Linq;

public partial class BuySeedsModal : ModalBase
{
	[Export]
	public Farm Farm { get; set; } 

	[Export]
	public PackedScene SeedItem {get; set;} = null;

	[Export]
	public MapInteraction mapInteraction {get; set;} = null;

	private GridContainer seedsContainer;

	private SeedData _selected = null;

	// Evento con el resultado del modal (cámbialo o bórralo según lo que devuelva)
	/// <summary>
	/// Seed selected. Aun no se ha comprado, solo seleccionado.
	/// </summary>
	public event Action<SeedData> SeedSelected;

	protected override void OnReady()
	{
		// Obtén aquí tus nodos con GetNode<...>("%nombre")
		seedsContainer = GetNode<GridContainer>("%seedsContainer");
	}

	protected override void OnExit()
	{
		// Desuscribe aquí tus eventos
	}

	/// Abre el modal con los datos que necesite
	public void ShowModal()
	{
		var cropSystem = Farm.CropSystem;
		var currentSeason = Farm.TimeSystem.Now.Season;

		// Rellenar listado de seeds de esta estacion
		seedsContainer.RemoveAllChildren();
		var seedsForThisSeason = Farm.Database.Seeds
			.Where( seed => seed.IsAllowedInSeason(currentSeason) )
			;
		foreach(var seed in seedsForThisSeason)
		{
			var seedNode = SeedItem.Instantiate<SeedGridItem>();
			seedNode.Init(seed);
			seedNode.Selected += OnSeedSelected;
			seedsContainer.AddChild(seedNode);
		}
		
		Open();
	}

	private void OnSeedSelected(SeedData seed)
	{
		_selected = seed;
	}

	protected override bool CanAccept()
	{
		return _selected != null;
	}

	protected override void OnAccept()
	{
		if (_selected != null)
		{
			mapInteraction.BeginPlantCrop(_selected);
			SeedSelected?.Invoke(_selected);
		}
	}

	protected override void OnClosed()
	{
		_selected = null;
	}

	protected override void OnCancel()
	{
	}
}
