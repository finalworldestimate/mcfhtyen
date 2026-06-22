using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.CampaignBehaviors;

internal class CampaignBehavior : CampaignBehaviorBase
{
	public bool useOne = true;

	public Mission misson2;

	public Agent agent;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
	}
}
