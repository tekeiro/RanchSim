

using System.Reflection.Metadata.Ecma335;

public class Worker
{
    public JobData Job {get;}
    public string Name {get; }
    public int BaseSalary {get; }

    public Worker(JobData job, string name, int baseSalary)
    {
        Job = job;
        Name = name;
        BaseSalary = baseSalary;
    }


}