using System;
using TaleWorlds.CampaignSystem;

namespace TheLandOfSika.Behaviors;

internal class SikaClanBehavior : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)SikaClanDaily);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void SikaClanDaily()
	{
		foreach (Clan item in Clan.All)
		{
			if (item.IsMinorFaction)
			{
				item.Leader.Gold = item.Leader.Gold + 100;
			}
		}
	}
}
