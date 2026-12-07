

public class WorkStep : TaskStep
{
    public int MinutesCounter {get; private set;} = 0;

    public WorkStep(WorkStepData data)
    {
        MinutesCounter = data.MinsDuration;
    }

    public override void Begin(Worker worker, WorkerTask task)
    {
        
    }

    public override StepResult Tick(Worker worker, WorkerTask task, int minutes)
    {
        MinutesCounter -= minutes;
        if (MinutesCounter <= 0)
        {
            return FireCompleted();
        }
        return StepResult.Pending;
    }
    
}