using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestSikaLord : QuestBase
{
	public static QuestSikaLord questSikaLord;

	public override TextObject Title => new TextObject("{=strQuestName007}Mysterious Envoy", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	[SaveableProperty(2)]
	public Settlement QuestVillage { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject QuestSikaLordText1
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestVillage((Func<Settlement, bool>)null, (IMapPoint)null);
			TextObject val2 = new TextObject("{=strQuestDescription043}Derian the wander joined your team, and Derian said he could go ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription044} to ask the knights of sika for help! Derian said there should be a messenger in the village.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject QuestSikaLordText2
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Expected O, but got Unknown
			TextObject val = new TextObject("{=strQuestDescription045}Derian leads you to Walter, the messenger of knights of sika, who tells you that you need ", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strQuestDescription046} set an ambush nearby and attack the slavers to rescue their captives.", (Dictionary<string, object>)null);
			return new TextObject(((object)val).ToString() + ((object)questSikaLord.QuestVillage.EncyclopediaLinkWithName)?.ToString() + ((object)val2).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject QuestSikaLordText3 => new TextObject("{=strQuestDescription047}You helped the Knights of sika and saved Lorin of the Cagie from the slavers. But he refuses to accept the protection of the knights. Instead, He hopes you can take him and his people to your settlement.", (Dictionary<string, object>)null);

	private TextObject QuestSikaLordText4 => new TextObject("{=strQuestDescription048}Mission complete! You rescued Lorin of the Cagie from the slavers. He refused the protection of Sika knights. He decided to lead his people to your settlement.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestSikaLord(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(QuestSikaLordText1, false);
	}

	public void OnQuestSikaLordUpdated()
	{
		if (questSikaLord.QuestState == 1)
		{
			((QuestBase)this).AddLog(QuestSikaLordText2, false);
		}
		else if (questSikaLord.QuestState == 3)
		{
			((QuestBase)this).AddLog(QuestSikaLordText3, false);
			SikaCompleteQuest();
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
		((QuestBase)this).AddLog(QuestSikaLordText4, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
