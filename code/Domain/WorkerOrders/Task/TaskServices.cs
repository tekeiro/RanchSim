using Godot;
using System.Collections.Generic;
using System.Linq;

public class TaskServices
{
    private static readonly Vector2I[] Neighbors4 =
        { Vector2I.Up, Vector2I.Down, Vector2I.Left, Vector2I.Right };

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

    /// <summary>
    /// Ruta hasta la celda vecina (arriba/abajo/izq/der) de targetCell más cercana y alcanzable.
    /// Lista vacía si no se puede llegar a ninguna.
    /// </summary>
    public List<Vector2> FindPathToAdjacent(Vector2 workerPos, Vector2I targetCell)
    {
        var fromCell = mapSystem.LocalToCell(workerPos);
        List<Vector2> best = null;
        float bestLength = float.MaxValue;

        foreach(var offset in Neighbors4)
        {
            var standCell = targetCell + offset;
            if (!mapSystem.IsInBounds(standCell) || !mapSystem.IsWalkable(standCell))
                continue;

            var path = mapSystem.FindPath(fromCell, standCell).ToList();
            // vecina inalcanzable
            if (path.Count == 0)
                continue;

            float length = VectorUtils.PathLength(workerPos, path);
            if (length < bestLength)
            {
                bestLength = length;
                best = path;
            }
        }
        return best ?? new List<Vector2>();
    }


    public Vector2 CellToLocal(Vector2I cell)
    {
        return mapSystem.CellToLocal(cell);
    }


}