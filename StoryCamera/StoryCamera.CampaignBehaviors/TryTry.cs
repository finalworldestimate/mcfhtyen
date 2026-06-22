using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.ScenePresetMissionLogics;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.CampaignBehaviors;

internal class TryTry : CampaignBehaviorBase
{
	public bool useOne = true;

	public bool SkipTutorialMission { get; private set; }

	public override void RegisterEvents()
	{
		CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener((object)this, (Action)OnCharacterCreationIsOver);
		CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener((object)this, (Action<IMission>)FindBattle);
		CampaignEvents.ConversationEnded.AddNonSerializedListener((object)this, (Action<CharacterObject>)OnConversationEnded);
		CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnDisabled);
	}

	private void OnDisabled(CampaignGameStarter campaignGameStarter)
	{
		IEnumerable<Hero> enumerable = ((IEnumerable<Hero>)Clan.PlayerClan.Heroes).Where((Hero h) => h != Hero.MainHero);
		foreach (Hero item in enumerable)
		{
			item.ChangeState((CharacterStates)6);
		}
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void OnConversationEnded(CharacterObject obj)
	{
		if (obj != null && ((MBObjectBase)obj).StringId.Contains("story_caravan_master"))
		{
			FirstScenePreset.flag10 = true;
		}
	}

	public void FindBattle(IMission misson)
	{
		if (useOne)
		{
			useOne = false;
		}
	}

	private void OnCharacterCreationIsOver()
	{
		NewSelfSettlementMissionMethod.OpenSikaFirstNight("sika_first_night");
	}
}
