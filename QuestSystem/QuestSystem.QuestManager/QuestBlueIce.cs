using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestBlueIce : QuestBase
{
	public static QuestBlueIce questBlueIce;

	public override TextObject Title => new TextObject("{=strQuestName006}Lonely Icey", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject MeetSikaKnightText1 => new TextObject("{=strQuestDescription026}Ardron hopes you can help him look after little Icey. You should pay her a visit.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText2 => new TextObject("{=strQuestDescription027}Ardron hopes you can help him look after little Icey. But she clearly doesn't want to talk. You should ask Sally and see if she knows anything.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText3 => new TextObject("{=strQuestDescription028}You asked Sally about Icey. She told you that Icey's parents were killed by the slavers, so she closed herself off. Sally tells you there's a little boy called Navi in the village. Maybe he can help little Icey.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText4 => new TextObject("{=strQuestDescription029}You found little Navi, who says he can summon Icey's parents to solve her problems. But first he needs to find the statue that his father left him. It is said that the statue 'runs to the water'. It should be near the river of the village. Go and have a look.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText5 => new TextObject("{=strQuestDescription030}You successfully found the statue Navi wanted. Go back and find Navi.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText6 => new TextObject("{=strQuestDescription031}Navi asked you to bring the statue at night. It seems like the ritual can only be held at night. Navi said that he will wait for you near the campfire close to the place you found the statue.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText7 => new TextObject("{=strQuestDescription032}Through Navi's ritual, Icey saw her mother. After that, she didn't seem to be as unresponsive as before. Hopefully this can improve her condition. You should ask Monnai about the ritual.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText8 => new TextObject("{=strQuestDescription033}According to Monnai, the power Navi uses comes from the Mother Goddess, Ryenus. Is she really a God? As long as there is no malice to you, it should have no impact. Monnai also said that Icey wanted to thank you. You should go and find him again.", (Dictionary<string, object>)null);

	private TextObject MeetSikaKnightText9 => new TextObject("{=strQuestDescription034}Mission complete! Icey seems to be back to normal. Navi turns out to be the oracle of the sikan, who can channel the power of their Mother Goddess through various rituals. The sikan are not the ordinary people they seem.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestBlueIce(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(MeetSikaKnightText1, false);
	}

	public void OnBlueIceQuestUpdated()
	{
		if (questBlueIce.QuestState == 1)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText2, false);
		}
		if (questBlueIce.QuestState == 2)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText3, false);
		}
		if (questBlueIce.QuestState == 3)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText4, false);
		}
		if (questBlueIce.QuestState == 4)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText5, false);
		}
		if (questBlueIce.QuestState == 5)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText6, false);
		}
		if (questBlueIce.QuestState == 13)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText7, false);
		}
		if (questBlueIce.QuestState == 14)
		{
			((QuestBase)this).AddLog(MeetSikaKnightText8, false);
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
