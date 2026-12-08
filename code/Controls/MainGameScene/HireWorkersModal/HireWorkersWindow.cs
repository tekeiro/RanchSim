using Godot;
using System;
using System.Collections.Generic;

public partial class HireWorkersWindow : ModalBase
{
	[Export]
	public PackedScene WorkerItem {get; set;} = null;

	[Export]
	public PackedScene JobItem {get; set;} = null;
	
	[Export]
	public MapInteraction mapInteraction {get; set;} = null;

	private HBoxContainer lstJobs;
	private VBoxContainer lstWorkers;
	private Label lbWorkerName;
	private Label lbWorkerSalary;
	private TextureRect workerIcon;

	private Farm farm = null;
	private int nCandidates = 0;

	private Worker _selected;
	private Worker Selected {
		get => _selected;
		set
		{
			_selected = value;
			SetOkEnabled(value != null);
		}
	}

	public event Action<Worker> WorkerSelectedToHire;
	// El antiguo evento "Cancel" ahora es "Cancelled" (heredado de ModalBase)


	public void Init(Farm _farm)
	{
		farm = _farm;
		Selected = null;
	}

	protected override void OnReady()
	{
		lstJobs = GetNode<HBoxContainer>("%lstJobs");
		lstWorkers = GetNode<VBoxContainer>("%lstWorkers");
		lbWorkerName = GetNode<Label>("%lbWorkerName");
		lbWorkerSalary = GetNode<Label>("%lbWorkerSalary");
		workerIcon = GetNode<TextureRect>("%workerIcon");
	}

	protected override bool CanAccept() => Selected != null;

	protected override void OnAccept()
	{
		mapInteraction.BeginPlaceWorker(Selected);
		WorkerSelectedToHire?.Invoke(Selected);
	}

	protected override void OnClosed()
	{
		Selected = null;
	}

	public void ShowModal(int numberOfCandidates)
	{
		nCandidates = numberOfCandidates;
		
		var workerSystem = farm.WorkerSystem;
		
		// rellenar jobs con los jobs item
		lstJobs.RemoveAllChildren();
		foreach(var job in workerSystem.Jobs)
		{
			var jobItemProp = JobItem.Instantiate<HireWorkersJobItem>();
			jobItemProp.Init(job);
			jobItemProp.JobPressed += OnJobTabPressed;
			lstJobs.AddChild(jobItemProp);
		}

		Open();
	}

	private void OnJobTabPressed(JobData job)
	{
		var workerSystem = farm.WorkerSystem;
		var jobType = job.JobType;

		lstWorkers.RemoveAllChildren();
		var workers = workerSystem.GenerateCandidates(jobType, nCandidates);
		foreach (var worker in workers)
		{
			var hireWorkerItem = WorkerItem.Instantiate<HireWorkerItem>();
			hireWorkerItem.Init(worker);
			hireWorkerItem.WorkerSelected += OnWorkerSelected;
			lstWorkers.AddChild(hireWorkerItem);
		}
	}

	private void OnWorkerSelected(Worker worker)
	{
		Selected = worker;
		if (worker != null)
		{
			lbWorkerName.Text = worker.Name;
			lbWorkerSalary.Text = worker.BaseSalary.ToString();
			workerIcon.Texture = worker.Job.Icon;
		}
	}
}
