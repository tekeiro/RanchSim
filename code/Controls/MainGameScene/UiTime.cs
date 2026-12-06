using Godot;
using System;

public partial class UiTime : PanelContainer
{

	[Export]
	public Farm Farm {get; set;} = null;

	private Label lbTime;
	private TextureButton btnPaused;
	private TextureButton btnNormal;
	private TextureButton btnFast;
	private TextureButton btnFastest;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		lbTime = GetNode<Label>("%lbTime");
		btnPaused = GetNode<TextureButton>("%btnPaused");
		btnNormal = GetNode<TextureButton>("%btnNormal");
		btnFast = GetNode<TextureButton>("%btnFast");
		btnFastest = GetNode<TextureButton>("%btnFastest");

		var btnGroup = new ButtonGroup();
		btnGroup.GetButtons().Add(btnNormal);
		btnGroup.GetButtons().Add(btnPaused);
		btnGroup.GetButtons().Add(btnFast);
		btnGroup.GetButtons().Add(btnFastest);

		btnPaused.ToggleMode = true;
		btnNormal.ToggleMode = true;
		btnFast.ToggleMode = true;
		btnFastest.ToggleMode = true;

		btnPaused.ButtonGroup = btnGroup;
		btnNormal.ButtonGroup = btnGroup;
		btnFast.ButtonGroup = btnGroup;
		btnFastest.ButtonGroup = btnGroup;

		btnPaused.Pressed += OnBtnPausedClicked;
		btnNormal.Pressed += OnBtnNormalClicked;
		btnFast.Pressed += OnBtnFastClicked;
		btnFastest.Pressed += OnBtnFastestClicked;

		if (Farm != null && Farm.TimeSystem != null)
		{
			Farm.TimeSystem.SpeedChanged += OnGameSpeedChanged;
			Farm.TimeSystem.MinutePassed += OnGameTimeChanged;
			RefreshUIGameSpeed();
		}
	}

	public override void _ExitTree()
	{
		btnPaused.Pressed -= OnBtnPausedClicked;
		btnNormal.Pressed -= OnBtnNormalClicked;
		btnFast.Pressed -= OnBtnFastClicked;
		btnFastest.Pressed -= OnBtnFastestClicked;

		if (Farm != null && Farm.TimeSystem != null)
		{
			Farm.TimeSystem.SpeedChanged -= OnGameSpeedChanged;
			Farm.TimeSystem.MinutePassed -= OnGameTimeChanged;
		}
	}

	private void OnGameTimeChanged(GameTimestamp timestamp)
	{
		if (Farm != null && Farm.TimeSystem != null)
		{
			lbTime.Text = FormatTime(Farm.TimeSystem.Now);
		}
	}

	private void RefreshUIGameSpeed()
	{
		if (Farm != null && Farm.TimeSystem != null)
		{
			switch(Farm.TimeSystem.Speed)
			{
				case GameSpeed.Paused:
					btnPaused.SetPressedNoSignal(true);
					break;
				case GameSpeed.Normal:
					btnNormal.SetPressedNoSignal(true);
					break;
				case GameSpeed.Fast:
					btnFast.SetPressedNoSignal(true);
					break;
				case GameSpeed.Faster:
					btnFastest.SetPressedNoSignal(true);
					break;
			}
		}
	}

	private void OnGameSpeedChanged(GameSpeed speed)
	{
		RefreshUIGameSpeed();
	}

	private void ChangeGameSpeed(GameSpeed gameSpeed)
	{
		if (Farm != null && Farm.TimeSystem != null)
		{
			Farm.TimeSystem.SetGameSpeed(gameSpeed);
		}
	}

	private void OnBtnFastestClicked()
	{
		ChangeGameSpeed(GameSpeed.Faster);
	}

	private void OnBtnFastClicked()
	{
		ChangeGameSpeed(GameSpeed.Fast);
	}

	private void OnBtnNormalClicked()
	{
		ChangeGameSpeed(GameSpeed.Normal);
	}

	private void OnBtnPausedClicked()
	{
		ChangeGameSpeed(GameSpeed.Paused);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

	private string FormatTime(GameTimestamp date)
	{
		return $"{date.Day} {FormatSeason(date.Season)} {date.Year} {date.Hour:00}:{date.Minute:00}";
	}

	private object FormatSeason(Season season)
	{
		switch (season)
		{
			case Season.Spring: return "Primavera";
			case Season.Summer: return "Verano";
			case Season.Fall: return "Otoño";
			case Season.Winter: return "Invierno";
			default: return "";
		}
	}
}
