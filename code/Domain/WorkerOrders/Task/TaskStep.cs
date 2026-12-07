using System;


public abstract class TaskStep
{
    protected TaskStepData Data { get; private set; }

    public TaskStep(TaskStepData taskStepData)
    {
        Data = taskStepData;
    }


    public TaskStepStatus Status {get; protected set;} = TaskStepStatus.Pending;

    public event Action<TaskStep> Completed;

    /// <summary>
    /// A worker is starting (or resuming) this step.
    /// Se llama cada vez que un trabajador empieza el paso, también si lo retoma
    /// otro trabajador a medias: OnBegin no debe reiniciar el progreso.
    /// </summary>
    public void Begin(Worker worker, WorkerTask task)
    {
        Status = TaskStepStatus.Doing;
        OnBegin(worker, task);
    }

    protected abstract void OnBegin(Worker worker, WorkerTask task);

    /// <summary>
    /// A worker is currently working on this step
    /// </summary>
    /// <param name="minutes">Minutos de juego de este frame (fraccionarios, p. ej. 0.016)</param>
    /// <returns>How the worker left this step this tick</returns>
    public StepResult Tick(Worker worker, WorkerTask task, double minutes)
    {
        var energyDecrementMod = Data.EnergyDecrement * minutes;
        var stepResult = OnTick(worker, task, minutes);
        worker.DecrementEnergy((int) energyDecrementMod);
        return stepResult;
    }

    public abstract StepResult OnTick(Worker worker, WorkerTask task, double minutes);

    protected StepResult FireCompleted()
    {
        Status = TaskStepStatus.Done;
        Completed?.Invoke(this);
        return StepResult.Completed;
    }

}
