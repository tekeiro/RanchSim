using System;
using System.Collections.Generic;
using Godot;

public class WorkerTask
{
    private readonly WorkerTaskSystem taskSystem;

    public WorkerTaskData Data { get; private set; }
    // ==========  TASK PARAMS  ==============
    public Vector2I? TargetCell { get; set; }
    private List<TaskParam> taskParams = new();
    public IReadOnlyList<TaskParam> TaskParams => taskParams.AsReadOnly();
    // ==========  TASK STATE  ==============
    public WorkerTaskStatus Status { get; private set; } = WorkerTaskStatus.Pending;
    public int CurrentStepIndex { get; private set; } = 0;
    private List<TaskStep> steps = new();
    public IReadOnlyList<TaskStep> Steps => steps.AsReadOnly();
    // ==========  TASK EXECUTION  ==============
    public Worker? AssignedWorker { get; private set; }
    public TaskServices TaskServices => taskSystem.TaskServices;


    public bool HasWorker => AssignedWorker != null;
    public bool IsCompleted => Status == WorkerTaskStatus.Completed;

    public TaskStep? CurrentStep
    {
        get
        {
            // Pending (aún sin trabajador o soltada a medias) y Doing tienen paso actual;
            // Completed y Cancelled no.
            bool active = Status == WorkerTaskStatus.Pending || Status == WorkerTaskStatus.Doing;
            if (active && CurrentStepIndex >= 0 && CurrentStepIndex < steps.Count)
            {
                return steps[CurrentStepIndex];
            }
            return null;
        }
    }

    public event Action<WorkerTask> TaskCompleted;
    public event Action<TaskStep, WorkerTask> TaskStepCompleted;


    public WorkerTask(WorkerTaskSystem taskSystem, WorkerTaskData data,
        Vector2I? targetCell, List<TaskParam> taskParams)
    {
        this.taskSystem = taskSystem;
        Data = data;
        TargetCell = targetCell;
        this.taskParams = taskParams;
        CreateSteps();
    }

    private void CreateSteps()
    {
        CurrentStepIndex = 0;
        steps.Clear();
        foreach (var stepData in Data.Steps)
        {
            TaskStep step = stepData switch
            {
                MoveToStepData moveStepData => new MoveToStep(moveStepData),
                WorkStepData workStepData => new WorkStep(workStepData),
                _ => throw new NotSupportedException(
                    $"Tipo de paso no soportado: {stepData.GetType().Name}")
            };
            step.Completed += OnStepCompleted;
            steps.Add(step);
        }
    }


    //  ===========================  LIFECYCLE  =======================================
    private void MarkAsCompleted()
    {
        Status = WorkerTaskStatus.Completed;
        TaskCompleted?.Invoke(this);
    }

    private void OnStepCompleted(TaskStep step)
    {
        CurrentStepIndex++;
        TaskStepCompleted?.Invoke(step, this);
        if (CurrentStepIndex == steps.Count)
        {
            MarkAsCompleted();
        }
    }

    public bool AssignWorker(Worker worker)
    {
        if (AssignedWorker != null)
            return false;
        AssignedWorker = worker;
        Status = WorkerTaskStatus.Doing;
        return true;
    }

    //  ===========================  LIFECYCLE  =======================================

}