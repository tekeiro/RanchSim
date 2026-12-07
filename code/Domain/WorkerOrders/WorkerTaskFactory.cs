
using System.Collections.Generic;
using Godot;

public class WorkerTaskFactory
{
    private readonly WorkerTaskSystem taskSystem;
    private readonly Catalog<WorkerTaskData> taskCatalog;
    private readonly Dictionary<TaskType, WorkerTaskData> taskDict = new();


    public WorkerTaskFactory(WorkerTaskSystem taskSystem, Catalog<WorkerTaskData> taskCatalog)
    {
        this.taskSystem = taskSystem;
        this.taskCatalog = taskCatalog;
        foreach (var taskData in taskCatalog.All())
        {
            taskDict[taskData.Type] = taskData;
        }
    }

    public static List<TaskParam> ListOf(params TaskParam[] taskParams)
    {
        return new List<TaskParam>(taskParams);
    }

    public static List<TaskParam> Empty()
    {
        return new List<TaskParam>();
    }

    private WorkerTaskData GetTaskDataByType(TaskType type)
        => taskDict[type];

    private WorkerTask CreateAndQueueTask(WorkerTask task)
    {
        taskSystem.AddTaskToQueue(task);
        return task;
    }

    
    //  ======================  FACTORY  ==================================
    public WorkerTask TillPlot(Vector2I cell, SeedData seed)
    {
        return CreateAndQueueTask(new WorkerTask(
            taskSystem, GetTaskDataByType(TaskType.TillPlot), 
                cell, ListOf(TaskParam.FromSeed(seed))
        ));
    }

    public WorkerTask PlantCrop(Vector2I cell, SeedData seed)
    {
        return CreateAndQueueTask(new WorkerTask(
            taskSystem, GetTaskDataByType(TaskType.PlantCrop), 
                cell, ListOf(TaskParam.FromSeed(seed))
        ));
    }

}