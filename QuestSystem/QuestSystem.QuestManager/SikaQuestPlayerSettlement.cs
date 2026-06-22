using System;
using System.Collections.Generic;
using Helpers;
using QuestSystem.Behaviour;
using QuestSystem.QuestMissionLogic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class SikaQuestPlayerSettlement : QuestBase
{
	public static SikaQuestPlayerSettlement sikaQuestPlayerSettlement;

	public override TextObject Title => new TextObject("{=strQuestName001}The Dawn of a Settlement", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	[SaveableProperty(2)]
	public Settlement PlayerSettlment { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject PlayerSettlementQuestText1
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
			return new TextObject("{=strQuestDescription007}Despite the battle being very dangerous, you still saved the Sikans from the slavers. The elder, Monnai, told you that if you want to resist the slavers, you must find a suitable place to establish your own settlement as soon as possible, or you won't even have a chance against them. (Press 'H' to issue the command to build your own settlement.)", (Dictionary<string, object>)null);
		}
	}

	private TextObject PrePlayerSettlementQuestText => new TextObject("{=strQuestDescription008}The Sikans have started the construction of the settlement. It may take some time to finish the work. Sally said her people are collecting resources in the wilds near the village, and that you could help them.", (Dictionary<string, object>)null);

	private TextObject PlayerSettlementQuestText2 => new TextObject("{=strQuestDescription009}You have successfully established your own settlement. Elder Monnai is waiting for you in your village. Pay him a visit and discuss your plan against the slavers.", (Dictionary<string, object>)null);

	private TextObject PlayerSettlementQuestText3 => new TextObject("{=strQuestDescription010}You have established your own settlement. You shall fortify and make it a stronghold against the slavers. Ask Sally about what you should do.", (Dictionary<string, object>)null);

	private TextObject PlayerSettlementQuestText4 => new TextObject("{=strQuestDescription011}Sally said that her people prepared some grain in front of the grain pile between her and elder. Take this grain to aid in the construction of the settlement.", (Dictionary<string, object>)null);

	private TextObject PlayerSettlementQuestText5 => new TextObject("{=strQuestDescription012}You have collected all of the grain given to you by the Sikans. You must acquire 10 hardwood for Sally to help with building the settlement.", (Dictionary<string, object>)null);

	private TextObject PlayerSettlementQuestText6
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val2 = new TextObject("{=strQuestDescription013}You gave Sally 10 hardwood. You were informed that a home was built for you in the village. You can go have a look when you have time. Sally wants you to go to the market of ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription014} to buy some supplies they need.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject PlayerSettlementQuestText7
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val2 = new TextObject("{=strQuestDescription015}Sally wants you to go to the market of ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription016} to buy some materials they need. You encountered a merchant hunted by the slavers on the road, he tells you that he will solve your supply problem if you help him get rid of the slavers that are chasing him.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject PlayerSettlementQuestText8
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val2 = new TextObject("{=strQuestDescription017}You saved a merchant who was chased by the slavers nearby ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription018}. He decides to join your settlement and trade within it. Go back to the settlement to see his progress.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject PlayerSettlementQuestText9 => new TextObject("{=strQuestDescription019}Mission complete! With the help of the Sikans, you have built your own settlement and owned your own home. Your settlement is now able to trade and be self-sufficient. Keep up the good work to fortify your settement. You will need to if you want to survive an attack from the slavers.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public SikaQuestPlayerSettlement(string questId, Hero questGiver, CampaignTime duration, int rewardGold, Settlement targetSettlement)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(PlayerSettlementQuestText1, false);
	}

	public void OnPlayerSettlementQuestUpdated()
	{
		if (sikaQuestPlayerSettlement.QuestState == 0)
		{
			((QuestBase)this).AddLog(PrePlayerSettlementQuestText, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 1)
		{
			((QuestBase)this).AddLog(PlayerSettlementQuestText2, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 2)
		{
			((QuestBase)this).AddLog(PlayerSettlementQuestText3, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 3)
		{
			SelfSettlementMission.AddSpawnItem1();
			((QuestBase)this).AddLog(PlayerSettlementQuestText4, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 8)
		{
			((QuestBase)this).AddLog(PlayerSettlementQuestText5, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 9)
		{
			((QuestBase)this).AddLog(PlayerSettlementQuestText6, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 11)
		{
			((QuestBase)this).AddLog(PlayerSettlementQuestText7, false);
		}
		if (sikaQuestPlayerSettlement.QuestState == 13)
		{
			((QuestBase)this).AddLog(PlayerSettlementQuestText8, false);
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
		((QuestBase)this).AddLog(PlayerSettlementQuestText9, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
