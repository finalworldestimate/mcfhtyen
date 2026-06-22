using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestElinVillage : QuestBase
{
	public static QuestElinVillage questElinVillage;

	public override TextObject Title => new TextObject("{=strQuestName012}The Settlement of Elin", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject FirstTaskText1
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			Settlement val = Settlement.Find("elf");
			TextObject val2 = new TextObject("{=strQuestDescription1301}The wizard apprentice Lotas gave you a Bracelet and said that if you want to solve the problem at hand, you need to go to the forest near the northwest corner of the mainland", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription1302}, find a way to enter the settlement of the Elin clan. Once there, someone may be able to help you. (the far north of the continent is a land covered with snow.)", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + (object)val3, (Dictionary<string, object>)null);
		}
	}

	private TextObject FirstTaskText2
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			Settlement val = ((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId.Contains("town_B1")).FirstOrDefault();
			TextObject val2 = new TextObject("{=strQuestDescription1303}You saved Geliran, the Scout of the Elin clan, outside the misty forest. She told you that Princess Melethvon of the Elin clan was captured by the slaver group. You have to go quickly.", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription1304}Save Princess Melethvon near. Maybe you can find a way to enter the Elin stronghold through them.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + (object)val3, (Dictionary<string, object>)null);
		}
	}

	private TextObject FirstTaskText3
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			Settlement val = ((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId.Contains("town_B1")).FirstOrDefault();
			return new TextObject("{=strQuestDescription1305}You rescued princess Melethvon from the hands of the slaver group. When you showed her the Bracelet Lotas gave you. She decided to take you into the territory of the Elin clan.", (Dictionary<string, object>)null);
		}
	}

	private TextObject FirstTaskText4 => new TextObject("{=strQuestDescription1306}Under the leadership of the princess of the Elin clan, you have successfully entered the stronghold of the Elin clan. Go to find Geliran first.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText5 => new TextObject("{=strQuestDescription1307}Geliran has told the queen of the Elin family about you, Radruweel. Talk to Radruweel of Elin's stronghold and see if she can resist the slaver group with you.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText6 => new TextObject("{=strQuestDescription1308}Elin queen Radruweel told you about the Devour Demons and The state of banishment. You need to help the Elin clan clean up the demons in The state of banishment in exchange for the help of the Elin clan.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText7 => new TextObject("{=strQuestDescription1309}Quest accomplished! You agree to help the Elin clan clear the demons in The state of banishment in exchange for their help.", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestElinVillage(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(FirstTaskText1, false);
	}

	public void OnSikaQuestUpdated()
	{
		if (questElinVillage.QuestState == 3)
		{
			((QuestBase)this).AddLog(FirstTaskText2, false);
		}
		if (questElinVillage.QuestState == 5)
		{
			((QuestBase)this).AddLog(FirstTaskText3, false);
		}
		if (questElinVillage.QuestState == 6)
		{
			((QuestBase)this).AddLog(FirstTaskText4, false);
		}
		if (questElinVillage.QuestState == 7)
		{
			((QuestBase)this).AddLog(FirstTaskText5, false);
		}
		if (questElinVillage.QuestState == 8)
		{
			((QuestBase)this).AddLog(FirstTaskText6, false);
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
		((QuestBase)this).AddLog(FirstTaskText7, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
