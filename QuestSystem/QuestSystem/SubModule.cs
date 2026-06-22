using System;
using System.Collections.Generic;
using System.Linq;
using QuestSystem.Behaviour;
using QuestSystem.GameModels;
using QuestSystem.QuestManager;
using QuestSystem.QuestMissionLogic;
using SettlementSelfBuild.Behaviors;
using StoryCamera.SceneUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace QuestSystem;

public class SubModule : MBSubModuleBase
{
	public static string DefaultTemplateVillageSettlement = "castle_village_EW3_1";

	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((MBSubModuleBase)this).OnGameStart(game, gameStarterObject);
		if (game.GameType is Campaign)
		{
			CampaignGameStarter val = (CampaignGameStarter)gameStarterObject;
			AddModels(val);
			AddBehaviors(val);
		}
	}

	private void AddModels(CampaignGameStarter campaignStarter)
	{
		campaignStarter.AddModel((GameModel)(object)new SikaEncounterGameMenuModel());
	}

	private void AddBehaviors(CampaignGameStarter gameInitializer)
	{
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new QuestInitBehaviour());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new QuestMainBehaviour());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new QuestUpdateBehaviour());
	}

	protected override void OnApplicationTick(float dt)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		GameStateManager current = GameStateManager.Current;
		GameState obj = ((current != null) ? current.ActiveState : null);
		MapState val;
		if ((val = (MapState)(object)((obj is MapState) ? obj : null)) != null && Input.IsKeyPressed((InputKey)35) && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 0 && QuestResourceTool.questResourceTool == null)
		{
			TextObject val2 = new TextObject("{=strQuestSystem000}Confirm Building New Settlement", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestSystem001}Are you sure you want to establish your settlement here? The Sika clan will help you build your own village here and can continuously develop your settlement. Are you sure to build here?", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strQuestSystem002}Confirm Building", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strQuestSystem003}Cancel Building", (Dictionary<string, object>)null);
			InquiryData val6 = new InquiryData(((object)val2).ToString(), ((object)val3).ToString(), true, true, ((object)val4).ToString(), ((object)val5).ToString(), (Action)ConfirmbuildSettlementButton, (Action)CancelbuildSettlementButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val6, true, false);
		}
		GameStateManager current2 = GameStateManager.Current;
		GameState obj2 = ((current2 != null) ? current2.ActiveState : null);
		if ((val = (MapState)(object)((obj2 is MapState) ? obj2 : null)) != null && !val.MapConversationActive && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 6)
		{
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 7;
			Achieve.SceneUIOne(SikaKnightButton);
		}
	}

	private void ConfirmbuildSettlementButton()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
		string defaultTemplateVillageSettlement = DefaultTemplateVillageSettlement;
		Vec2 position2D = Campaign.Current.MainParty.Position2D;
		SikaSettlementBehavior.CreateAmbitionSettlement(position2D, defaultTemplateVillageSettlement);
		Settlement val = Settlement.Find("MySettlement_0");
		if (val != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment == null)
		{
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment = val;
		}
		CharacterObject val2 = CharacterObject.Find("slave_sally");
		TextObject val3 = new TextObject("{=strQuestSystem004}Congratulations, master. You have successfully established your own settlement!", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(val3, 100, (BasicCharacterObject)(object)val2, "event:/ui/mission/multiplayer/roundstart");
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		ConversationCharacterData val4 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val4))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val5 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val5))._002Ector(val2, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val4, val5);
	}

	private void CancelbuildSettlementButton()
	{
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		Settlement val = Settlement.Find("MySettlement_0");
		if (Hero.MainHero.CurrentSettlement != null && val != null && Hero.MainHero.CurrentSettlement == val)
		{
			mission.AddMissionBehavior((MissionBehavior)(object)new SelfSettlementMission());
		}
		if (Hero.MainHero.CurrentSettlement != null && ((QuestMeetSikaKnight.questMeetSikaKnight != null && Hero.MainHero.CurrentSettlement == QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement) || (SikaQuestSecretLetter.sikaQuestSecretLetter != null && Hero.MainHero.CurrentSettlement == SikaQuestSecretLetter.sikaQuestSecretLetter.QuestSettlement)))
		{
			mission.AddMissionBehavior((MissionBehavior)(object)new QuestSpawnNPCMission());
		}
		if (Hero.MainHero.CurrentSettlement != null && QuestSikaLord.questSikaLord != null && Hero.MainHero.CurrentSettlement == QuestSikaLord.questSikaLord.QuestVillage)
		{
			mission.AddMissionBehavior((MissionBehavior)(object)new QuestSpawnNPCMission());
		}
		if (Hero.MainHero.CurrentSettlement != null && Mission.Current.SceneName.Contains("witch_house"))
		{
			mission.AddMissionBehavior((MissionBehavior)(object)new QuestSpawnNPCMission());
			mission.AddMissionBehavior((MissionBehavior)(object)new QuestWitchHouseLogic());
		}
		if (Hero.MainHero.CurrentSettlement != null && Mission.Current.SceneName.Contains("Levente_Theloserin"))
		{
			mission.AddMissionBehavior((MissionBehavior)(object)new QuestElinVillageLogic());
		}
		if (Hero.MainHero.CurrentSettlement != null && (Mission.Current.SceneName.Contains("player_home") || Mission.Current.SceneName.Contains("player_golden_palace")))
		{
			mission.AddMissionBehavior((MissionBehavior)(object)new QuestPlayerHomeLogic());
		}
	}

	private void SikaKnightButton()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_")));
		if (randomElementInefficiently != null)
		{
			randomElementInefficiently.RemoveParty();
		}
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_sika_knight_leader");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}
}
