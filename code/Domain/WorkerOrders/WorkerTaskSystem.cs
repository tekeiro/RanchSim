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
    // =======================================================

    public TaskServices TaskServices {get; private set;}
    public WorkerTaskFactory Factory {get; private set;}


    public event Action<WorkerTask> TaskAdded;
    public event Action<WorkerTask> TaskRemoved;
    public event Action<WorkerTask> TaskCompleted;


    public WorkerTaskSystem(Farm farm)
    {
        mapSystem = farm.MapSystem;
        workerSystem = farm.WorkerSystem;
        cropSystem = farm.CropSystem;
        TaskServices = new TaskServices(farm.MapSystem);
        Factory = new WorkerTaskFactory(this);
        
        SubscribeToWorkerIdleEvents();
    }


    //  =========================  TASK MANAGEMENT  =========================================
    public void AddTaskToQueue(WorkerTask task)
    {
        var hasBeenAssigned = SearchBestWorkerAndAssign(task);
        if (hasBeenAssigned)
        {
            assigned.Add(task);
        }
        else
        {
            notAssigned.Add(task);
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
            .FirstOrDefault(worker => worker.Status == WorkerStatus.Idle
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
        // TODO Segun las acciones pendientes, el sistema debera completar los trabajos llamando a los sistemas correspondientes
    }

    private void OnWorkerTaskCompleted(WorkerTask task)
    {
        
        // TODO La tarea es borrada al final
        assigned.Remove(task);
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