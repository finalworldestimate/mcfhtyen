using System;
using System.Collections.ObjectModel;
using System.Linq;
using StoryCamera.SceneUI.ActivityCycle;
using TaleWorlds.Library;

namespace StoryCamera.SceneUI.ViewModels;

internal class TextObjectView : ViewModel, IActivityCycle
{
	public bool isVerticalBottomToTop { get; private set; } = false;

	private string brush { get; set; }

	public bool isNormal { get; private set; } = true;

	public bool isDisplay { get; set; } = false;

	public int x { get; private set; }

	public int y { get; private set; }

	private MBBindingList<TextVM> text { get; set; } = new MBBindingList<TextVM>();

	public ActivityCycleState activityCycleState { get; private set; }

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

	[DataSourceProperty]
	public MBBindingList<TextVM> Text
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
	public bool IsVerticalBottomToTop
	{
		get
		{
			return isVerticalBottomToTop;
		}
		set
		{
			if (value != isVerticalBottomToTop)
			{
				isVerticalBottomToTop = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsVerticalBottomToTop");
			}
		}
	}

	[DataSourceProperty]
	public bool IsNormal
	{
		get
		{
			return isNormal;
		}
		set
		{
			if (value != isNormal)
			{
				isNormal = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsNormal");
			}
		}
	}

	[DataSourceProperty]
	public int X
	{
		get
		{
			return x;
		}
		set
		{
			if (value != x)
			{
				x = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "X");
			}
		}
	}

	[DataSourceProperty]
	public int Y
	{
		get
		{
			return y;
		}
		set
		{
			if (value != y)
			{
				y = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Y");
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

	public event Action Start;

	public event Action Skippable;

	public event Action Finish;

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

	public TextObjectView AddStart(Action start)
	{
		Start += start;
		return this;
	}

	public TextObjectView AddSkippable(Action skippable)
	{
		Skippable += skippable;
		return this;
	}

	public TextObjectView AddFinish(Action finish)
	{
		Finish += finish;
		return this;
	}

	public TextObjectView SetIsVerticalBottomToTop(bool isVerticalBottomToTop)
	{
		IsVerticalBottomToTop = isVerticalBottomToTop;
		IsNormal = !isVerticalBottomToTop;
		return this;
	}

	public TextObjectView SetText(string text)
	{
		foreach (char item in text.ToList())
		{
			((Collection<TextVM>)(object)Text).Add(new TextVM(item.ToString()));
		}
		return this;
	}

	public TextObjectView SetBrush(string brush)
	{
		foreach (TextVM item in (Collection<TextVM>)(object)Text)
		{
			item.SetBrush(brush);
		}
		return this;
	}

	public TextObjectView SetX(int x)
	{
		X = x;
		return this;
	}

	public TextObjectView SetY(int y)
	{
		Y = y;
		return this;
	}

	public TextObjectView SetIsDisplay(bool isDisplay)
	{
		IsDisplay = isDisplay;
		return this;
	}
}
