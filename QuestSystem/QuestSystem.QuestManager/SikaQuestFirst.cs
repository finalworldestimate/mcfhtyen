using System;
using System.Collections.Generic;
using System.Linq;
using BaseOverhaul.Utils;
using Helpers;
using QuestSystem.Behaviour;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class SikaQuestFirst : QuestBase
{
	public static SikaQuestFirst sikaQuestFirst;

	[SaveableField(531)]
	public static JournalLog SikaStoryBeginLog;

	[SaveableField(532)]
	public static JournalLog SikaStoryBanditLog;

	public override TextObject Title => new TextObject("{=strQuestName000}The Beginning of The Chaos", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject FirstTaskText1
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId == "town_EW6").ToList());
			return new TextObject("{=strQuestFirst000}You survived from the attack at last night, the whole camp burned down and you can only see the caravan master Vilken is looking for something there. Talk to him to find out what happened.", (Dictionary<string, object>)null);
		}
	}

	private TextObject FirstTaskText2 => new TextObject("{=strQuestFirst005}Caravan master Vilken wants you to attack the bandit party from last night and get back all his goods including an important letter. You should gather 10 troops first.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText3
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
			TextObject val2 = new TextObject("{=strQuestFirst006}Vilken find out the bandit party from the night is hidding around {SETTLEMENT}, you should go there carefully and ambush them one by one.", (Dictionary<string, object>)null);
			val2.SetTextVariable("SETTLEMENT", val.EncyclopediaLinkWithName);
			return val2;
		}
	}

	private TextObject FirstTaskText4
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
			return new TextObject("{=strQuestFirst007}You defeat all the surrounding bandits, it is time to attack their leader and get back Vilken's goods and letter.", (Dictionary<string, object>)null);
		}
	}

	private TextObject FirstTaskText5
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
			TextObject val2 = new TextObject("{=strQuestFirst008}Quest Completed! You have successfully defeat all the bandits around {SETTLEMENT}, you helped Vilken to get back his goods and the letter.", (Dictionary<string, object>)null);
			val2.SetTextVariable("SETTLEMENT", val.EncyclopediaLinkWithName);
			return val2;
		}
	}

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public SikaQuestFirst(string questId, Hero questGiver, CampaignTime duration, int rewardGold, Settlement targetSettlement)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(FirstTaskText1, false);
	}

	public void OnFirstSikaQuestUpdated()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Expected O, but got Unknown
		if (sikaQuestFirst.QuestState == 0)
		{
			sikaQuestFirst.QuestState = 1;
			SikaStoryBeginLog = ((QuestBase)this).AddDiscreteLog(FirstTaskText2, new TextObject("{=strQuestFirst001}Gather your soldiers", (Dictionary<string, object>)null), MobileParty.MainParty.MemberRoster.TotalManCount, 10, (TextObject)null, false);
		}
		if (sikaQuestFirst.QuestState == 1)
		{
			SikaStoryBeginLog.UpdateCurrentProgress(MobileParty.MainParty.MemberRoster.TotalManCount);
			if (MobileParty.MainParty.MemberRoster.TotalManCount > 9)
			{
				GameStateManager current = GameStateManager.Current;
				GameState obj = ((current != null) ? current.ActiveState : null);
				MapState val;
				if ((val = (MapState)(object)((obj is MapState) ? obj : null)) != null)
				{
					SikaStoryBeginLog.HasBeenCompleted();
					sikaQuestFirst.QuestState = 2;
					CharacterObject characterObject = Hero.MainHero.CharacterObject;
					CharacterObject val2 = CharacterObject.Find("story_caravan_master");
					ConversationCharacterData val3 = default(ConversationCharacterData);
					((ConversationCharacterData)(ref val3))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
					ConversationCharacterData val4 = default(ConversationCharacterData);
					((ConversationCharacterData)(ref val4))._002Ector(val2, (PartyBase)null, false, false, false, false, false);
					CampaignMapConversation.OpenConversation(val3, val4);
				}
			}
		}
		if (sikaQuestFirst.QuestState == 3)
		{
			sikaQuestFirst.QuestState = 4;
			SikaStoryBanditLog = ((QuestBase)this).AddDiscreteLog(FirstTaskText3, new TextObject("{=strQuestFirst002}Attack the bandits", (Dictionary<string, object>)null), 0, 3, (TextObject)null, false);
			Settlement val5 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
			CharacterObject val6 = CharacterObject.Find("story_looter");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val7 = SikaPartyComponent.CreateSikaParty("SikaBanditParty_", randomElementInefficiently);
			MobileParty val8 = SikaPartyComponent.CreateSikaParty("SikaBanditParty_", randomElementInefficiently);
			MobileParty val9 = SikaPartyComponent.CreateSikaParty("SikaBanditParty_", randomElementInefficiently);
			TextObject customName = new TextObject("{=strQuestFirst003}Slavers Bandit", (Dictionary<string, object>)null);
			val7.InitializeMobilePartyAroundPosition(defaultPartyTemplate, val5.GetPosition2D, 5f, 5f, -1);
			val7.Party.MemberRoster.Clear();
			val7.Party.AddMember(val6, 5, 0);
			val7.SetCustomName(customName);
			val7.Ai.SetDoNotMakeNewDecisions(true);
			val7.SetMoveModeHold();
			val7.SetPartyUsedByQuest(true);
			val8.InitializeMobilePartyAroundPosition(defaultPartyTemplate, val5.GetPosition2D, 5f, 5f, -1);
			val8.Party.MemberRoster.Clear();
			val8.Party.AddMember(val6, 5, 0);
			val8.SetCustomName(customName);
			val8.Ai.SetDoNotMakeNewDecisions(true);
			val8.SetMoveModeHold();
			val8.SetPartyUsedByQuest(true);
			val9.InitializeMobilePartyAroundPosition(defaultPartyTemplate, val5.GetPosition2D, 5f, 5f, -1);
			val9.Party.MemberRoster.Clear();
			val9.Party.AddMember(val6, 5, 0);
			val9.SetCustomName(customName);
			val9.Ai.SetDoNotMakeNewDecisions(true);
			val9.SetMoveModeHold();
			val9.SetPartyUsedByQuest(true);
		}
		if (sikaQuestFirst.QuestState == 5)
		{
			SikaStoryBanditLog.UpdateCurrentProgress(SikaStoryBanditLog.CurrentProgress + 1);
			if (SikaStoryBanditLog.CurrentProgress == 3)
			{
				SikaStoryBanditLog.HasBeenCompleted();
				sikaQuestFirst.QuestState = 6;
				((QuestBase)this).AddLog(FirstTaskText4, false);
				Settlement val10 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsVillage));
				CharacterObject val11 = CharacterObject.Find("story_desert_bandits_bandit");
				Clan randomElementInefficiently2 = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate2 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val12 = SikaPartyComponent.CreateSikaParty("SikaBanditLeaderParty_", randomElementInefficiently2);
				val12.InitializeMobilePartyAtPosition(defaultPartyTemplate2, val10.GetPosition2D, -1);
				val12.Party.MemberRoster.Clear();
				val12.Party.AddMember(val11, 5, 0);
				val12.SetCustomName(new TextObject("{=strQuestFirst004}Slavers Bandit Leader", (Dictionary<string, object>)null));
				val12.Ai.SetDoNotMakeNewDecisions(true);
				val12.SetMoveModeHold();
			}
		}
		if (sikaQuestFirst.QuestState == 7)
		{
			sikaQuestFirst.QuestState = 8;
			CharacterObject characterObject2 = Hero.MainHero.CharacterObject;
			CharacterObject val13 = CharacterObject.Find("story_caravan_master");
			ConversationCharacterData val14 = default(ConversationCharacterData);
			((ConversationCharacterData)(ref val14))._002Ector(characterObject2, (PartyBase)null, false, false, false, false, false);
			ConversationCharacterData val15 = default(ConversationCharacterData);
			((ConversationCharacterData)(ref val15))._002Ector(val13, (PartyBase)null, false, false, false, false, false);
			CampaignMapConversation.OpenConversation(val14, val15);
		}
	}

	public void SikaCancelQuest()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strCancelQuestCommon}You cancelled the Quest", (Dictionary<string, object>)null);
		((QuestBase)this).CompleteQuestWithCancel(val);
	}

	public void SikaCompleteQuest()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strCompleteQuestCommon}You Completed the Quest", (Dictionary<string, object>)null);
		((QuestBase)this).AddLog(FirstTaskText5, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
