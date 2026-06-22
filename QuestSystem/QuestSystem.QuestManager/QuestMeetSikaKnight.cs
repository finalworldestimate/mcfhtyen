using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestMeetSikaKnight : QuestBase
{
	public static QuestMeetSikaKnight questMeetSikaKnight;

	public override TextObject Title => new TextObject("{=strQuestName004}The Envoy of the Sika Knights", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	[SaveableProperty(2)]
	public Settlement QuestSettlement { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject MeetSikaKnightText1
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val2 = new TextObject("{=strQuestDescription035}Monnai of the sikan told you how to deal with the slavers. You must first go to ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription036}'s tavern and find the messenger from the knights of sika for help.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject MeetSikaKnightText2
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val2 = new TextObject("{=strQuestDescription037}You find the messenger from the Knights of sika in the tavern of ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription038}. But some henchmen of the slavers followed you here. Get rid of them!", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject MeetSikaKnightText3 => new TextObject("{=strQuestDescription039}After you defeat the henchmen of the slavers, you explain your intentions to Derian. After explaining the difference between Knights of sika and the sikans themselves, he said that he needed to take you to another messenger.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText4 => new TextObject("{=strQuestDescription040}You and Derian come to another messenger's house, but it seems that someone has already been here. You should look for clues in the house, you may find something.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText5 => new TextObject("{=strQuestDescription041}You have collected all the clues in the home of the messenger. Go see if Derian has made any progress.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText6 => new TextObject("{=strQuestDescription042}Mission complete! Derian led you to the home of a sika knight, but this Knight has left his home for some reason. Derian has got the way to contact the rest of the Knights of Sika. It's time to leave.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestMeetSikaKnight(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(MeetSikaKnightText1, false);
	}

	public void OnMeetSikaKnightQuestUpdated()
	{
		if (questMeetSikaKnight.QuestState == 1)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText2, false);
		}
		if (questMeetSikaKnight.QuestState == 3)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText3, false);
		}
		if (questMeetSikaKnight.QuestState == 4)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText4, false);
		}
		if (questMeetSikaKnight.QuestState == 5)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText5, false);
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
		((QuestBase)this).AddLog(MeetSikaKnightText6, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
