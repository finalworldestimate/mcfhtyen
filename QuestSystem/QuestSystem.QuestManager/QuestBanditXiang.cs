using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestBanditXiang : QuestBase
{
	public static QuestBanditXiang questBanditXiang;

	public override TextObject Title => new TextObject("{=strQuestName009}Xiang the Rogue", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject MeetSikaKnightText1 => new TextObject("{=strQuestDescription054}Lorin of the Cagie tells you that if you want to persuade Xiang, a rogue who has a reputation of robbing the rich and helps the poor, to join your cause, you must defeat him first. He seems to be near the village. Find and defeat him.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText3 => new TextObject("{=strQuestDescription055}You found Xiang near your settlement and defeated him, but he doesn't trust you and won't change his mind easily. Since Lorin gave you that advice, it's better to go back and ask him what to do next. He should have new plan.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText4 => new TextObject("{=strQuestDescription056}After you go back to find Lorin, he says that he has a new plan for Xiang. As you discussed the plan, a scout tells you Xiang and his forces are marching toward your settlement. Lorin suggests you to go out and fight.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText9 => new TextObject("{=strQuestDescription057}Task completed! After you finished Lorin's plan and trapped Xiang, Lorin appears and persuades him to join you. A guardian with such powerful hidden forces will surely offer your settlement some sort of protection.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestBanditXiang(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(MeetSikaKnightText1, false);
	}

	public void OnBlueIceQuestUpdated()
	{
		if (questBanditXiang.QuestState == 2)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText3, false);
		}
		if (questBanditXiang.QuestState == 3)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText4, false);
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
		((QuestBase)this).AddLog(MeetSikaKnightText9, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
