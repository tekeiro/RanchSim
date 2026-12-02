using Godot;
using System;

public abstract partial class GameData : Resource
{
	[Export]
	public string Id {get; set;} = "";

	[Export]
	public string DisplayName {get; set;} = "";
}
