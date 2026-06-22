using System;
using StoryCamera.RandomEvents.RandomEventPoolModule;
using TaleWorlds.SaveSystem;

namespace StoryCamera.RandomEvents.RandomEventModule;

public abstract class RandomEventBase
{
	[SaveableField(0)]
	public string _stringId;

	[SaveableField(1)]
	public int _proportion;

	[SaveableField(2)]
	public int _numberOfRuns;

	[SaveableField(3)]
	public bool _conditionsEnd = false;

	[SaveableField(4)]
	public Action _eventResults;

	[SaveableField(5)]
	public RandomEventPoolBase _myrandonEventPoolBase;

	public RandomEventBase(string _stringId, int _proportion, int _numberOfRuns, Action _eventResults)
	{
		this._stringId = _stringId;
		this._proportion = _proportion;
		this._numberOfRuns = _numberOfRuns;
		this._eventResults = _eventResults;
	}

	public virtual void AddEventResults(Action _eventResults)
	{
		this._eventResults = (Action)Delegate.Combine(this._eventResults, _eventResults);
	}

	public virtual void SetEventResults(Action _eventResults)
	{
		this._eventResults = _eventResults;
	}

	public virtual void EventResults()
	{
		if (_numberOfRuns != 0 && !_conditionsEnd)
		{
			if (_eventResults != null)
			{
				_eventResults();
				_numberOfRuns--;
			}
		}
		else
		{
			_myrandonEventPoolBase.DeleteEvent(this);
		}
	}
}
