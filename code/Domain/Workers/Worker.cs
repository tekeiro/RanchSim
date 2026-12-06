
using System.Collections.Generic;
using Godot;

public class Worker
{
    public const int MAX_ENERGY = 1000;
    public const int MIN_ENERGY = 0;

    public JobData Job {get;}
    public string Name {get; }
    public Genre Genre { get; } = Genre.Male;
    public int BaseSalary {get; }

    public Vector2 Position {get; private set;}

    public Orientation Orientation {get; private set;}

    public int Energy {get; private set;} = MAX_ENERGY;

    private Queue<Vector2I> pathToMove = null;

    public WorkerStatus Status {get; private set;} = WorkerStatus.Idle;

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

    public void StartMovingToTarget(IEnumerable<Vector2I> newRoute)
    {
        pathToMove = new Queue<Vector2I>(newRoute);
        Status = WorkerStatus.Moving;
    }

    public void Tick(double gameDeltaMinutes)
    {
        Orientation = Orientation.Down;
        Status = WorkerStatus.Resting;
        GD.Print($"Worker {Name} has status: {Status} and orientation: {Orientation}");
        // TODO Maquina de estados
    }


}