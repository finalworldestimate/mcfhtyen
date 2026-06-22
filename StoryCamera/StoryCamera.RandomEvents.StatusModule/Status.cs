using System;
using StoryCamera.RandomEvents.RandomEventPoolModule;

namespace StoryCamera.RandomEvents.StatusModule;

public class Status : StatusBase
{
	public Status(string stringId, RandomEventPoolBase randonEventPool, Action<bool> conditionsChanged, Action<RandomEventPoolBase> randomProcessingChanged)
		: base(stringId, randonEventPool, conditionsChanged, randomProcessingChanged)
	{
	}

	public override void AddConditionsChanged(Action<bool> _conditionsChanged)
	{
		base.AddConditionsChanged(_conditionsChanged);
	}

	public override void AddRandomProcessingChanged(Action<RandomEventPoolBase> _randomProcessingChanged)
	{
		base.AddRandomProcessingChanged(_randomProcessingChanged);
	}

	public override void EventResults()
	{
		base.EventResults();
	}

	public override void JudgmentConditions()
	{
		base.JudgmentConditions();
	}

	public override void RandomProcessing()
	{
		base.RandomProcessing();
	}

	public override void SetConditionsChanged(Action<bool> _conditionsChanged)
	{
		base.SetConditionsChanged(_conditionsChanged);
	}

	public override void SetRandomProcessingChanged(Action<RandomEventPoolBase> _randomProcessingChanged)
	{
		base.SetRandomProcessingChanged(_randomProcessingChanged);
	}
}
