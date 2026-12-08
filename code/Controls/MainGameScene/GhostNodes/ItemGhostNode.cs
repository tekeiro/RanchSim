using Godot;
using System;

public partial class ItemGhostNode : Node2D
{

	private bool _showCrop;
	private ItemData _item;

	private Sprite2D icon;

	public void Init(ItemData item, bool showCrop)
	{
		_item = item;
		_showCrop = showCrop;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		icon = GetNode<Sprite2D>("%icon");

		if (_item != null)
		{
			if (_item is SeedData seedData && _showCrop)
			{
				icon.Texture = seedData.Crop.Stages[0].Sprite;
			}
			else
			{
				icon.Texture = _item.Icon;
			}
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
