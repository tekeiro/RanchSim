
using Godot;

public class WorkerTaskFactory
{
    private readonly WorkerTaskSystem taskSystem;


    public WorkerTaskFactory(WorkerTaskSystem taskSystem)
    {
        this.taskSystem = taskSystem;
    }


    public WorkerTask PlantCrop(Vector2I cell, CropData crop)
    {
        
    }

}