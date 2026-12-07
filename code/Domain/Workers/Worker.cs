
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
    public WorkerStatus Status {get; private set;} = WorkerStatus.Idle;
    private Queue<Vector2> pathToMove = new();
    public WorkerTask? CurrentTask {get; private set;} = null;
    public bool IsWorking => CurrentTask != null;
    public bool IsMoving => pathToMove.Count > 0;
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
        Status = WorkerStatus.Working;
    }

    public void StartMovingToTarget(IEnumerable<Vector2> newRoute)
    {
        pathToMove = new Queue<Vector2>(newRoute);
        Status = WorkerStatus.Moving;
    }

    public void Tick(double gameDeltaMinutes)
    {
        Orientation = Orientation.Down;
        Status = WorkerStatus.Resting;
        GD.Print($"Worker {Name} has status: {Status} and orientation: {Orientation}");


        if (IsMoving)
        {
            var target = pathToMove.Peek();
        }
    }


}