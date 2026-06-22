using System;
using StoryCamera.SceneUI.ActivityCycle;
using TaleWorlds.Library;

namespace StoryCamera.SceneUI.ViewModels;

internal class TextVM : ViewModel, IActivityCycle
{
	private string text { get; set; }

	private string brush { get; set; }

	private bool isDisplay { get; set; } = false;

	public ActivityCycleState activityCycleState { get; private set; }

	[DataSourceProperty]
	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			if (value != text)
			{
				text = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Text");
			}
		}
	}

	[DataSourceProperty]
	public string Brush
	{
		get
		{
			return brush;
		}
		set
		{
			if (value != brush)
			{
				brush = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Brush");
			}
		}
	}

	[DataSourceProperty]
	public bool IsDisplay
	{
		get
		{
			return isDisplay;
		}
		set
		{
			if (value != isDisplay)
			{
				isDisplay = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsDisplay");
			}
		}
	}

	public event Action Start;

	public event Action Skippable;

	public event Action Finish;

	public TextVM(string text)
	{
		Text = text;
		Brush = "Text26LeftTop";
	}

	public TextVM SetBrush(string brush)
	{
		Brush = brush;
		return this;
	}

	public void OnStart()
	{
		activityCycleState |= ActivityCycleState.Start;
		if (this.Start != null)
		{
			this.Start();
		}
	}

	public void OnSkippable()
	{
		activityCycleState |= ActivityCycleState.Skippable;
		if (this.Skippable != null)
		{
			this.Skippable();
		}
	}

	public void OnFinish()
	{
		activityCycleState |= ActivityCycleState.Finish;
		if (this.Finish != null)
		{
			this.Finish();
		}
	}

	public TextVM SetIsDisplay(bool isDisplay)
	{
		IsDisplay = isDisplay;
		return this;
	}

	public TextVM AddStart(Action start)
	{
		Start += start;
		return this;
	}

	public TextVM AddSkippable(Action skippable)
	{
		Skippable += skippable;
		return this;
	}

	public TextVM AddFinish(Action finish)
	{
		Finish += finish;
		return this;
	}
}
