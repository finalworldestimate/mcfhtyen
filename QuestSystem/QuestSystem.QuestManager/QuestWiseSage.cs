using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestWiseSage : QuestBase
{
	public static QuestWiseSage questWiseSage;

	public override TextObject Title => new TextObject("{=strQuestName008}Lorin of the Cagie", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject FirstTaskText1 => new TextObject("{=strQuestDescription050}You saved Lorin and his people from the slavers. He wants to go to your settlement with his people. If you want to talk to him, Take him and his people to your settlement first.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText2 => new TextObject("{=strQuestDescription051}Lorin of the Cagie tells you that he doesn't trust the knights of sika because they didn't fulfill their oath to protect the continent and its people. The Elder of the sikan is waiting for you to discuss future plans in the village hall.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText3 => new TextObject("{=strQuestDescription052}Lorin of the Cagie and elder Monnai have sworn allegiance to you, but this is just the beginning. Lorin of the Cagie said that you shoould to find someone to assist you in protecting the village, and then you can seek help from more factions. First, listen to his plan to subdue Xiang the rogue.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText4 => new TextObject("{=strQuestDescription060}By Lorin's plan, Rogue Xiang Chuba joins you to fight against the Slavers. Go back to your village, and ask Xiang Chuba how to protect the village.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText5 => new TextObject("{=strQuestDescription058}Xiang Chuba joined your village, and taken the task of defending the village. He said something about the second time and so on, and said Lorin waits for you in the lords hall. Talk to Lorin about the plan to fight against the Slavers.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText6 => new TextObject("{=strQuestDescription061}Lorin and you discuss the plan about Slavers, Derian by your side wants to say something. Talk to Derian ask if Sika Knight may help you to defeat the Slavers.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText7 => new TextObject("{=strQuestDescription062}Derian explains, but you refuse hand the protection for Lorin and Cagie to Sika Knight. They don't want to offer any help to you. Derian says that if you want to know what happened between Cagie and Slavers, you should talk to Monnai. Sikans have a long history with Cagie.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText8 => new TextObject("{=strQuestDescription063}Chief Monnai told you the history of Cagie. It seems Cagie has some secrets. Now you should talk to Lorin first to discuss how to defeat the Slavers.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText9 => new TextObject("{=strQuestDescription064}Quest completed! You know the history of Cagie. Lorin gives you a map which have the locations of kingdoms you should to visit. You need to seek other factions that are willing to fight against the Slavers.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestWiseSage(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(FirstTaskText1, false);
	}

	public void OnQuestSikaLordUpdated()
	{
		if (questWiseSage.QuestState == 1)
		{
			((QuestBase)this).AddLog(FirstTaskText2, false);
		}
		if (questWiseSage.QuestState == 2)
		{
			((QuestBase)this).AddLog(FirstTaskText3, false);
		}
		if (questWiseSage.QuestState == 3)
		{
			((QuestBase)this).AddLog(FirstTaskText4, false);
		}
		if (questWiseSage.QuestState == 4)
		{
			((QuestBase)this).AddLog(FirstTaskText5, false);
		}
		if (questWiseSage.QuestState == 5)
		{
			((QuestBase)this).AddLog(FirstTaskText6, false);
		}
		if (questWiseSage.QuestState == 6)
		{
			((QuestBase)this).AddLog(FirstTaskText7, false);
		}
		if (questWiseSage.QuestState == 7)
		{
			((QuestBase)this).AddLog(FirstTaskText8, false);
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
		((QuestBase)this).AddLog(FirstTaskText9, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
