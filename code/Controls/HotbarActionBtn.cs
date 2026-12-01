using Godot;
using System;

public partial class HotbarActionBtn : TextureButton
{

	[Export]
	public Texture2D IconTexture = null;

	[Export]
	public HotbarActions Action = HotbarActions.HireWorkers;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (IconTexture != null)
		{
			var theIcon = GetNode<TextureRect>("icon");
			theIcon.Texture = IconTexture;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
