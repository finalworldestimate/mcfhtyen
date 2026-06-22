using System;
using System.Collections.Generic;

namespace StoryCamera.NewRandomEvents.RandomEventSetting;

public abstract class RandomEventBase
{
	public abstract string Id { get; set; }

	public abstract bool IsPermittedOperation { get; set; }

	public abstract List<RandomEventBase> RandomEvent { get; }

	public abstract int Count { get; set; }

	public abstract int Count2 { get; set; }

	public abstract float Weight { get; set; }

	public abstract bool IsPermanent { get; set; }

	public abstract Action NotSatisfiedEvent { get; set; }

	public abstract Func<bool> ConditionalJudgment { get; set; }

	public abstract Action OperationEvent { get; set; }

	public abstract bool IsNoRandom { get; }

	public abstract (int minimum, int maximum) IntervalRange { get; set; }

	public abstract int IntervalTime { get; set; }

	public abstract int IntervalTimeCount { get; set; }

	public abstract float FluctuationValue { get; set; }

	public abstract RandomEventBase Add(params RandomEventBase[] randomEvent);

	public abstract void Run();

	public abstract void Extract();
}
