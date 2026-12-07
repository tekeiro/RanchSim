
public record class TaskParam(
    CropData? Crop
)
{
    public bool IsCrop => Crop != null;

    // ======================   FACTORY  =========================
    public static TaskParam FromCrop(CropData crop)
    {
        return new TaskParam(crop);   
    }
    // ======================   FACTORY  =========================
};