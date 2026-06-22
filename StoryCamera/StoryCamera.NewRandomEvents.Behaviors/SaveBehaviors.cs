using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.NewRandomEvents.Globals;
using StoryCamera.NewRandomEvents.RandomEventSetting;
using StoryCamera.NewRandomEvents.SaveSystem;
using TaleWorlds.CampaignSystem;

namespace StoryCamera.NewRandomEvents.Behaviors;

public class SaveBehaviors : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)InitializationCreateMyWarbandBaseDatas);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<Dictionary<string, SaveFunction>>("SaveCharacterObjects", ref SaveGlobals.saveFunctions);
	}

	public void UnitGeneration()
	{
		for (int i = 0; i < SaveGlobals.saveFunctions.Keys.Count; i++)
		{
			foreach (RandomEventBase item in SaveGlobals.MyRandomEventBase)
			{
				if (item.Id == SaveGlobals.saveFunctions[SaveGlobals.saveFunctions.Keys.ToList()[i]].Id)
				{
					SaveGlobals.saveFunctions[SaveGlobals.saveFunctions.Keys.ToList()[i]].Extract(item);
				}
			}
		}
	}

	public void InitializationCreateMyWarbandBaseDatas(CampaignGameStarter campaignGameSystemStarter)
	{
		UnitGeneration();
	}
}
