using Godot;
using System;

[GlobalClass]
public partial class WorkerNamesData : Resource
{
	
	[Export]
	public string[] FirstNames {get; set;} = [];

	[Export]
	public string[] LastNames {get; set;} = [];


	public string PickName(RandomNumberGenerator rng)
	{
		if (FirstNames.IsEmpty() || LastNames.IsEmpty())
			return "";

		var firstName = FirstNames[rng.RandiRange(0, FirstNames.Length - 1)];
		var lastName = LastNames[rng.RandiRange(0, LastNames.Length -1)];

		return $"{firstName} {lastName}";
	} 

}
