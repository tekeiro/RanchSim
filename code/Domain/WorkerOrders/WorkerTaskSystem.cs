using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public class WorkerTaskSystem
{
    // ========  SYSTEMS  ====================================
    private readonly MapSystem mapSystem;
    private readonly WorkerSystem workerSystem;
    private readonly CropSystem cropSystem;
    // ========  TASK LISTS  =================================
    private readonly List<WorkerTask> notAssigned = new();
    private readonly List<WorkerTask> assigned = new();
    private Dictionary<Vector2I, WorkerTask> tasksGhosts = new();
    // =======================================================

    public TaskServices TaskServices {get; private set;}
    public WorkerTaskFactory Factory {get; private set;}


    public event Action<WorkerTask> TaskAdded;
    public event Action<WorkerTask> TaskRemoved;
    public event Action<WorkerTask> TaskCompleted;


    public WorkerTaskSystem(Farm farm)
    {
        var taskCatalog = new Catalog<WorkerTaskData>(farm.database.Tasks);

        mapSystem = farm.MapSystem;
        workerSystem = farm.WorkerSystem;
        cropSystem = farm.CropSystem;

        TaskServices = new TaskServices(farm.MapSystem);
        Factory = new WorkerTaskFactory(this, taskCatalog);
        
        SubscribeToWorkerIdleEvents();
    }

    public bool HasTaskAt(Vector2I cell) => tasksGhosts.ContainsKey(cell);
    public IReadOnlyDictionary<Vector2I, WorkerTask> TaskGhosts => tasksGhosts.AsReadOnly();

    //  =========================  TASK MANAGEMENT  =========================================
    public void AddTaskToQueue(WorkerTask task)
    {
        var hasBeenAssigned = SearchBestWorkerAndAssign(task);
        if (hasBeenAssigned)
        {
            assigned.Add(task);
            if (task.TargetCell != null)
                tasksGhosts[(Vector2I) task.TargetCell] = task;
        }
        else
        {
            notAssigned.Add(task);
            if (task.TargetCell != null)
                tasksGhosts[(Vector2I) task.TargetCell] = task;
        }
        
        TaskAdded?.Invoke(task);
        task.TaskStepCompleted += OnTaskStepCompleted;
        task.TaskCompleted += OnWorkerTaskCompleted;
    }


    //  =========================  LIFECYCLE  =========================================
    private bool SearchBestWorkerAndAssign(WorkerTask task)
    {
        var jobs = task.Data.JobsAllowed;
        
        var bestCandidate = workerSystem.Hired
            .FirstOrDefault(worker => !worker.IsWorking
                    && jobs.Contains(worker.Job.JobType));
        
        if (bestCandidate != null)
        {
            bestCandidate.ReceiveTask(task);
            task.AssignWorker(bestCandidate);
            return true;
        }
        return false;
    }

    private void OnTaskStepCompleted(TaskStep step, WorkerTask task)
    {
        Vector2I cellPos;

        if (step is WorkStep workStep)
        {
            switch (workStep.Data.Action)
            {
                case WorkStepActions.TillCrop:      
                    cellPos = (Vector2I) task.TargetCell;  
                    cropSystem.Till(cellPos);
                    mapSystem.SetCropCell(cellPos);
                    break;
                case WorkStepActions.Plant:
                    cellPos = (Vector2I) task.TargetCell;
                    var crop = task.TaskParams.FirstOrDefault()?.Crop ?? null;
                    cropSystem.Plant(cellPos, crop);
                    // TODO Economics system, buy seed cuesta dinero
                    break;
            }
        }
        
    }

    private void OnWorkerTaskCompleted(WorkerTask task)
    {
        
        // TODO La tarea es borrada al final
        assigned.Remove(task);
        if (task.TargetCell != null)
            tasksGhosts.Remove((Vector2I) task.TargetCell);
    }
    

    //  =========================  WORKERS  =========================================
    private void SubscribeToWorkerIdleEvents()
    {
        foreach (var worker in workerSystem.Hired)
        {
            worker.Idle += OnWorkerIsIdle;
        }
        workerSystem.WorkerHired += OnNewWorkedHire;
        workerSystem.WorkerRemoved += OnWorkerIsRemoveFromSystem;
    }

    private void OnWorkerIsIdle(Worker worker)
    {
        var taskAssigned = SearchBestTaskAndAssign(worker);
        if (taskAssigned != null)
        {
            notAssigned.Remove(taskAssigned);
            assigned.Add(taskAssigned);
        }
    }

    private void OnNewWorkedHire(Worker worker)
    {
        worker.Idle += OnWorkerIsIdle;
    }

    private void OnWorkerIsRemoveFromSystem(Worker worker)
    {
        worker.Idle -= OnWorkerIsIdle;
    }

    private WorkerTask? SearchBestTaskAndAssign(Worker worker)
    {
        var jobType = worker.Job.JobType;
        var bestTaskCandidate = notAssigned
            .FirstOrDefault(task => task.Data.JobsAllowed.Contains(jobType));

        
        if (bestTaskCandidate != null)
        {
            worker.ReceiveTask(bestTaskCandidate);
            bestTaskCandidate.AssignWorker(worker);
            return bestTaskCandidate;
        }
        return null;
    }

}