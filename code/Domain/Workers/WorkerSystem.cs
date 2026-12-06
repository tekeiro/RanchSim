
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public class WorkerSystem
{
    private readonly RandomNumberGenerator rng;
    private readonly WorkerNamesData workerNamesData;
    private readonly EconomicsSystem Economics;
    private readonly TimeSystem TimeSystem;
    private readonly MapSystem mapSystem;
    private readonly Catalog<JobData> _jobs;
    private readonly List<Worker> _hired = new();


    public IReadOnlyCollection<JobData> Jobs => _jobs;
    public IReadOnlyList<Worker> Hired => _hired;

    public event Action<Worker> WorkerHired;
    public event Action<Worker> WorkerRemoved;

    public WorkerSystem(WorkerNamesData namesCatalog, Catalog<JobData> jobs, 
        RandomNumberGenerator randomGenerator, EconomicsSystem economics,
        TimeSystem timeSystem, MapSystem _mapSystem)
    {
        _jobs = jobs;
        rng = randomGenerator;
        workerNamesData = namesCatalog;
        Economics = economics;
        TimeSystem = timeSystem;
        mapSystem = _mapSystem;

        TimeSystem.SeasonPassed += OnSeasonPassed;
    }

    /// <summary>
    /// Get the JobData based on Jobs
    /// </summary>
    /// <param name="job">Job type</param>
    /// <returns>JobData or null</returns>
    public JobData GetByJob(Jobs job)
        => Jobs.FirstOrDefault(j => j.JobType == job);

    /// <summary>
    /// Generate a list of candidates to hire.
    /// </summary>
    /// <param name="job">Job type</param>
    /// <param name="numberOfCandidates">Number of candidates to generate</param>
    /// <returns></returns>
    public List<Worker> GenerateCandidates(Jobs job, int numberOfCandidates)
    {
        var jobData = GetByJob(job);
        var workers = new List<Worker>();
        for (int i=0; i<numberOfCandidates; i++)
        {
            var workerName = workerNamesData.PickName(rng);
            var baseSalary = rng.RandiRange(jobData.SalaryMin, jobData.SalaryMax);
            Genre genre = rng.RandiRange(0, 1) == 1 ? Genre.Male : Genre.Female;
            var theWorker = new Worker(jobData, workerName, baseSalary, genre);
            workers.Add(theWorker);
        }
        return workers;
    }

    public bool CanHireWorker(Worker worker)
    {
        return Economics.TryOutcome(TransactionAction.HIRED_WORKER, worker.BaseSalary);
    }

    public void HireWorker(Worker worker, Vector2I cell)
    {
        Economics.AddOutcome(TransactionAction.HIRED_WORKER,
            TimeSystem.Now, worker.BaseSalary);
        worker.PlaceAt(mapSystem.CellToLocal(cell), Orientation.Down);
        _hired.Add(worker);
        WorkerHired?.Invoke(worker);
    }

    private void OnSeasonPassed(GameTimestamp timestamp)
    {
        foreach(var worker in _hired)
        {
            Economics.AddOutcome(TransactionAction.WORKER_SALARY, TimeSystem.Now, worker.BaseSalary);
            GD.Print($"Worker salary {worker.BaseSalary}$ paid");
        }
    }

    public void Tick(double gameDeltaMinutes)
    {
        foreach(var worker in Hired)
        {
            worker.Tick(gameDeltaMinutes);
        }
    }

    // TODO: MEJORA: Que se cacheen los candidatos durante un tiempo


}