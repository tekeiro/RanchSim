
public class Cell
{

    public TerrainType Terrain {get; private set;} = TerrainType.Sand;
    public CellType Type {get; private set;} = CellType.None;
    public StructureType? StructureType {get; private set;} = null;
    public string? StructureRef {get; private set;} = null;


    public bool IsAccessPoint => Type == CellType.AccessPoint;
    public bool Blocks => Type == CellType.Blocks;

    public void SetAsCrop()
    {
        StructureType = global::StructureType.Crop;
        StructureRef = null;
        Type = CellType.SoftBlock;
    }

    //  ==================  FACTORY  =====================
    public static Cell NewSandCell()
    {
        return new Cell()
        {
            Terrain = TerrainType.Sand,
            Type = CellType.None
        };
    }

}