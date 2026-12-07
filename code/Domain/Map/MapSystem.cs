
using System.Collections.Generic;
using Godot;

public class MapSystem
{
    public const int REGION_CELLS_MAX_WIDTH = 256;
    public const int REGION_CELLS_MAX_HEIGHT = 256;

    public const int CELL_WIDTH = 16;
    public const int CELL_HEIGHT = 16;
    public const float SOFTBLOCK_WEIGHT_FACTOR = 100f;

    private AStarGrid2D grid;
    private Dictionary<Vector2I, Cell> cells;

    public MapSystem() {
        grid = new();
        grid.Region = new Rect2I(0, 0, REGION_CELLS_MAX_WIDTH, REGION_CELLS_MAX_HEIGHT);
        grid.DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles;
        // Así GetPointPath devuelve el CENTRO de cada celda en coordenadas locales (píxeles),
        // no las coordenadas de celda.
        grid.CellSize = new Vector2(CELL_WIDTH, CELL_HEIGHT);
        grid.Offset = new Vector2(CELL_WIDTH / 2f, CELL_HEIGHT / 2f);
        grid.Update();

        cells = new();
    }

    public bool IsInBounds(Vector2I cell)
    {
        return cell.X >= 0 && cell.Y >= 0 
            && cell.X < REGION_CELLS_MAX_WIDTH
            && cell.Y < REGION_CELLS_MAX_HEIGHT;
    }

    public bool IsWalkable(Vector2I cell)
    {
        return !grid.IsPointSolid(cell);
    }

    public IEnumerable<Vector2> FindPath(Vector2I from, Vector2I to)
    {
        return grid.GetPointPath(from, to, false);
    }

    /// <summary>Centro de la celda en coordenadas locales (igual que TileMapLayer.MapToLocal).</summary>
    public Vector2 CellToLocal(Vector2I cellPos)
    {
        return new Vector2(
            cellPos.X * CELL_WIDTH + CELL_WIDTH / 2f,
            cellPos.Y * CELL_HEIGHT + CELL_HEIGHT / 2f);
    }

    public Vector2I LocalToCell(Vector2 localPos)
    {
        return new Vector2I(
            Mathf.FloorToInt(localPos.X / CELL_WIDTH),
            Mathf.FloorToInt( localPos.Y / CELL_HEIGHT)
        );
    }

    public bool HasCell(Vector2I cell)
    {
        return cells.ContainsKey(cell);
    }

    public Cell? GetCell(Vector2I cell, Cell defaultCell = null)
    {
        return cells.GetValueOrDefault(cell, defaultCell);
    }

    public void SetCell(Vector2I cellPos, Cell cell)
    {
        cells[cellPos] = cell;
        UpdateCellType(cellPos, cell);
    }

    private void UpdateCellType(Vector2I cellPos, Cell cell)
    {
        switch(cell.Type)
        {
            case CellType.Blocks:
                grid.SetPointSolid(cellPos, true);
                break;
            case CellType.SoftBlock:
                grid.SetPointWeightScale(cellPos, SOFTBLOCK_WEIGHT_FACTOR);
                break;
        }
    }

    public void SetCropCell(Vector2I cellPos)
    {
        var existingCell = GetCell(cellPos);
        if (existingCell != null)
        {
            existingCell.SetAsCrop();
        }
        else
        {
            existingCell = Cell.NewSandCell();
            existingCell.SetAsCrop();
            SetCell(cellPos, existingCell);
        }
        UpdateCellType(cellPos, existingCell);
    }

    

}