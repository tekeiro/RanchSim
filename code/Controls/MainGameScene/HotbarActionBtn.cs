using Godot;
using System;

public partial class HotbarActionBtn : TextureButton
{

	[Export]
	public Texture2D IconTexture = null;

	[Export]
	public HotbarActions Action = HotbarActions.HireWorkers;

	public Action<HotbarActions> ActionPressed;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (IconTexture != null)
		{
			var theIcon = GetNode<TextureRect>("icon");
			theIcon.Texture = IconTexture;
		}

		Pressed += OnHotbarActionPressed;
	}

    public override void _ExitTree()
    {
        Pressed -= OnHotbarActionPressed;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnHotbarActionPressed()
    {
        ActionPressed?.Invoke(Action);
    }

}
