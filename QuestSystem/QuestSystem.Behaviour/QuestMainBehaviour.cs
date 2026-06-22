using System;
using System.Collections.Generic;
using System.Linq;
using BaseOverhaul.GameData;
using BaseOverhaul.Utils;
using QuestSystem.QuestManager;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.Behaviour;

public class QuestMainBehaviour : CampaignBehaviorBase
{
	public bool isGameStarted = false;

	public bool isFirstMissionEnd = false;

	public static Vec2 playerBeginPosition;

	public override void RegisterEvents()
	{
		CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener((object)this, (Action<IMission>)FirstMissionEnd);
		CampaignEvents.TickEvent.AddNonSerializedListener((object)this, (Action<float>)TickEvent);
		CampaignEvents.WeeklyTickEvent.AddNonSerializedListener((object)this, (Action)AbleBanishLandEvent);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<bool>("_isGameStarted", ref isGameStarted);
		dataStore.SyncData<Vec2>("_playerBeginPosition", ref playerBeginPosition);
		dataStore.SyncData<SikaQuestFirst>("_sikaQuestFirst", ref SikaQuestFirst.sikaQuestFirst);
		dataStore.SyncData<SikaQuestPlayerSettlement>("_sikaQuestPlayerSettlement", ref SikaQuestPlayerSettlement.sikaQuestPlayerSettlement);
		dataStore.SyncData<SikaQuestSaveSlaves>("_sikaQuestSaveSlaves", ref SikaQuestSaveSlaves.sikaQuestSaveSlaves);
		dataStore.SyncData<SikaQuestSecretLetter>("_sikaQuestSecretLetter", ref SikaQuestSecretLetter.sikaQuestSecretLetter);
		dataStore.SyncData<QuestMeetSikaKnight>("_QuestSettlement", ref QuestMeetSikaKnight.questMeetSikaKnight);
		dataStore.SyncData<JournalLog>("_sikaStoryBeginLog", ref SikaQuestFirst.SikaStoryBeginLog);
		dataStore.SyncData<JournalLog>("_sikaStoryBanditLog", ref SikaQuestFirst.SikaStoryBanditLog);
		dataStore.SyncData<QuestPlayerHouse>("_QuestPlayerHouse", ref QuestPlayerHouse.questPlayerHouse);
		dataStore.SyncData<QuestResourceTool>("_questResourceTool", ref QuestResourceTool.questResourceTool);
		dataStore.SyncData<QuestSikaLord>("_questSikaLord", ref QuestSikaLord.questSikaLord);
		dataStore.SyncData<QuestWiseSage>("_questWiseSage", ref QuestWiseSage.questWiseSage);
		dataStore.SyncData<QuestBlueIce>("_questBlueIce", ref QuestBlueIce.questBlueIce);
		dataStore.SyncData<QuestBanditXiang>("_questBanditXiang", ref QuestBanditXiang.questBanditXiang);
		dataStore.SyncData<QuestSikaHistoryKajer>("_questSikaHistoryKajer", ref QuestSikaHistoryKajer.questSikaHistoryKajer);
		dataStore.SyncData<QuestMysteriousWitch>("_questMysteriousWitch", ref QuestMysteriousWitch.questMysteriousWitch);
		dataStore.SyncData<QuestElinVillage>("_questElinVillage", ref QuestElinVillage.questElinVillage);
		dataStore.SyncData<QuestBanishLand>("_questBanishLand", ref QuestBanishLand.questBanishLand);
	}

	public void FirstMissionEnd(IMission mission)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (((Mission)mission).SceneName == "sika_first_night")
		{
			isFirstMissionEnd = true;
		}
	}

	private void TickEvent(float dt)
	{
		if (isFirstMissionEnd)
		{
			isFirstMissionEnd = false;
			AddFirstQuestInquiry();
		}
	}

	public void AddFirstQuestInquiry()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		if (SikaQuestFirst.sikaQuestFirst == null && !isGameStarted)
		{
			TextObject val = new TextObject("{=strQuestMainBehaviour000}After the night attack", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strQuestMainBehaviour001}You wake up from a coma. You push away a dead body on you, and try to remember what happened last night. You were knocked down in the attack and can't remember the rest. You bandage your wound and find the caravan leader Vilken is looking for something in the destroyed camp.", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestMainBehaviour002}Get up and ask Vilken", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strQuestMainBehaviour002}Get up and ask Vilken", (Dictionary<string, object>)null);
			InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val5, true, false);
			CharacterObject val6 = CharacterObject.Find("story_caravan_master");
			Vec2 position2D = MobileParty.MainParty.Position2D;
			Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).ToList());
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "player_faction"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val7 = SikaPartyComponent.CreateSikaParty("SikaStartParty_", randomElementInefficiently);
			Vec2 position2D2 = MobileParty.MainParty.Position2D;
			val7.InitializeMobilePartyAroundPosition(defaultPartyTemplate, MobileParty.MainParty.GetPosition2D, 1f, 1f, -1);
			val7.Party.MemberRoster.Clear();
			val7.Party.AddMember(val6, 1, 0);
			val7.SetCustomName(new TextObject("{=strQuestMainBehaviour003}Caravan Leader Vilken", (Dictionary<string, object>)null));
			val7.Ai.SetDoNotMakeNewDecisions(true);
			val7.SetMoveModeHold();
			val7.SetPartyUsedByQuest(true);
			isGameStarted = true;
			playerBeginPosition = val7.Position2D;
		}
	}

	public static void ContinueGameButton()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject val = CharacterObject.Find("story_caravan_master");
		Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId == "town_EW6").ToList());
		SikaQuestFirst.sikaQuestFirst = new SikaQuestFirst("SikaSandBoxQuestFirst1", val.HeroObject, CampaignTime.YearsFromNow(100f), 2000, randomElement);
		((QuestBase)SikaQuestFirst.sikaQuestFirst).StartQuest();
		SikaQuestFirst.sikaQuestFirst.QuestState = 0;
	}

	private void AbleBanishLandEvent()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState > 2)
		{
			TextObject val = new TextObject("{=strQuestMainBehaviour004}The power of Bracelet has recovered, you can enter The state of banishment.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
			CustomGameSetting.customGameSetting.IsAbleBanishLand = true;
		}
	}
}
