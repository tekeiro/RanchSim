using System;
using System.Collections.Generic;
using Godot;


public partial class CropController : Node2D
{
    [Export]
	public Farm Farm {get; set;} = null;

	[Export]
	public TileMapLayer Ground {get; set; } = null;

    [Export]
    public PackedScene CropNodeScene {get; set;} = null;

    
    private Dictionary<Vector2I, CropNode> cells = new();

    private CropSystem cropSystem;

    // Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        if (Farm != null)
        {
            cropSystem = Farm.CropSystem;

            cropSystem.PlotAdded += OnPlotAdded;
            cropSystem.PlotRemoved += OnPlotRemoved;
        }
    }

	public override void _ExitTree()
	{
        if (Farm != null)
        {
            cropSystem.PlotAdded -= OnPlotAdded;
            cropSystem.PlotRemoved -= OnPlotRemoved;
        }
	}

    private void OnPlotAdded(Vector2I cellPos, FarmPlot plot)
    {
        var cropNode = CropNodeScene.Instantiate<CropNode>();
        cropNode.Init(plot);
        AddChild(cropNode);
        cropNode.GlobalPosition = Ground.ToGlobal(Ground.MapToLocal(cellPos));
        cells[cellPos] = cropNode;
    }

    private void OnPlotRemoved(Vector2I cellPos, FarmPlot plot)
    {
        cells[cellPos]?.QueueFree();
        cells.Remove(cellPos);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
        
	}


}