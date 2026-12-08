

using Godot;

public class WorkStep : TaskStep
{
    public WorkStepData Data {get;}

    /// <summary>Minutos de trabajo que faltan. double: cada frame llegan fracciones de minuto.</summary>
    public double MinutesCounter {get; private set;} = 0;

    public WorkStep(WorkStepData data) : base(data)
    {
        Data = data;
        MinutesCounter = data.MinsDuration;
    }

    protected override void OnBegin(Worker worker, WorkerTask task)
    {
        // No se reinicia MinutesCounter: si otro trabajador lo retoma, sigue donde se quedó.
        if (task.TargetCell is Vector2I cell)
            worker.FaceTowards(task.TaskServices.CellToLocal(cell));
    }

    public override StepResult OnTick(Worker worker, WorkerTask task, double minutes)
    {
        MinutesCounter -= minutes;
        if (MinutesCounter <= 0)
        {
            MinutesCounter = 0;
            return FireCompleted();
        }
        return StepResult.Pending;
    }

}
