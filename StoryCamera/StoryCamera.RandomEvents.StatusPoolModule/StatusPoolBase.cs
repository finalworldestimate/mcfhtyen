using System;
using System.Collections.Generic;
using StoryCamera.RandomEvents.StatusModule;
using TaleWorlds.SaveSystem;

namespace StoryCamera.RandomEvents.StatusPoolModule;

public abstract class StatusPoolBase
{
	[SaveableField(1)]
	public string _stringId;

	[SaveableField(2)]
	private List<StatusBase> _statusBases = new List<StatusBase>();

	[SaveableField(3)]
	private List<Action> _judgmentConditions = new List<Action>();

	[SaveableField(4)]
	private List<Action> _randomProcessing = new List<Action>();

	public List<Action> actions1 = new List<Action>();

	public List<Action> actions2 = new List<Action>();

	public StatusPoolBase(string _stringId)
	{
		this._stringId = _stringId;
	}

	public virtual void AddStatusBases(params StatusBase[] statusBases)
	{
		int num = 0;
		foreach (StatusBase statusBase in statusBases)
		{
			statusBase._myStatusPoolBase = this;
			if (_statusBases.Contains(statusBase))
			{
				_statusBases[num] = statusBase;
			}
			else
			{
				_statusBases.Add(statusBase);
			}
			AddJudgmentConditions(statusBase.JudgmentConditions);
			AddRandomProcessing(statusBase.RandomProcessing);
			num++;
		}
	}

	public virtual void AddJudgmentConditions(params Action[] actions)
	{
		int num = 0;
		foreach (Action action in actions)
		{
			if (_judgmentConditions.Contains(action))
			{
				_judgmentConditions[num] = action;
			}
			else
			{
				_judgmentConditions.Add(action);
			}
			num++;
		}
	}

	public virtual void AddRandomProcessing(params Action[] actions)
	{
		int num = 0;
		foreach (Action action in actions)
		{
			if (_randomProcessing.Contains(action))
			{
				_randomProcessing[num] = action;
			}
			else
			{
				_randomProcessing.Add(action);
			}
			num++;
		}
	}

	public virtual List<Action> GetJudgmentConditions()
	{
		return _judgmentConditions;
	}

	public virtual List<Action> GetRandomProcessing()
	{
		return _randomProcessing;
	}

	public virtual void DeleteEvent(StatusBase statusBase)
	{
		if (_statusBases.Contains(statusBase))
		{
			_statusBases.Remove(statusBase);
		}
	}

	public virtual void DeleteJudgmentConditions(Action action)
	{
		if (_judgmentConditions.Contains(action))
		{
			actions1.Add(action);
		}
	}
}
