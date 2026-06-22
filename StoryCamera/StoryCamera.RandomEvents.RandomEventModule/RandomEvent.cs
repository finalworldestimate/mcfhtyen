using System;

namespace StoryCamera.RandomEvents.RandomEventModule;

public class RandomEvent : RandomEventBase
{
	public RandomEvent(string _stringId, int _proportion, int _numberOfRuns, Action _eventResults)
		: base(_stringId, _proportion, _numberOfRuns, _eventResults)
	{
	}

	public override void AddEventResults(Action _eventResults)
	{
		base.AddEventResults(_eventResults);
	}

	public override void EventResults()
	{
		base.EventResults();
	}

	public override void SetEventResults(Action _eventResults)
	{
		base.SetEventResults(_eventResults);
	}
}
