using Godot;
using System;

public partial class MoneyDisplay : PanelContainer
{
	[Export]
	public Farm Farm {get; set;} = null;

	private Label lbMoney;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		lbMoney = GetNode<Label>("%lbMoney");

		if (Farm != null)
		{
			lbMoney.Text = Farm.Economics.Money.ToString();
			Farm.Economics.MoneyChanged += OnMoneyChanged;
		}
	}

	

	public override void _ExitTree()
	{
		if (Farm != null)
		{
			Farm.Economics.MoneyChanged -= OnMoneyChanged;
		}
	}

	private void OnMoneyChanged(int money)
	{
		lbMoney.Text = Farm.Economics.Money.ToString();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
