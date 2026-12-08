using Godot;
using System;

public partial class SeedGridItem : TextureButton
{

	private SeedData Seed {get; set; }

	private TextureRect icon;

	public Action<SeedData> Selected;

	public void Init(SeedData seed)
	{
		Seed = seed;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		icon = GetNode<TextureRect>("%icon");
		icon.Texture = Seed.Icon;
		Pressed += OnSeedSelectedPressed;
	}

	public override void _ExitTree()
	{
		Pressed -= OnSeedSelectedPressed;
	}

	private void OnSeedSelectedPressed()
	{
		Selected?.Invoke(Seed);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
