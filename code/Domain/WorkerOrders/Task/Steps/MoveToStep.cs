using System.Linq;
using Godot;


public class MoveToStep : TaskStep
{
    private bool noRoute = false;

    public MoveToStep(MoveToStepData data) : base(data) {}

    protected override void OnBegin(Worker worker, WorkerTask task)
    {
        noRoute = false;
        if (task.TargetCell is not Vector2I targetCell)
            return;                                  // sin destino: el paso se completa en Tick

        var route = task.TaskServices.FindPathForWorker(worker.Position, targetCell).ToList();
        if (route.Count == 0)
        {
            noRoute = true;                          // celda inalcanzable (bloqueada o fuera del mapa)
            return;
        }
        worker.StartMovingToTarget(route);
    }

    public override StepResult OnTick(Worker worker, WorkerTask task, double minutes)
    {
        if (noRoute)
            return StepResult.GivenUp;

        // La ruta termina en el centro de la celda objetivo:
        // cuando el trabajador la ha recorrido entera, ha llegado.
        if (!worker.IsMoving)
            return FireCompleted();

        return StepResult.Pending;
    }

}
