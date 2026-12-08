using Godot;
using static GameConstants;

public class PlantCropTool : IMapTool
{
    private readonly WorkerTaskSystem taskSystem;
    private readonly MapSystem mapSystem;
    private readonly CropSystem cropSystem;

    private readonly PackedScene _ghostScene;

    private SeedData _seed = null;
    private MapInteraction _ctx = null!;
    private Node2D _ghost = null;

    public bool AllowBatchTooling => true;


    public PlantCropTool(Farm farm, SeedData seed, PackedScene packedGhostScene)
    {
        _seed = seed;
        _ghostScene = packedGhostScene;
        mapSystem = farm.MapSystem;
        cropSystem = farm.CropSystem;
        taskSystem = farm.TaskSystem;
    }


    public void OnEnter(MapInteraction ctx)
    {
        _ctx = ctx;
        _ghost = _ghostScene.Instantiate<Node2D>();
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
            && !taskSystem.HasTaskAt(cell);
    }
    
}