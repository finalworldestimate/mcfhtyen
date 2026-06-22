using System;
using System.Collections.Generic;
using StoryCamera.RandomEvents.RandomEventModule;

namespace StoryCamera.RandomEvents.RandomEventPoolModule;

public class RandomEventPool : RandomEventPoolBase
{
	public RandomEventPool(string _stringId, Action<List<RandomEventBase>> _percentageCalculation)
		: base(_stringId, _percentageCalculation)
	{
	}

	public override void AddRandomEvents(params RandomEventBase[] randomEventBases)
	{
		base.AddRandomEvents(randomEventBases);
	}

	public override void DeleteEvent(RandomEventBase randomEvent)
	{
		base.DeleteEvent(randomEvent);
	}

	public override void PercentageCalculation()
	{
		base.PercentageCalculation();
	}
}
