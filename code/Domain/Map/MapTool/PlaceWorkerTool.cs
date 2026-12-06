using Godot;

public class PlaceWorkerTool : IMapTool
{
    private static readonly Color ValidColor   = new(0.4f, 1f, 0.4f, 0.6f);
    private static readonly Color InvalidColor = new(1f, 0.3f, 0.3f, 0.6f);


    private readonly Worker _candidate;
    private readonly WorkerSystem _workers;
    private readonly MapSystem _map;
    private readonly PackedScene _ghostScene;


    private MapInteraction _ctx = null!;
    private WorkerFarmerGhost? _ghost;

    public PlaceWorkerTool(Worker candidate, WorkerSystem workers,
                           MapSystem map, PackedScene ghostScene)
    {
        _candidate = candidate;
        _workers = workers;
        _map = map;
        _ghostScene = ghostScene;
    }

    public void OnEnter(MapInteraction ctx)
    {
        _ctx = ctx;
        _ghost = _ghostScene.Instantiate<WorkerFarmerGhost>();
        _ghost.Init(_candidate);
        ctx.AddChild(_ghost);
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
        // GD.Print("worker ghost scene cell: ", cell, " in global pos: ", _ghost.GlobalPosition);
    }

    public bool OnClick(Vector2I cell)
    {
        if (!IsValid(cell))
            return false;                 // sigue activa, el jugador puede probar otra celda

        // GD.Print("Clicked OK on cell: ", cell, " hiring...");
        _workers.HireWorker(_candidate, cell);
        return true;                      // terminado → MapInteraction la desactiva
    }

    public void OnCancel()
    {
        // TODO: decidir: ¿se pierde el candidato o se reabre el modal?
    }

    private bool IsValid(Vector2I cell)
        => _map.IsInBounds(cell)
        && _map.IsWalkable(cell)
        && _workers.CanHireWorker(_candidate);

}