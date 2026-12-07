
public record class TaskParam(
    CropData? Crop,
    ItemData? Item
)
{
    public bool IsCrop => Crop != null;
    public bool IsSeed => Item != null && Item is SeedData;

    // ======================   FACTORY  =========================
    public static TaskParam FromCrop(CropData crop)
    {
        return new TaskParam(crop, null);
    }

    public static TaskParam FromSeed(SeedData seed)
    {
        return new TaskParam(null, seed);
    }
    // ======================   FACTORY  =========================
};