using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;

namespace StoryCamera.BanditSystem.Behaviors;

internal class BanditErronBanditProcessing : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.MapEventEnded.AddNonSerializedListener((object)this, (Action<MapEvent>)MapEventErronBanditProcessing);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void MapEventErronBanditProcessing(MapEvent mapEvent)
	{
	}
}
