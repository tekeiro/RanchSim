using System.Linq;
using Godot;


public class MoveToStep : TaskStep
{
    public MoveToStepData MoveData {get;}

    private bool noRoute = false;

    public MoveToStep(MoveToStepData data) : base(data) 
    {
        MoveData = data;
    }

    protected override void OnBegin(Worker worker, WorkerTask task)
    {
        
        noRoute = false;
        // sin destino: el paso se completa en Tick
        if (task.TargetCell is not Vector2I targetCell)
            return;

        var services = task.TaskServices;
        var route = MoveData.StopAdjacent
            ? services.FindPathToAdjacent(worker.Position, targetCell)
            : services.FindPathForWorker(worker.Position, targetCell).ToList();
        
        // celda inalcanzable (bloqueada o fuera del mapa)
        if (route.Count == 0)
        {
            noRoute = true;
            return;
        }
        worker.StartMovingToTarget(route);
    }

    public override StepResult OnTick(Worker worker, WorkerTask task, double minutes)
    {
        if (noRoute)
            return StepResult.GivenUp;

        
        if (!worker.IsMoving)
            return FireCompleted();

        return StepResult.Pending;
    }

}
