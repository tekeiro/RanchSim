using Godot;
using System.Collections.Generic;

public class TaskServices
{
    private readonly MapSystem mapSystem;

    public TaskServices(MapSystem mapSystem)
    {
        this.mapSystem = mapSystem;
    }

    public IEnumerable<Vector2> FindPathForWorker(Vector2 workerPos, Vector2I targetCell)
    {
        return mapSystem.FindPath(
            mapSystem.LocalToCell(workerPos), 
            targetCell
        );
    }

    public Vector2 CellToLocal(Vector2I cell)
    {
        return mapSystem.CellToLocal(cell);
    }


}