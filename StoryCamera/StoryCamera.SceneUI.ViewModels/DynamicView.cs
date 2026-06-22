using System;
using StoryCamera.SceneUI.ActivityCycle;
using TaleWorlds.Library;

namespace StoryCamera.SceneUI.ViewModels;

internal class DynamicView : ViewModel, IActivityCycle
{
	public string pngName { get; private set; }

	public int pngWidth { get; private set; }

	public int pngHeight { get; private set; }

	public float x { get; private set; }

	public float y { get; private set; }

	public float Originalx { get; private set; }

	public float Originaly { get; private set; }

	public float Slope { get; private set; } = 0f;

	public float TransformationNumber { get; private set; } = 0f;

	public float Count { get; private set; } = 0f;

	public float OffsetDegree { get; private set; } = 0f;

	public float SlopeCalculation { get; private set; } = 0f;

	public bool IsReverseMove { get; private set; } = false;

	public ActivityCycleState activityCycleState { get; private set; }

	[DataSourceProperty]
	public int PngWidth
	{
		get
		{
			return pngWidth;
		}
		set
		{
			if (value != pngWidth)
			{
				pngWidth = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PngWidth");
			}
		}
	}

	[DataSourceProperty]
	public int PngHeight
	{
		get
		{
			return pngHeight;
		}
		set
		{
			if (value != pngHeight)
			{
				pngHeight = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PngHeight");
			}
		}
	}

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

	[DataSourceProperty]
	public float X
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
	public float Y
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

	public event Action Start;

	public event Action Skippable;

	public event Action Finish;

	public DynamicView()
	{
		Start += Move;
	}

	private void Move()
	{
		if (Count <= SlopeCalculation)
		{
			float num = (0f - Slope) * MathF.Pow(Count - SlopeCalculation, 2f) + OffsetDegree;
			AddX(IsReverseMove ? (0f - MathF.Abs(TransformationNumber - num)) : MathF.Abs(TransformationNumber - num));
		}
		else
		{
			if (TransformationNumber == 0f)
			{
				TransformationNumber = OffsetDegree;
			}
			else
			{
				TransformationNumber = 0f;
			}
			Count = 0f;
		}
		Count += 0.01f;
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

	public DynamicView AddStart(Action start)
	{
		Start += start;
		return this;
	}

	public DynamicView AddSkippable(Action skippable)
	{
		Skippable += skippable;
		return this;
	}

	public DynamicView AddFinish(Action finish)
	{
		Finish += finish;
		return this;
	}

	public DynamicView SetPngName(string pngName)
	{
		PngName = pngName;
		return this;
	}

	public DynamicView SetPngWidth(int pngWidth)
	{
		PngWidth = pngWidth;
		return this;
	}

	public DynamicView SetPngHeight(int pngHeight)
	{
		PngHeight = pngHeight;
		return this;
	}

	public DynamicView SetX(float x)
	{
		X = x;
		Originalx = x;
		return this;
	}

	public DynamicView AddX(float x)
	{
		X = Originalx + x;
		return this;
	}

	public DynamicView SetSlopeAndOffsetDegree(float slope, float offsetDegree)
	{
		Slope = slope;
		OffsetDegree = offsetDegree;
		SlopeCalculation = MathF.Sqrt(offsetDegree / slope);
		return this;
	}

	public DynamicView SetSlope(float slope)
	{
		Slope = slope;
		SlopeCalculation = MathF.Sqrt(OffsetDegree / slope);
		return this;
	}

	public DynamicView SetOffsetDegree(float offsetDegree)
	{
		OffsetDegree = offsetDegree;
		SlopeCalculation = MathF.Sqrt(offsetDegree / Slope);
		return this;
	}

	public DynamicView SetY(float y)
	{
		Y = y;
		Originaly = y;
		return this;
	}

	public DynamicView AddY(float y)
	{
		Y = Originaly + y;
		return this;
	}

	public DynamicView SetReverseMove(bool isReverseMove)
	{
		IsReverseMove = isReverseMove;
		return this;
	}
}
