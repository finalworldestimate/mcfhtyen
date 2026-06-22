using System;
using System.Collections.Generic;
using Helpers;
using QuestSystem.Behaviour;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class SikaQuestSecretLetter : QuestBase
{
	public static SikaQuestSecretLetter sikaQuestSecretLetter;

	public override TextObject Title => new TextObject("{=strQuestName003}Vilken's Letter", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	[SaveableProperty(2)]
	public Settlement QuestSettlement { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject SaveSlavesSecretLetter1
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val2 = new TextObject("{=strQuestDescription059}You recovered Vilken's cargo! He sells them in {SETTLEMENT}. He told you he will stay a while in the tavern. Perhaps you should go there.", (Dictionary<string, object>)null);
			val2.SetTextVariable("SETTLEMENT", val.EncyclopediaLinkWithName);
			return val2;
		}
	}

	private TextObject SaveSlavesSecretLetter2
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			return new TextObject("{=strQuestDescription006}You accidently strike a warband belonging to a powerful faction called 'The Slavers', who will hunt down anyone who dares to fight them. Vilken, the Merchant Master give you a letter with the writing, 'Knights of Sika' before leave. In the letter, the Knights of Sika say they want to contact whomever recieves this letter. But you don't know where and how to find these 'Knights of Sika'. Continue your journey and you may find a lead.", (Dictionary<string, object>)null);
		}
	}

	private TextObject SaveSlavesSecretLetter3 => new TextObject("{=strQuestDescription049}You find the messenger of the Knights of Sika. He says that the person who has the letter will be treated as a friend of Sika Knights. He will help you resist the slavers. He advises you to take good care of the letter as it allows you to receive assistance anywhere on the continent from the Knights of Sika.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public SikaQuestSecretLetter(string questId, Hero questGiver, CampaignTime duration, int rewardGold, Settlement targetSettlement)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(SaveSlavesSecretLetter1, false);
	}

	public void OnQuestSecretLetterUpdated()
	{
		if (sikaQuestSecretLetter.QuestState == 1)
		{
			((QuestBase)this).AddLog(SaveSlavesSecretLetter2, false);
		}
		if (sikaQuestSecretLetter.QuestState == 2)
		{
			((QuestBase)this).AddLog(SaveSlavesSecretLetter3, false);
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
		((QuestBase)this).AddLog(SaveSlavesSecretLetter2, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
