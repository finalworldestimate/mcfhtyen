using System;
using System.Collections.Generic;
using System.Linq;
using BaseOverhaul.Utils;
using Helpers;
using QuestSystem.QuestManager;
using StoryCamera.DialogBox.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.Behaviour;

public class QuestUpdateBehaviour : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnPartySizeChangedEvent.AddNonSerializedListener((object)this, (Action<PartyBase>)OnPartySizeChanged);
		CampaignEvents.TickEvent.AddNonSerializedListener((object)this, (Action<float>)TickEvent);
		CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener((object)this, (Action<MobileParty, PartyBase>)OnMobilePartyDestroyed);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)Daily);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)HourlyEvent);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void HourlyEvent()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected O, but got Unknown
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected O, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected O, but got Unknown
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected O, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Expected O, but got Unknown
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Expected O, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Expected O, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected O, but got Unknown
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected O, but got Unknown
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 9)
		{
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			if (val.GetTrackDistanceToMainAgent() < 10f)
			{
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 10;
				CharacterObject val2 = CharacterObject.Find("story_village_trader");
				Vec2 position2D = MobileParty.MainParty.Position2D;
				Settlement questSettlement = QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement;
				Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "player_faction"));
				PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val3 = SikaPartyComponent.CreateSikaParty("SikaTrader_", randomElementInefficiently);
				val3.InitializeMobilePartyAroundPosition(defaultPartyTemplate, questSettlement.GatePosition, 1f, 0f, -1);
				val3.Party.MemberRoster.Clear();
				val3.Party.AddMember(val2, 1, 0);
				val3.SetCustomName(new TextObject("{=strQuestPartyName003}Grode The Adventure Merchant", (Dictionary<string, object>)null));
				val3.Ai.SetDoNotMakeNewDecisions(true);
				val3.SetMoveEngageParty(MobileParty.MainParty);
				val3.SetPartyUsedByQuest(true);
			}
		}
		if (QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 1)
		{
			Settlement val4 = Settlement.Find("elf");
			if (val4.GetTrackDistanceToMainAgent() < 10f)
			{
				QuestElinVillage.questElinVillage.QuestState = 2;
				GameMenu.ActivateGameMenu("SikaElinScoutStopEvent");
				CharacterObject announcerCharacter = CharacterObject.Find("sika_knight_derian");
				CharacterObject announcerCharacter2 = CharacterObject.Find("story_witch_apprentice");
				CharacterObject announcerCharacter3 = CharacterObject.Find("story_elin_scout");
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1101}Why should we camp here?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1102}It's not far from the forest here, and the stronghold of the Elin clan should be near here.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1103}So why don't we hurry?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1104}The settlement of the Elin clan does not welcome outsiders. If there is no correct way, we will just get lost in this forest.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1105}Didn't your teacher tell you how to find the Elin's settlement?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1106}Don't worry, since the teacher asked us to come here, she must know that we can find a way to get in.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1107}I don't know the meaning of your coming here so far. Except for Sika knight, these weak forces can't help you resist the slaver group at all.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1108}So you think I should give Lorin to you?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1109}To be honest, I don't know. Maybe your choice is right, but it is difficult to resist the slaver group by these weak forces. Besides, the ailing clan can't help you at all.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1110}Why?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1111}It is said that they declined in ancient times for some special reasons. Since then, they have been in this forest. Many people on the mainland have no idea of their existence.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1112}If so, why did your teacher let me come here?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1113}Well... I don't know, but I believe in teachers. There must be a reason why she asked you to come.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1114}... I really shouldn't come here.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1115}So why are you still here? I remember you are also one of Sika knight. If they refuse to help me, why don't you leave?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1116}Foreigner, I was indeed a member of Sika knight, but now I am not. We are wandering knights, just following the creed of Sika knights.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1117}Even so, you have no reason to continue to help me by my side.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1118}Maybe I'm just curious to see how far you can go. But don't worry, in the doctrine of Sika knight, we won't abandon our teammates. Now let's think about how to find a way to enter the Elin's Settlement.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1119}Look at that! Something is approaching.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaKnightDerian1120}(there is a horse in the distance. It seems that a man fell on the back of the horse. The horse slowly approached you. Suddenly, the man on the horse fell down. Lotas hurriedly ran to pick her up. You took her into the camp and gave her some water. She recovered some strength and said to you...)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter3, "", dialogBoxBeforeElinEnds);
			}
		}
	}

	private void Daily()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (QuestSikaLord.questSikaLord == null || QuestSikaLord.questSikaLord.QuestState != 1)
		{
			return;
		}
		Settlement questVillage = QuestSikaLord.questSikaLord.QuestVillage;
		Vec3 position = MobileParty.MainParty.GetPosition();
		float num = ((Vec3)(ref position)).Distance(questVillage.GetPosition());
		if (num < 10f)
		{
			QuestSikaLord.questSikaLord.QuestState = 2;
			TextObject val = new TextObject("{=strSikaInformationMessage044}A knight of sika come to your camp, he told you the slavers are on the way, prepare for battle!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
			CharacterObject val2 = CharacterObject.Find("story_slave_send_cap");
			CharacterObject val3 = CharacterObject.Find("story_slave_bandit_rider");
			CharacterObject val4 = CharacterObject.Find("story_slave_bandit_fighter");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val5 = SikaPartyComponent.CreateSikaParty("SikaSlaveSend001", randomElementInefficiently);
			TextObject customName = new TextObject("{=strQuestPartyName011}Slaver Escort Party", (Dictionary<string, object>)null);
			val5.InitializeMobilePartyAroundPosition(defaultPartyTemplate, QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement.GatePosition, 2f, 2f, -1);
			val5.Party.MemberRoster.Clear();
			val5.Party.AddMember(val2, 1, 0);
			val5.Party.AddMember(val3, 20, 0);
			val5.Party.AddMember(val4, 30, 0);
			val5.SetCustomName(customName);
			val5.Ai.SetDoNotMakeNewDecisions(true);
			val5.SetMoveGoToPoint(questVillage.Position2D);
			val5.SetPartyUsedByQuest(true);
		}
	}

	private void OnPartySizeChanged(PartyBase partyBase)
	{
		if (partyBase == MobileParty.MainParty.Party && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 1)
		{
			SikaQuestFirst.sikaQuestFirst.OnFirstSikaQuestUpdated();
		}
	}

	private void TickEvent(float dt)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		TextObject val = new TextObject("{=strQuestWindow001}Slave Girl", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strQuestWindow002}You clear and loot the battlefield, seems like these bandits are not normal bandits but slavers, the only thing they have is Vilken's cargo, and you free a girl from their chains.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strQuestWindow003}Ask Her Some Question", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strQuestWindow004}Monnai, the Elder of the sikans.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strQuestWindow005}Your soldiers released all the captives. All of them were in rags and their body covered with scars. Sally helped an old man to walk over. When they were about to approach you, the old man asked Sally to let go of her hand. Sally stood aside respectfully, and the old man walked torward you slowly.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strQuestWindow006}Talk With The Old Man", (Dictionary<string, object>)null);
		TextObject val7 = new TextObject("{=strQuestWindow007}Seiged By The Slavers", (Dictionary<string, object>)null);
		TextObject val8 = new TextObject("{=strQuestWindow008}Before Elder Monnai finished his words, suddenly a shower of arrows hit in the distance. The soldiers who were pacifying and treating the rescued prisoners and the rescued prisoners were attacked by the arrow rain. You also have a large number of arrows here.Elder Monnai protected you behind him and soon took an arrow in his right shoulder! You quickly lowered your body, dragged Monnai behind a rock. The Slavers completely surrounded you. A leader with full armor rode to you on a horse and asked to talk to you.", (Dictionary<string, object>)null);
		TextObject val9 = new TextObject("{=strQuestWindow009}Talk To Their Leader", (Dictionary<string, object>)null);
		TextObject val10 = new TextObject("{=strQuestWindow010}After The Battle", (Dictionary<string, object>)null);
		TextObject val11 = new TextObject("{=strQuestWindow011}The tide of battle turned for several time between two sides, you can't imagine that you are still alive. Your soldiers start to loot and clean the battlefield. The sikans are starting to patch them up. Monnai, with his wound pathced. Looking for you with Sally.", (Dictionary<string, object>)null);
		TextObject val12 = new TextObject("{=strQuestWindow012}Talk To Monnai", (Dictionary<string, object>)null);
		TextObject val13 = new TextObject("{=strQuestWindow013}New Settlement", (Dictionary<string, object>)null);
		TextObject val14 = new TextObject("{=strQuestWindow014}Monnai the Elder suggest that you should build a new settlement before discuss your future plan. Factions like Knights of Sika may offer you some help, but the powerful slavers still enshadow you, you must press ahead. (press 'H' to issue the command to build settlement).", (Dictionary<string, object>)null);
		TextObject val15 = new TextObject("{=strQuestWindow015}Leave.", (Dictionary<string, object>)null);
		if (SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 9)
		{
			MobileParty.MainParty.SetMoveModeHold();
			SikaQuestFirst.sikaQuestFirst.QuestState = 10;
			SikaQuestFirst.sikaQuestFirst.SikaCompleteQuest();
			InquiryData val16 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val3).ToString(), (Action)AskSlaveGirlButton, (Action)AskSlaveGirlButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val16, true, false);
		}
		else if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 2)
		{
			InquiryData val17 = new InquiryData(((object)val4).ToString(), ((object)val5).ToString(), true, false, ((object)val6).ToString(), ((object)val6).ToString(), (Action)AfterSaveSlavesButton, (Action)AfterSaveSlavesButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val17, true, false);
		}
		else if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 3)
		{
			InquiryData val18 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val9).ToString(), (Action)SlaveArmyAmbushButton, (Action)SlaveArmyAmbushButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val18, true, false);
		}
		else if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 7)
		{
			InquiryData val19 = new InquiryData(((object)val10).ToString(), ((object)val11).ToString(), true, false, ((object)val12).ToString(), ((object)val12).ToString(), (Action)AfterSikaKnightButton, (Action)AfterSikaKnightButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val19, true, false);
		}
		else if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 8)
		{
			InquiryData val20 = new InquiryData(((object)val13).ToString(), ((object)val14).ToString(), true, false, ((object)val15).ToString(), ((object)val15).ToString(), (Action)BuildSettlementButton, (Action)BuildSettlementButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val20, true, false);
		}
		else if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 10 && MobileParty.MainParty.CurrentSettlement == null && PlayerEncounter.Current == null)
		{
			MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("SikaTrader_")));
			if (randomElementInefficiently != null && randomElementInefficiently.GetTrackDistanceToMainAgent() < 1f)
			{
				CharacterObject characterObject = Hero.MainHero.CharacterObject;
				CharacterObject val21 = CharacterObject.Find("story_village_trader");
				ConversationCharacterData val22 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val22))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
				ConversationCharacterData val23 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val23))._002Ector(val21, (PartyBase)null, false, false, false, false, false);
				CampaignMapConversation.OpenConversation(val22, val23);
			}
		}
	}

	private void AskSlaveGirlButton()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("slave_sally");
		EquipmentElement val2 = default(EquipmentElement);
		((EquipmentElement)(ref val2))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("burlap_sack_dress"), (ItemModifier)null, (ItemObject)null, false);
		((BasicCharacterObject)val).Equipment.AddEquipmentToSlotWithoutAgent((EquipmentIndex)6, val2);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val4 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val4))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val3, val4);
	}

	private void AfterSaveSlavesButton()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
		CharacterObject val2 = CharacterObject.Find("story_slave_leader");
		CharacterObject val3 = CharacterObject.Find("story_slave_bandit_rider");
		Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
		PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
		MobileParty val4 = SikaPartyComponent.CreateSikaParty("story_SlaveLeader_", randomElementInefficiently);
		val4.InitializeMobilePartyAroundPosition(defaultPartyTemplate, MobileParty.MainParty.Position2D, 0f, 0f, -1);
		val4.Party.MemberRoster.Clear();
		val4.Party.AddMember(val2, 1, 0);
		val4.Party.AddMember(val3, 500, 0);
		val4.SetCustomName(new TextObject("{=strQuestPartyName004}Slaver Warriors", (Dictionary<string, object>)null));
		val4.Ai.SetDoNotMakeNewDecisions(true);
		val4.SetMoveEngageParty(MobileParty.MainParty);
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val5 = CharacterObject.Find("story_sika_leader");
		ConversationCharacterData val6 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val6))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val7 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val7))._002Ector(val5, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val6, val7);
	}

	private void SlaveArmyAmbushButton()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_slave_leader");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}

	private void AfterSikaKnightButton()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_sika_leader");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}

	private void BuildSettlementButton()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 9;
		SikaQuestSaveSlaves.sikaQuestSaveSlaves.SikaCompleteQuest();
		CharacterObject val = CharacterObject.Find("story_sika_leader");
		Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId == "town_EW6").ToList());
		SikaQuestPlayerSettlement.sikaQuestPlayerSettlement = new SikaQuestPlayerSettlement("SikaQuestPlayerSettlement1", val.HeroObject, CampaignTime.YearsFromNow(100f), 2000, randomElement);
		((QuestBase)SikaQuestPlayerSettlement.sikaQuestPlayerSettlement).StartQuest();
		SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 0;
	}

	private void dialogBoxBeforeElinEnds(bool IsComplete)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		QuestBanditXiang.questBanditXiang.QuestState = 4;
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_elin_scout");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}

	private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Expected O, but got Unknown
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Expected O, but got Unknown
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Expected O, but got Unknown
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Expected O, but got Unknown
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Expected O, but got Unknown
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Expected O, but got Unknown
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Expected O, but got Unknown
		if (SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 0 && ((MBObjectBase)mobileParty).StringId.Contains("SikaStartParty_"))
		{
			CharacterObject val = CharacterObject.Find("story_caravan_master");
			Vec2 position2D = MobileParty.MainParty.Position2D;
			Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).ToList());
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "player_faction"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val2 = SikaPartyComponent.CreateSikaParty("SikaStartParty_", randomElementInefficiently);
			Vec2 position2D2 = MobileParty.MainParty.Position2D;
			val2.InitializeMobilePartyAroundPosition(defaultPartyTemplate, MobileParty.MainParty.GetPosition2D, 1f, 1f, -1);
			val2.Party.MemberRoster.Clear();
			val2.Party.AddMember(val, 1, 0);
			val2.SetCustomName(new TextObject("{=strQuestMainBehaviour003}Caravan Leader Vilken", (Dictionary<string, object>)null));
			val2.Ai.SetDoNotMakeNewDecisions(true);
			val2.SetMoveModeHold();
		}
		if (SikaQuestFirst.sikaQuestFirst != null && (SikaQuestFirst.sikaQuestFirst.QuestState == 4 || SikaQuestFirst.sikaQuestFirst.QuestState == 5) && ((MBObjectBase)mobileParty).StringId.Contains("SikaBanditParty"))
		{
			if (destroyerParty.MobileParty == MobileParty.MainParty)
			{
				SikaQuestFirst.sikaQuestFirst.QuestState = 5;
				SikaQuestFirst.sikaQuestFirst.OnFirstSikaQuestUpdated();
			}
			else
			{
				Settlement val3 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
				CharacterObject val4 = CharacterObject.Find("story_looter");
				Clan randomElementInefficiently2 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate2 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val5 = SikaPartyComponent.CreateSikaParty("SikaBanditParty_", randomElementInefficiently2);
				val5.InitializeMobilePartyAroundPosition(defaultPartyTemplate2, val3.GetPosition2D, 5f, 5f, -1);
				val5.Party.MemberRoster.Clear();
				val5.Party.AddMember(val4, 5, 0);
				val5.SetCustomName(new TextObject("{=strQuestPartyName005}Slaver Looters", (Dictionary<string, object>)null));
				val5.Ai.SetDoNotMakeNewDecisions(true);
				val5.SetMoveModeHold();
			}
		}
		if (SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 6 && ((MBObjectBase)mobileParty).StringId.Contains("SikaBanditLeaderParty"))
		{
			if (destroyerParty.MobileParty == MobileParty.MainParty)
			{
				SikaQuestFirst.sikaQuestFirst.QuestState = 7;
				SikaQuestFirst.sikaQuestFirst.OnFirstSikaQuestUpdated();
			}
			else
			{
				Settlement val6 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
				CharacterObject val7 = CharacterObject.Find("story_desert_bandits_bandit");
				Clan randomElementInefficiently3 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate3 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val8 = SikaPartyComponent.CreateSikaParty("SikaBanditLeaderParty_", randomElementInefficiently3);
				val8.InitializeMobilePartyAroundPosition(defaultPartyTemplate3, val6.GetPosition2D, 2f, 2f, -1);
				val8.Party.MemberRoster.Clear();
				val8.Party.AddMember(val7, 5, 0);
				val8.SetCustomName(new TextObject("{=strQuestPartyName006}Slaver Raiders", (Dictionary<string, object>)null));
				val8.Ai.SetDoNotMakeNewDecisions(true);
				val8.SetMoveModeHold();
			}
		}
		if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 0 && ((MBObjectBase)mobileParty).StringId.Contains("story_slave_bandit_fighter"))
		{
			if (destroyerParty.MobileParty == MobileParty.MainParty)
			{
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 1;
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.OnSaveSlavesQuestUpdated();
			}
			else
			{
				Settlement val9 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
				CharacterObject val10 = CharacterObject.Find("story_slave_bandit_fighter");
				Clan randomElementInefficiently4 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate4 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val11 = SikaPartyComponent.CreateSikaParty("story_slave_bandit_fighter_", randomElementInefficiently4);
				val11.InitializeMobilePartyAroundPosition(defaultPartyTemplate4, val9.GatePosition, 8f, 8f, -1);
				val11.Party.MemberRoster.Clear();
				val11.Party.AddMember(val10, 30, 0);
				val11.SetCustomName(new TextObject("{=strQuestPartyName007}Slaver Warriors", (Dictionary<string, object>)null));
				val11.Ai.SetDoNotMakeNewDecisions(true);
				val11.SetMoveModeHold();
			}
		}
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && ((MBObjectBase)mobileParty).StringId.Contains("story_villager_trader_chaser"))
		{
			if (destroyerParty.MobileParty == MobileParty.MainParty)
			{
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 12;
				CharacterObject characterObject = Hero.MainHero.CharacterObject;
				CharacterObject val12 = CharacterObject.Find("story_village_trader");
				ConversationCharacterData val13 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val13))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
				ConversationCharacterData val14 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val14))._002Ector(val12, (PartyBase)null, false, false, false, false, false);
				CampaignMapConversation.OpenConversation(val13, val14);
			}
			else
			{
				Settlement playerSettlment = SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment;
				CharacterObject val15 = CharacterObject.Find("story_slave_bandit_fighter");
				Clan randomElementInefficiently5 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate5 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val16 = SikaPartyComponent.CreateSikaParty("story_villager_trader_chaser", randomElementInefficiently5);
				val16.InitializeMobilePartyAroundPosition(defaultPartyTemplate5, playerSettlment.GatePosition, 1f, 1f, -1);
				val16.Party.MemberRoster.Clear();
				val16.Party.AddMember(val15, 20, 0);
				val16.SetCustomName(new TextObject("{=strQuestPartyName008}Slaver Scouts", (Dictionary<string, object>)null));
				val16.Ai.SetDoNotMakeNewDecisions(true);
				val16.SetMoveEngageParty(MobileParty.MainParty);
			}
		}
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 10 && ((MBObjectBase)mobileParty).StringId.Contains("SikaTrader_"))
		{
			CharacterObject val17 = CharacterObject.Find("story_village_trader");
			Vec2 position2D3 = MobileParty.MainParty.Position2D;
			Settlement questSettlement = QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement;
			Clan randomElementInefficiently6 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "player_faction"));
			PartyTemplateObject defaultPartyTemplate6 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val18 = SikaPartyComponent.CreateSikaParty("SikaTrader_", randomElementInefficiently6);
			val18.InitializeMobilePartyAroundPosition(defaultPartyTemplate6, questSettlement.GatePosition, 1f, 1f, -1);
			val18.Party.MemberRoster.Clear();
			val18.Party.AddMember(val17, 1, 0);
			val18.SetCustomName(new TextObject("{=strQuestPartyName009}Grode The Adventure Merchant", (Dictionary<string, object>)null));
			val18.Ai.SetDoNotMakeNewDecisions(true);
			val18.SetMoveEngageParty(MobileParty.MainParty);
		}
		if (QuestSikaLord.questSikaLord != null && QuestSikaLord.questSikaLord.QuestState == 2 && ((MBObjectBase)mobileParty).StringId.Contains("SikaSlaveSend001"))
		{
			if (destroyerParty.MobileParty == MobileParty.MainParty)
			{
				CharacterObject characterObject2 = Hero.MainHero.CharacterObject;
				CharacterObject val19 = CharacterObject.Find("story_army_adviser_prisoner");
				ConversationCharacterData val20 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val20))._002Ector(characterObject2, (PartyBase)null, false, false, false, false, false);
				ConversationCharacterData val21 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val21))._002Ector(val19, (PartyBase)null, false, false, false, false, false);
				CampaignMapConversation.OpenConversation(val20, val21);
			}
			else
			{
				CharacterObject val22 = CharacterObject.Find("story_slave_send_cap");
				CharacterObject val23 = CharacterObject.Find("story_slave_bandit_rider");
				CharacterObject val24 = CharacterObject.Find("story_slave_bandit_fighter");
				Settlement questVillage = QuestSikaLord.questSikaLord.QuestVillage;
				Clan randomElementInefficiently7 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate7 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val25 = SikaPartyComponent.CreateSikaParty("SikaSlaveSend001", randomElementInefficiently7);
				TextObject customName = new TextObject("{=strQuestPartyName011}Slaver Escort Party", (Dictionary<string, object>)null);
				val25.InitializeMobilePartyAroundPosition(defaultPartyTemplate7, QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement.GatePosition, 2f, 2f, -1);
				val25.Party.MemberRoster.Clear();
				val25.Party.AddMember(val22, 1, 0);
				val25.Party.AddMember(val23, 20, 0);
				val25.Party.AddMember(val24, 30, 0);
				val25.SetCustomName(customName);
				val25.Ai.SetDoNotMakeNewDecisions(true);
				val25.SetMoveGoToPoint(questVillage.Position2D);
				val25.SetPartyUsedByQuest(true);
			}
		}
		if (QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 0 && ((MBObjectBase)mobileParty).StringId.Contains("SikaVillageProtecterFirst"))
		{
			if (destroyerParty.MobileParty == MobileParty.MainParty)
			{
				QuestBanditXiang.questBanditXiang.QuestState = 1;
				CharacterObject characterObject3 = Hero.MainHero.CharacterObject;
				CharacterObject val26 = CharacterObject.Find("story_village_protecter");
				ConversationCharacterData val27 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val27))._002Ector(characterObject3, (PartyBase)null, false, false, false, false, false);
				ConversationCharacterData val28 = default(ConversationCharacterData);
				((ConversationCharacterData)(ref val28))._002Ector(val26, (PartyBase)null, false, false, false, false, false);
				CampaignMapConversation.OpenConversation(val27, val28);
			}
			else
			{
				CharacterObject val29 = CharacterObject.Find("story_village_protecter");
				CharacterObject val30 = CharacterObject.Find("jdy_bdt_04");
				CharacterObject val31 = CharacterObject.Find("pru_bdt_07");
				Clan randomElementInefficiently8 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "neutral"));
				PartyTemplateObject defaultPartyTemplate8 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val32 = SikaPartyComponent.CreateSikaParty("SikaVillageProtecterFirst", randomElementInefficiently8);
				TextObject customName2 = new TextObject("{=strQuestPartyName012}Xiang the Bandit", (Dictionary<string, object>)null);
				val32.InitializeMobilePartyAroundPosition(defaultPartyTemplate8, SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, 20f, 30f, -1);
				val32.Party.MemberRoster.Clear();
				val32.Party.AddMember(val29, 1, 0);
				val32.Party.AddMember(val30, 10, 0);
				val32.Party.AddMember(val31, 20, 0);
				val32.SetCustomName(customName2);
				val32.Ai.SetDoNotMakeNewDecisions(true);
				val32.SetMoveModeHold();
				val32.SetPartyUsedByQuest(true);
			}
		}
		if (QuestElinVillage.questElinVillage == null || QuestElinVillage.questElinVillage.QuestState != 3 || !((MBObjectBase)mobileParty).StringId.Contains("mobileparty_save_elin"))
		{
			return;
		}
		if (destroyerParty.MobileParty == MobileParty.MainParty)
		{
			QuestElinVillage.questElinVillage.QuestState = 4;
			CharacterObject characterObject4 = Hero.MainHero.CharacterObject;
			CharacterObject val33 = CharacterObject.Find("story_elin_leader_daughter");
			ConversationCharacterData val34 = default(ConversationCharacterData);
			((ConversationCharacterData)(ref val34))._002Ector(characterObject4, (PartyBase)null, false, false, false, false, false);
			ConversationCharacterData val35 = default(ConversationCharacterData);
			((ConversationCharacterData)(ref val35))._002Ector(val33, (PartyBase)null, false, false, false, false, false);
			CampaignMapConversation.OpenConversation(val34, val35);
			return;
		}
		CharacterObject val36 = CharacterObject.Find("story_slave_bandit_fighter");
		CharacterObject val37 = CharacterObject.Find("story_slave_bandit_rider");
		Clan randomElementInefficiently9 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
		PartyTemplateObject defaultPartyTemplate9 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
		MobileParty val38 = SikaPartyComponent.CreateSikaParty("mobileparty_save_elin", randomElementInefficiently9);
		val38.InitializeMobilePartyAtPosition(defaultPartyTemplate9, new Vec2(212f, 747f), -1);
		val38.Party.MemberRoster.Clear();
		val38.Party.AddMember(val36, 20, 0);
		val38.Party.AddMember(val37, 20, 0);
		val38.SetCustomName(new TextObject("{=strQuestPartyName014}Slaver Invaders", (Dictionary<string, object>)null));
		val38.Ai.SetDoNotMakeNewDecisions(true);
		val38.SetMoveModeHold();
	}
}
