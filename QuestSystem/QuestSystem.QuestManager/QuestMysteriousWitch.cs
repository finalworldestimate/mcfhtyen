using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestMysteriousWitch : QuestBase
{
	public static QuestMysteriousWitch questMysteriousWitch;

	public override TextObject Title => new TextObject("{=strQuestName011}A Mysterious Witch", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject FirstTaskText1 => new TextObject("{=strQuestDescription1201}Lorin has given you the location of the major forces you should visit. He said that the clan leader Monnai had extra things to tell you. Go and ask him what else he would say.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText2
	{
		get
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected O, but got Unknown
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Expected O, but got Unknown
			Settlement val = Settlement.Find("witch");
			Settlement val2 = ((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId.Contains("town_V9")).FirstOrDefault();
			TextObject val3 = new TextObject("{=strQuestDescription1202}Monet said that in", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strQuestDescription1203}Northeast of the forest", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strQuestDescription1204}There is the witch of the prophet may be able to help you.", (Dictionary<string, object>)null);
			return new TextObject(((object)val3).ToString() + ((object)val2.EncyclopediaLinkWithName)?.ToString() + ((object)val4)?.ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + (object)val5, (Dictionary<string, object>)null);
		}
	}

	private TextObject FirstTaskText3 => new TextObject("{=strQuestDescription1205}You come to the cottage that chief Monnai spoke about. A witch seems to take you into a strange dream, where you are killed by the enemy.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText4 => new TextObject("{=strQuestDescription1206}You finally wake up from your dream. Where is this? So you didn't die? There was a sound outside the door. Go out and investigate.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText5 => new TextObject("{=strQuestDescription1207}Lotas, the apprentice of the witch, told you what happened. What you saw and experienced was the future, but Lotas said it was only a possibility, and people could change their fate.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText6 => new TextObject("{=strQuestDescription1208}Quest accomplished! Lotas, the apprentice of the witch, gave you a Bracelet and decided to join your team to travel to the mainland. She said you need to go to the forests in the northwest of the mainland to find the stronghold of the Elin nationality. (the far north of the continent is covered with ice and snow.)", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestMysteriousWitch(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(FirstTaskText1, false);
	}

	public void OnSikaQuestUpdated()
	{
		if (questMysteriousWitch.QuestState == 2)
		{
			((QuestBase)this).AddLog(FirstTaskText2, false);
		}
		else if (questMysteriousWitch.QuestState == 4)
		{
			((QuestBase)this).AddLog(FirstTaskText3, false);
		}
		else if (questMysteriousWitch.QuestState == 5)
		{
			((QuestBase)this).AddLog(FirstTaskText4, false);
		}
		else if (questMysteriousWitch.QuestState == 6)
		{
			((QuestBase)this).AddLog(FirstTaskText5, false);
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
		((QuestBase)this).AddLog(FirstTaskText6, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
