using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace TheLandOfSika.Behaviors;

internal class AiSpecialClanPartyBehavior : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener((object)this, (Action<MobileParty, PartyThinkParams>)AiHourlyTick);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void AiHourlyTick(MobileParty mobileParty, PartyThinkParams p)
	{
	}
}
