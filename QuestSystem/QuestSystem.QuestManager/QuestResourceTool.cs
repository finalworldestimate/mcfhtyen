using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestResourceTool : QuestBase
{
	public static QuestResourceTool questResourceTool;

	public override TextObject Title => new TextObject("{=strQuestName005}Resources and Tools", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	[SaveableProperty(2)]
	public Dictionary<int, bool> QuestItems { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject QuestStartText1 => new TextObject("{=strQuestDescription020}You decide to establish a settlement with the Sikans. The construction work is on its way. Sally told you that they are collecting resources in the wild near the settlement. It might be good to see what can hepl them.", (Dictionary<string, object>)null);

	private TextObject QuestStartText2 => new TextObject("{=strQuestDescription021}A Sikan named Ardron told you that they are collecting resources here. You can help him collect 10 hardwoods to complete today's work. (use any melee weapon to cut resources in the site to obtain resources.)", (Dictionary<string, object>)null);

	private TextObject QuestStartText3 => new TextObject("{=strQuestDescription022}Ardron taught you how to craft tools. Use the Resources and Tools menu to craft them. If you use the correct tools, you will collect cooresponding resources much quicker. Ardron asked you to use the stone pick he gave you to collect 20 stones for him. The stones are on the other side of the river. (in the scene, you can open the Resources and Tools menu by pressing the 'Q' key, and in the campaign map, you can enter the Resources and Tools menu by pressing the 'U' key", (Dictionary<string, object>)null);

	private TextObject QuestStartText4 => new TextObject("{=strQuestDescription023}You have collected enough stone. Ardron tells you some chickens roam in the forest ahead. If you hunt these chickens and harvest 10 food, you can hold a feast in the village. This will surely boost the construction speed of the village.", (Dictionary<string, object>)null);

	private TextObject QuestStartText5 => new TextObject("{=strQuestDescription024}You have collected enough food. Ardron said if you want to make the village functional, you still need 50 wood, 50 stone and 20 food.", (Dictionary<string, object>)null);

	private TextObject QuestStartTextFinal => new TextObject("{=strQuestDescription025}Mission complete! You have provided all the resources needed for the village's infrastructure construction. The Sikan have already completed the construction of the village. It's time to go to the village and discuss your next step.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestResourceTool(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(QuestStartText1, false);
	}

	public void OnQuestResourceToolUpdated()
	{
		if (questResourceTool.QuestState == 1)
		{
			((QuestBase)this).AddLog(QuestStartText2, false);
		}
		if (questResourceTool.QuestState == 2)
		{
			((QuestBase)this).AddLog(QuestStartText3, false);
		}
		if (questResourceTool.QuestState == 3)
		{
			((QuestBase)this).AddLog(QuestStartText4, false);
		}
		if (questResourceTool.QuestState == 4)
		{
			((QuestBase)this).AddLog(QuestStartText5, false);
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
		((QuestBase)this).AddLog(QuestStartTextFinal, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
