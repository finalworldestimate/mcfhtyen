using System;
using StoryCamera.RandomEvents.RandomEventPoolModule;
using StoryCamera.RandomEvents.StatusPoolModule;
using TaleWorlds.SaveSystem;

namespace StoryCamera.RandomEvents.StatusModule;

public abstract class StatusBase
{
	[SaveableField(1)]
	public string _stringId;

	[SaveableField(2)]
	public bool _conditions;

	[SaveableField(3)]
	public bool _conditionsEnd = false;

	[SaveableField(4)]
	public RandomEventPoolBase _randonEventPool;

	[SaveableField(5)]
	public StatusPoolBase _myStatusPoolBase;

	[SaveableField(6)]
	public Action<bool> _conditionsChanged;

	[SaveableField(7)]
	public Action<RandomEventPoolBase> _randomProcessingChanged;

	public StatusBase(string stringId, RandomEventPoolBase randonEventPool, Action<bool> conditionsChanged, Action<RandomEventPoolBase> randomProcessingChanged)
	{
		_stringId = stringId;
		_randonEventPool = randonEventPool;
		_conditionsChanged = conditionsChanged;
		_randomProcessingChanged = randomProcessingChanged;
	}

	public virtual void AddConditionsChanged(Action<bool> _conditionsChanged)
	{
		this._conditionsChanged = (Action<bool>)Delegate.Combine(this._conditionsChanged, _conditionsChanged);
	}

	public virtual void AddRandomProcessingChanged(Action<RandomEventPoolBase> _randomProcessingChanged)
	{
		this._randomProcessingChanged = (Action<RandomEventPoolBase>)Delegate.Combine(this._randomProcessingChanged, _randomProcessingChanged);
	}

	public virtual void SetConditionsChanged(Action<bool> _conditionsChanged)
	{
		this._conditionsChanged = _conditionsChanged;
	}

	public virtual void SetRandomProcessingChanged(Action<RandomEventPoolBase> _randomProcessingChanged)
	{
		this._randomProcessingChanged = _randomProcessingChanged;
	}

	public virtual void JudgmentConditions()
	{
		if (_conditionsChanged != null)
		{
			_conditionsChanged(_conditions);
			EventResults();
		}
	}

	public virtual void RandomProcessing()
	{
		if (_randomProcessingChanged != null)
		{
			_randomProcessingChanged(_randonEventPool);
		}
	}

	public virtual void EventResults()
	{
		if (_conditionsEnd)
		{
			_myStatusPoolBase.DeleteEvent(this);
			_myStatusPoolBase.DeleteJudgmentConditions(JudgmentConditions);
		}
	}
}
