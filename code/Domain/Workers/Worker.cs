
using System;
using System.Collections.Generic;
using Godot;

public class Worker
{
    public const int MAX_ENERGY = 1000;
    public const int MIN_ENERGY = 0;


    //  ====================  BASIC INFO  =========================
    public JobData Job {get;}
    public string Name {get; }
    public Genre Genre { get; } = Genre.Male;
    public int BaseSalary {get; }
    //  ====================  WORLD POSITION  =========================
    public Vector2 Position {get; private set;}
    public Orientation Orientation {get; private set;}
    //  ====================  WORK STATUS  =========================
    public int Energy {get; private set;} = MAX_ENERGY;
    /// <summary>Solo lectura para animaciones: se calcula al final de cada Tick (UpdateStatus).</summary>
    public WorkerStatus Status {get; private set;} = WorkerStatus.Idle;
    private Queue<Vector2> pathToMove = new();
    public WorkerTask? CurrentTask {get; private set;} = null;
    public bool IsWorking => CurrentTask != null;
    public bool IsMoving => pathToMove.Count > 0;
    public bool IsIdle => Status == WorkerStatus.Idle;
    public bool IsResting => Status == WorkerStatus.Resting;

    /// <summary>Paso que este trabajador ha empezado (Begin). Si cambia el paso actual, hay que hacer Begin del nuevo.</summary>
    private TaskStep? activeStep = null;
    /// <summary>Evita lanzar Idle en cada tick mientras sigue parado.</summary>
    private bool idleNotified = false;
    //  ====================  WORK STATUS  =========================


    //  ====================  EVENTS  =========================
    public event Action<Worker> Idle;
    public event Action<Worker> Tired;
    //  ====================  EVENTS  =========================

    public Worker(JobData job, string name, int baseSalary, Genre genre)
    {
        Job = job;
        Name = name;
        BaseSalary = baseSalary;
        Genre = genre;
    }

    public Texture2D GetIdleDownPose()
    {
        return Genre == Genre.Male ? Job.MaleIdleDownPose : Job.FemaleIdleDownPose;
    }

    public void PlaceAt(Vector2 position, Orientation orientation)
    {
        Position = position;
        Orientation = orientation;
    }

    public void ReceiveTask(WorkerTask workerTask)
    {
        CurrentTask = workerTask;
        activeStep = null;          // el paso actual se empezará (Begin) en el próximo Tick
        idleNotified = false;
    }

    public void StartMovingToTarget(IEnumerable<Vector2> newRoute)
    {
        pathToMove = new Queue<Vector2>(newRoute);
    }


    //  ====================  TICK  =========================
    public void Tick(double gameDeltaMinutes)
    {
        UpdateMovement(gameDeltaMinutes);   // 1. Cuerpo: sigue la ruta si tiene
        UpdateTask(gameDeltaMinutes);       // 2. Cabeza: avanza el paso actual de la tarea
        UpdateStatus();                     // 3. Estado para la animación (y evento Idle)
    }

    public void DecrementEnergy(int amount)
    {
        Energy -= amount;
    }


    //  ====================  1. MOVIMIENTO  =========================
    private void UpdateMovement(double gameDeltaMinutes)
    {
        if (!IsMoving) return;

        float remaining = (float)(GameConstants.WORKER_WALK_CELLS_PER_MINUTE
                                  * MapSystem.CELL_WIDTH * gameDeltaMinutes);

        // Bucle: si llega a un punto y le sobra distancia, sigue hacia el siguiente
        // (a velocidad x4 se pueden cruzar varias celdas en un frame).
        while (remaining > 0f && pathToMove.Count > 0)
        {
            var next = pathToMove.Peek();
            var toNext = next - Position;
            float distance = toNext.Length();

            if (distance > 0.01f)
                Orientation = DirectionToOrientation(toNext);

            if (distance <= remaining)
            {
                Position = next;
                pathToMove.Dequeue();
                remaining -= distance;
            }
            else
            {
                Position += toNext / distance * remaining;
                remaining = 0f;
            }
        }
    }

    private static Orientation DirectionToOrientation(Vector2 dir)
    {
        // Eje dominante: también vale para las diagonales
        if (Mathf.Abs(dir.X) > Mathf.Abs(dir.Y))
            return dir.X > 0 ? Orientation.Right : Orientation.Left;
        return dir.Y > 0 ? Orientation.Down : Orientation.Up;
    }


    //  ====================  2. TAREA  =========================
    private void UpdateTask(double gameDeltaMinutes)
    {
        if (CurrentTask == null) return;

        var step = CurrentTask.CurrentStep;
        if (step == null)
        {
            FinishTask();
            return;
        }

        if (step != activeStep)
        {
            activeStep = step;
            step.Begin(this, CurrentTask);
        }

        var result = step.Tick(this, CurrentTask, gameDeltaMinutes);
        switch (result)
        {
            case StepResult.Completed:
                // WorkerTask ya ha avanzado CurrentStepIndex al recibir el evento Completed del paso
                var nextStep = CurrentTask.CurrentStep;
                if (nextStep == null)
                {
                    FinishTask();
                }
                else
                {
                    // Se empieza ya el siguiente paso para no pasar un frame en Idle entre pasos
                    activeStep = nextStep;
                    nextStep.Begin(this, CurrentTask);
                }
                break;

            case StepResult.GivenUp:
                GD.PushWarning($"Worker {Name} abandona la tarea {CurrentTask.Data.ResourcePath} en el paso {CurrentTask.CurrentStepIndex}");
                // TODO: avisar a WorkerTaskSystem para que la devuelva a Pending (Release)
                FinishTask();
                break;
        }
    }

    private void FinishTask()
    {
        CurrentTask = null;
        activeStep = null;
        pathToMove.Clear();
    }


    //  ====================  3. ESTADO  =========================
    private void UpdateStatus()
    {
        if (IsMoving)
            Status = WorkerStatus.Moving;
        else if (activeStep is WorkStep)
            Status = WorkerStatus.Working;
        else
            Status = WorkerStatus.Idle;
        // TODO: Resting cuando se implemente la energía

        if (Status == WorkerStatus.Idle && CurrentTask == null && !idleNotified)
        {
            idleNotified = true;
            Idle?.Invoke(this);     // WorkerTaskSystem puede llamar a ReceiveTask aquí mismo
        }
    }

}
