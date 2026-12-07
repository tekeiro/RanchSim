

public class MoveToStep : TaskStep
{
    public const float NEAR_THRESHOLD_DISTANCE = 100f;


    public override void Begin(Worker worker, WorkerTask task)
    {
        var target = task.TargetCell;
        if (task.TargetCell != null)
        {
            var targetRoute = task.TaskServices.FindPathForWorker(worker.Position, (Godot.Vector2I)task.TargetCell);
            worker.StartMovingToTarget(targetRoute);
        }
    }

    public override StepResult Tick(Worker worker, WorkerTask task, int minutes)
    {
        var target = task.TaskServices.CellToLocal((Godot.Vector2I) task.TargetCell);
        var distance = worker.Position.DistanceTo(target);
        if (distance <= NEAR_THRESHOLD_DISTANCE)
        {
            return FireCompleted();
        }
        return StepResult.Pending;
    }

}