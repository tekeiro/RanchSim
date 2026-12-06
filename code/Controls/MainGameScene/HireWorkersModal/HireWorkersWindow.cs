using Godot;
using System;
using System.Collections.Generic;

public partial class HireWorkersWindow : Control
{
	[Export]
	public PackedScene WorkerItem {get; set;} = null;

	[Export]
	public PackedScene JobItem {get; set;} = null;
	
	[Export]
	public MapInteraction mapInteraction {get; set;} = null;

	private HBoxContainer lstJobs;
	private VBoxContainer lstWorkers;
	private TextureButton btnOk;
	private TextureButton btnCancel;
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
			btnOk.Disabled = value == null;
		}
	}

	public event Action<Worker> WorkerSelectedToHire;
	public event Action Cancel;


	public void Init(Farm _farm)
	{
		farm = _farm;
		Selected = null;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		lstJobs = GetNode<HBoxContainer>("%lstJobs");
		lstWorkers = GetNode<VBoxContainer>("%lstWorkers");
		btnOk = GetNode<TextureButton>("%btnOk");
		btnCancel = GetNode<TextureButton>("%btnCancel");
		lbWorkerName = GetNode<Label>("%lbWorkerName");
		lbWorkerSalary = GetNode<Label>("%lbWorkerSalary");
		workerIcon = GetNode<TextureRect>("%workerIcon");


		btnOk.Pressed += OnBtnOkPressed;
		btnCancel.Pressed += OnBtnCancelPressed;
	}

	public override void _ExitTree()
	{
		btnOk.Pressed -= OnBtnOkPressed;
		btnCancel.Pressed -= OnBtnCancelPressed;
	}

	private void OnBtnOkPressed()
	{
		if (Selected != null)
		{
			mapInteraction.BeginPlaceWorker(Selected);
			WorkerSelectedToHire?.Invoke(Selected);
		}
		Hide();
		Selected = null;
	}

	private void OnBtnCancelPressed()
	{
		Hide();
		Cancel?.Invoke();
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
		

		Visible = true;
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

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
