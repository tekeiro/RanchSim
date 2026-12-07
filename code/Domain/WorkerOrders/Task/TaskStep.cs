using System;
using System.ComponentModel;


public abstract class TaskStep
{
    public TaskStepStatus Status {get; protected set;} = TaskStepStatus.Pending;

    public event Action<TaskStep> Completed;

    /// <summary>
    /// A worker is starting to do this step
    /// </summary>
    public abstract void Begin(Worker worker, WorkerTask task);

    /// <summary>
    /// A worker is currently working on this step
    /// </summary>
    /// <returns>How the worker left this step this tick</returns>
    public abstract StepResult Tick(Worker worker, WorkerTask task, int minutes);

    protected StepResult FireCompleted()
    {
        Status = TaskStepStatus.Done;
        Completed?.Invoke(this);
        return StepResult.Completed;
    }
    
}