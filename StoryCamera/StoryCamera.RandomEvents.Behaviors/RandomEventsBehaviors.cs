using System;
using StoryCamera.RandomEvents.StatusPoolModule;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace StoryCamera.RandomEvents.Behaviors;

public class RandomEventsBehaviors : CampaignBehaviorBase
{
	[SaveableField(0)]
	public static StatusPool statusPoolDay = new StatusPool("day");

	[SaveableField(1)]
	public static StatusPool statusPoolHour = new StatusPool("hour");

	[SaveableField(2)]
	public static StatusPool statusPoolTick = new StatusPool("tick");

	public override void RegisterEvents()
	{
		CampaignEvents.TickEvent.AddNonSerializedListener((object)this, (Action<float>)Tick);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)Day);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)Hour);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<StatusPool>("statusPoolDay", ref statusPoolDay);
		dataStore.SyncData<StatusPool>("statusPoolHour", ref statusPoolHour);
		dataStore.SyncData<StatusPool>("statusPoolTick", ref statusPoolTick);
	}

	public void NewFileInitialization()
	{
		statusPoolDay = new StatusPool("day");
		statusPoolHour = new StatusPool("hour");
		statusPoolTick = new StatusPool("tick");
	}

	public void Day()
	{
		if (statusPoolDay.GetJudgmentConditions() != null)
		{
			foreach (Action judgmentCondition in statusPoolDay.GetJudgmentConditions())
			{
				judgmentCondition();
			}
			if (statusPoolDay.actions1 != null)
			{
				foreach (Action item in statusPoolDay.actions1)
				{
					if (statusPoolDay.GetJudgmentConditions().Contains(item))
					{
						statusPoolDay.GetJudgmentConditions().Remove(item);
					}
				}
			}
		}
		if (statusPoolDay.GetRandomProcessing() == null)
		{
			return;
		}
		foreach (Action item2 in statusPoolDay.GetRandomProcessing())
		{
			item2();
		}
		if (statusPoolDay.actions2 == null)
		{
			return;
		}
		foreach (Action item3 in statusPoolDay.actions2)
		{
			if (statusPoolDay.GetRandomProcessing().Contains(item3))
			{
				statusPoolDay.GetRandomProcessing().Remove(item3);
			}
		}
	}

	public void Hour()
	{
		if (statusPoolHour.GetJudgmentConditions() != null)
		{
			foreach (Action judgmentCondition in statusPoolHour.GetJudgmentConditions())
			{
				judgmentCondition();
			}
			if (statusPoolHour.actions1 != null)
			{
				foreach (Action item in statusPoolHour.actions1)
				{
					if (statusPoolHour.GetJudgmentConditions().Contains(item))
					{
						statusPoolHour.GetJudgmentConditions().Remove(item);
					}
				}
			}
		}
		if (statusPoolHour.GetRandomProcessing() == null)
		{
			return;
		}
		foreach (Action item2 in statusPoolHour.GetRandomProcessing())
		{
			item2();
		}
		if (statusPoolHour.actions2 == null)
		{
			return;
		}
		foreach (Action item3 in statusPoolHour.actions2)
		{
			if (statusPoolHour.GetRandomProcessing().Contains(item3))
			{
				statusPoolHour.GetRandomProcessing().Remove(item3);
			}
		}
	}

	public void Tick(float dt)
	{
		if (statusPoolTick.GetJudgmentConditions() != null)
		{
			foreach (Action judgmentCondition in statusPoolTick.GetJudgmentConditions())
			{
				judgmentCondition();
			}
			if (statusPoolTick.actions1 != null)
			{
				foreach (Action item in statusPoolTick.actions1)
				{
					if (statusPoolTick.GetJudgmentConditions().Contains(item))
					{
						statusPoolTick.GetJudgmentConditions().Remove(item);
					}
				}
			}
		}
		if (statusPoolTick.GetRandomProcessing() == null)
		{
			return;
		}
		foreach (Action item2 in statusPoolTick.GetRandomProcessing())
		{
			item2();
		}
		if (statusPoolTick.actions2 == null)
		{
			return;
		}
		foreach (Action item3 in statusPoolTick.actions2)
		{
			if (statusPoolTick.GetRandomProcessing().Contains(item3))
			{
				statusPoolTick.GetRandomProcessing().Remove(item3);
			}
		}
	}
}
