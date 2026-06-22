using System;
using StoryCamera.SceneUI.ActivityCycle;
using TaleWorlds.Library;

namespace StoryCamera.SceneUI.ViewModels;

internal class BackgroundView : ViewModel, IActivityCycle
{
	public static BackgroundView Current { get; private set; }

	public string pngName { get; private set; }

	public ActivityCycleState activityCycleState { get; private set; }

	[DataSourceProperty]
	public string PngName
	{
		get
		{
			return pngName;
		}
		set
		{
			if (value != pngName)
			{
				pngName = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PngName");
			}
		}
	}

	public event Action Start;

	public event Action Skippable;

	public event Action Finish;

	public BackgroundView()
	{
		Current = this;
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

	public BackgroundView AddStart(Action start)
	{
		Start += start;
		return this;
	}

	public BackgroundView AddSkippable(Action skippable)
	{
		Skippable += skippable;
		return this;
	}

	public BackgroundView AddFinish(Action finish)
	{
		Finish += finish;
		return this;
	}

	public BackgroundView SetPngName(string pngName)
	{
		PngName = pngName;
		return this;
	}
}
