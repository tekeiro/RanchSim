using Godot;
using System;

public partial class MapInteraction : Node2D
{
	[Export]
	public TileMapLayer Ground {get; set;} = null;

	[Export]
	public Farm Farm {get; set;} = null!;

	[ExportGroup("Ghosts")]
	[Export] public PackedScene WorkerGhostScene {get; set; } = null;
	
	[Export] public PackedScene TillPlotScene {get; set;} = null;

	[Export] public PackedScene SeedGhostScene {get; set;} = null;

	public IMapTool? ActiveTool {get; private set;} = null;
	private Vector2I? hoveredCell;

	public event Action<IMapTool?>? ToolChanged;


	// ========================  MAP TOOL FACTORY =======================================
	public void BeginPlaceWorker(Worker candidate)
		=> SetTool(new PlaceWorkerTool(candidate, Farm.WorkerSystem, Farm.MapSystem, WorkerGhostScene));
	public void BeginTillPlot()
		=> SetTool(new TillPlotTool(Farm, TillPlotScene));
	public void BeginPlantCrop(SeedData seed)
		=> SetTool(new PlantCropTool(Farm, seed, SeedGhostScene));

	// ========================  MAP TOOL FACTORY =======================================


	public void SetTool(IMapTool? tool)
	{
		ActiveTool?.OnExit();
		ActiveTool = tool;
		hoveredCell = null;          // fuerza un OnHover en el siguiente frame
		ActiveTool?.OnEnter(this);
		ToolChanged?.Invoke(ActiveTool);
	}

	public void ClearTool() => SetTool(null);

	// ───────── Utilidades de coordenadas (las usan las herramientas) ─────────

	/// <summary>
	/// Get the map cell where the mouse is
	/// </summary>
	public Vector2I MouseCell()
		=> Ground.LocalToMap(Ground.ToLocal(GetGlobalMousePosition()));

	/// <summary>Centro de la celda en coordenadas globales.</summary>
	public Vector2 CellToWorld(Vector2I cell)
		=> Ground.ToGlobal(Ground.MapToLocal(cell));


	// ───────── Bucle ─────────

	public override void _Process(double delta)
	{
		if (ActiveTool == null) return;

		// Se calcula cada frame (no solo con MouseMotion) para que
		// el hover se actualice también si mueves la cámara.
		var cell = MouseCell();
		if (hoveredCell != cell)
		{
			hoveredCell = cell;
			ActiveTool.OnHover(cell);
		}
	}

	public override void _UnhandledInput(InputEvent e)
	{
		if (ActiveTool == null) return;

		if (e.IsActionPressed("ui_cancel") ||
			e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
		{
			ActiveTool.OnCancel();
			ClearTool();
			GetViewport().SetInputAsHandled();
			return;
		}

		if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
		{
			if (ActiveTool.OnClick(MouseCell()) && !ActiveTool.AllowBatchTooling)
				ClearTool();
			GetViewport().SetInputAsHandled();
		}
	}
}
