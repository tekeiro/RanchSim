
public readonly record struct TaskParam(
    CropData? Crop
)
{
    public bool IsCrop => Crop != null;
};