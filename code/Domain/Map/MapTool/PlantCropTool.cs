using Godot;
using static GameConstants;

public class PlantCropTool : IMapTool
{
	private readonly WorkerTaskSystem taskSystem;
	private readonly MapSystem mapSystem;
	private readonly CropSystem cropSystem;
	private readonly EconomicsSystem economics;
	private readonly TimeSystem timeSystem;

	private readonly PackedScene _ghostScene;

	private SeedData _seed = null;
	private MapInteraction _ctx = null!;
	private ItemGhostNode _ghost = null;

	public bool AllowBatchTooling => true;


	public PlantCropTool(Farm farm, SeedData seed, PackedScene packedGhostScene)
	{
		_seed = seed;
		_ghostScene = packedGhostScene;
		mapSystem = farm.MapSystem;
		cropSystem = farm.CropSystem;
		taskSystem = farm.TaskSystem;
		economics = farm.Economics;
		timeSystem = farm.TimeSystem;
	}


	public void OnEnter(MapInteraction ctx)
	{
		_ctx = ctx;
		_ghost = _ghostScene.Instantiate<ItemGhostNode>();
		_ghost.Init(_seed, showCrop: true);
		_ctx.AddChild(_ghost);
	}

	public void OnExit()
	{
		_ghost?.QueueFree();
		_ghost = null;
		_seed = null;
	}

	public void OnHover(Vector2I cell)
	{
		if (_ghost == null) return;
		_ghost.GlobalPosition = _ctx.CellToWorld(cell);
		_ghost.Modulate = IsValid(cell) ? ValidColor : InvalidColor;
	}

	public bool OnClick(Vector2I cell)
	{
		if (!IsValid(cell))
			return false; 
		
		economics.AddOutcome(TransactionAction.BUY_SEED, timeSystem.Now, _seed.BuyPrice);
		taskSystem.AddTaskToQueue(taskSystem.Factory.PlantCrop(cell, _seed));
		return true;
	}
	
	public void OnCancel()
	{
		
	}

	private bool IsValid(Vector2I cell)
	{
		return mapSystem.IsInBounds(cell)
			&& cropSystem.HasPlot(cell)
			&& !cropSystem.GetPlot(cell).HasCrop
			&& economics.TryOutcome(TransactionAction.BUY_SEED, _seed.BuyPrice)
			&& !taskSystem.HasTaskAt(cell);
	}
	
}
