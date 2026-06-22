using System;
using System.Collections.Generic;
using StoryCamera.RandomEvents.RandomEventModule;
using TaleWorlds.SaveSystem;

namespace StoryCamera.RandomEvents.RandomEventPoolModule;

public abstract class RandomEventPoolBase
{
	[SaveableField(0)]
	public string _stringId;

	[SaveableField(1)]
	public List<RandomEventBase> randomEvents = new List<RandomEventBase>();

	[SaveableField(2)]
	public Action<List<RandomEventBase>> _percentageCalculation;

	public RandomEventPoolBase(string _stringId, Action<List<RandomEventBase>> _percentageCalculation)
	{
		this._stringId = _stringId;
		this._percentageCalculation = _percentageCalculation;
	}

	public virtual void AddRandomEvents(params RandomEventBase[] randomEventBases)
	{
		int num = 0;
		foreach (RandomEventBase randomEventBase in randomEventBases)
		{
			randomEventBase._myrandonEventPoolBase = this;
			if (randomEvents.Contains(randomEventBase))
			{
				randomEvents[num] = randomEventBase;
			}
			else
			{
				randomEvents.Add(randomEventBase);
			}
			num++;
		}
	}

	public virtual void PercentageCalculation()
	{
		if (_percentageCalculation != null)
		{
			_percentageCalculation(randomEvents);
		}
	}

	public virtual void DeleteEvent(RandomEventBase randomEvent)
	{
		if (randomEvents.Contains(randomEvent))
		{
			randomEvents.Remove(randomEvent);
		}
	}
}
