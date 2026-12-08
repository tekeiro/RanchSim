using Godot;
using System;

public partial class CropNode : Node2D
{
	private FarmPlot farmPlot;

	private Sprite2D PlotSprite;
	private Sprite2D CropSprite;

	public FarmPlot FarmPlot => farmPlot;


	public void Init(FarmPlot theFarmPlot)
	{
		farmPlot = theFarmPlot;
		farmPlot.PlotChanged += OnPlotChanged;
		OnPlotChanged(farmPlot);
	}


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PlotSprite = GetNode<Sprite2D>("%Plot");
		CropSprite = GetNode<Sprite2D>("%Crop");
	}

	public override void _ExitTree()
	{
		if (farmPlot != null)
		{
			farmPlot.PlotChanged -= OnPlotChanged;
		}
	}

	private void OnPlotChanged(FarmPlot plot)
	{
		if (plot.Crop != null)
		{
			if (plot.IsAlive)
			{
				CropSprite.Texture = plot.CurrentStage?.Sprite ?? null;
			}
			else
			{
				CropSprite.Texture = plot.Crop.DeadSprite;
			}
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
