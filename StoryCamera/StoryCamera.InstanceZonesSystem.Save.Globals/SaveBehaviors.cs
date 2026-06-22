using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.InstanceZonesSystem.Realization;
using TaleWorlds.CampaignSystem;

namespace StoryCamera.InstanceZonesSystem.Save.Globals;

public class SaveBehaviors : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)InitializationCreate);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<Dictionary<string, SaveFunction>>("SaveInstanceZones", ref SaveGlobals.saveFunctions);
	}

	public void UnitGeneration()
	{
		for (int i = 0; i < SaveGlobals.saveFunctions.Keys.Count; i++)
		{
			foreach (InstanceZones saveData in SaveGlobals.SaveDatas)
			{
				if (saveData.ComponentizationId == SaveGlobals.saveFunctions[SaveGlobals.saveFunctions.Keys.ToList()[i]].Id)
				{
					SaveGlobals.saveFunctions[SaveGlobals.saveFunctions.Keys.ToList()[i]].Extract(saveData);
				}
			}
		}
	}

	public void InitializationCreate(CampaignGameStarter campaignGameSystemStarter)
	{
		UnitGeneration();
	}
}
