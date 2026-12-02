using Godot;
using System;

public partial class HireWorkerItem : PanelContainer
{

	private Worker Worker {get; set;} = null;

	private TextureRect workerIcon;
	private Label lbWorkerJob;
	private Label lbWorkerSalary;

	public event Action<Worker> WorkerSelected;

	public void Init(Worker worker)
	{
		Worker = worker;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Para que se note que la fila es pulsable
		MouseEntered += () => SelfModulate = new Color(1.2f, 1.2f, 1.2f);
		MouseExited  += () => SelfModulate = Colors.White;

		workerIcon = GetNode<TextureRect>("%workerIcon");
		lbWorkerJob = GetNode<Label>("%lbWorkerJob");
		lbWorkerSalary = GetNode<Label>("%lbWorkerSalary");

		if (Worker != null)
		{
			workerIcon.Texture = Worker.Job.Icon;
			lbWorkerJob.Text = Worker.Job.DisplayName;
			lbWorkerSalary.Text = Worker.BaseSalary.ToString();
		}
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
		{
			WorkerSelected?.Invoke(Worker);
			AcceptEvent();
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
