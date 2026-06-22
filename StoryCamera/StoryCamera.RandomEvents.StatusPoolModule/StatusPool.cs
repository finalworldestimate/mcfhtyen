using System;
using System.Collections.Generic;
using StoryCamera.RandomEvents.StatusModule;

namespace StoryCamera.RandomEvents.StatusPoolModule;

public class StatusPool : StatusPoolBase
{
	public StatusPool(string _stringId)
		: base(_stringId)
	{
	}

	public override void AddJudgmentConditions(params Action[] actions)
	{
		base.AddJudgmentConditions(actions);
	}

	public override void AddRandomProcessing(params Action[] actions)
	{
		base.AddRandomProcessing(actions);
	}

	public override void AddStatusBases(params StatusBase[] statusBases)
	{
		base.AddStatusBases(statusBases);
	}

	public override void DeleteEvent(StatusBase statusBase)
	{
		base.DeleteEvent(statusBase);
	}

	public override void DeleteJudgmentConditions(Action action)
	{
		base.DeleteJudgmentConditions(action);
	}

	public override List<Action> GetJudgmentConditions()
	{
		return base.GetJudgmentConditions();
	}

	public override List<Action> GetRandomProcessing()
	{
		return base.GetRandomProcessing();
	}
}
