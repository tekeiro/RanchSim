using Godot;
using System;

[GlobalClass]
public partial class JobData : GameData
{
	[Export]
	public Texture2D Icon {get; set;} = null;

	[Export]
	public Jobs JobType {get; set;} = Jobs.Farmer;

	[Export]
	public int SalaryMin {get; set;} = 0;

	[Export]
	public int SalaryMax {get; set;} = 0;

}
