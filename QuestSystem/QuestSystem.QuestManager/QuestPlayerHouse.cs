using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestPlayerHouse : QuestBase
{
	public static QuestPlayerHouse questPlayerHouse;

	public override TextObject Title => new TextObject("{=strQuestName000}The Beginning of The Chaos", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	[SaveableProperty(2)]
	public Dictionary<int, bool> QuestItems { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestPlayerHouse(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
	}//IL_0003: Unknown result type (might be due to invalid IL or missing references)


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
