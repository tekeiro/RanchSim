using Godot;
using static GameConstants;

public class TillPlotTool : IMapTool
{

    private readonly WorkerTaskSystem taskSystem;
    private readonly MapSystem mapSystem;
    private readonly CropSystem cropSystem;
    private MapInteraction _ctx = null;
    private readonly PackedScene _ghostScene;
    private Node2D _ghost = null;

    public bool AllowBatchTooling => true;
    
    public TillPlotTool(Farm farm, PackedScene ghostScene)
    {
        _ghostScene = ghostScene;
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
        
        taskSystem.AddTaskToQueue(taskSystem.Factory.TillPlot(cell));
        return true;
    }

    public void OnCancel()
    {
        
    }

    private bool IsValid(Vector2I cell)
    {
        return mapSystem.IsInBounds(cell)
            && mapSystem.IsWalkable(cell)
            && !cropSystem.HasPlot(cell)
            && !taskSystem.HasTaskAt(cell);
    }
    
}