using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestSikaHistoryKajer : QuestBase
{
	public static QuestSikaHistoryKajer questSikaHistoryKajer;

	public override TextObject Title => new TextObject("{=strQuestName010}History of Sika - The Story of Cagie", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject FirstTaskText1 => new TextObject("{=strQuestDescription1101}This quest is a historical record of Sika. This quest will document the history of Cagie in the land of Sika.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText2 => new TextObject("{=strQuestDescription1102}The History of Cagie one: Lorin tells you that Xiang Chuba is also a member of the Cagie nationality, which has endless gratitude and resentment with the slaver group.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText3 => new TextObject("{=strQuestDescription1103}The History of Cagie two: Derian explains to you that the Sika Knight church has a bad relationship with the Cagie people, and Sikans seem to have a very long relationship with the Cagie people.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText4 => new TextObject("{=strQuestDescription1104}The History of Cagie three: Monnai said that according to the historical records of Sika, the Cagies and Sikans had a good relationship a long time ago because the leaders of both sides became friends. There were also a few forces on the mainland that maintained friendship with Sikans.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText5 => new TextObject("{=strQuestDescription1105}The History of Cagie four: Monnai told you that according to information circulating on the mainland more than 100 years ago, the king of the Cagie nationality married a slave woman, which caused the invasion of the slaver group and eventually destroyed the kingdom. The current Cagie nationality should have escaped and survived in those years.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText6 => new TextObject("{=strQuestDescription1106}The History of Cagie five: Monnai told you that it is said that a few years ago, the remaining stronghold of the Cagie people was attacked by the slaver group again. If it weren't for your help, the Cagie clan would no longer exist.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText7 => new TextObject("{=strQuestDescription1107}The History of Cagie six: Lorin tells you about the history of the Cagie nationality. 126 years ago, that is, the 1177 calendar of Sika, the slave group invaded the kingdom of the Cagie nationality and the current Cagie nationality is the only surviving offspring of that year.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText8 => new TextObject("{=strQuestDescription1108}The History of Cagie seven: Lorin said that 126 years ago, the queen of the Cagie nationality was not a slave, but an outstanding queen who led the Cagie nationality to prosperity. This was just an excuse for the slaver group to plunder them.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText9 => new TextObject("{=strQuestDescription1109}The History of Cagie eight: Lorin tells you that a few years ago, the slaver group attacked their stronghold again, and he is the current leader of the Cagie clan: Cagie Holland Isabel Lorin.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestSikaHistoryKajer(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(FirstTaskText1, false);
	}

	public void OnSikaQuestUpdated()
	{
		if (questSikaHistoryKajer.QuestState == 1)
		{
			((QuestBase)this).AddLog(FirstTaskText2, false);
		}
		if (questSikaHistoryKajer.QuestState == 2)
		{
			((QuestBase)this).AddLog(FirstTaskText3, false);
		}
		if (questSikaHistoryKajer.QuestState == 3)
		{
			((QuestBase)this).AddLog(FirstTaskText4, false);
			((QuestBase)this).AddLog(FirstTaskText5, false);
			((QuestBase)this).AddLog(FirstTaskText6, false);
		}
		if (questSikaHistoryKajer.QuestState == 4)
		{
			((QuestBase)this).AddLog(FirstTaskText7, false);
			((QuestBase)this).AddLog(FirstTaskText8, false);
			((QuestBase)this).AddLog(FirstTaskText9, false);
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
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
