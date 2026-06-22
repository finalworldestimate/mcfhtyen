using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class QuestBanishLand : QuestBase
{
	public static QuestBanishLand questBanishLand;

	public override TextObject Title => new TextObject("{=strQuestName013}The State of Banishment", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject FirstTaskText1 => new TextObject("{=strQuestDescription1001}Elin's queen Radruweel wants you to go to The State of Banishment, and clear out all of the Devour Demons there.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText2 => new TextObject("{=strQuestDescription1002}By the power of Bracelet you enter The State of Banishment. Leave here and report your progress with Elin's queen Radruweel.", (Dictionary<string, object>)null);

	private TextObject FirstTaskText3 => new TextObject("{=strQuestDescription1003}Elin becomes your ally. Elin's princess Melethvon joins your party. At the same time, every week, the power of Bracelet is restored. You can enter The state of banishment in any town's menu option.{newline}(1.5.0 The story line ends here, thanks to play this mod, please follow us on ModDB and Nexusmods to waiting for update!)", (Dictionary<string, object>)null);

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public QuestBanishLand(string questId, Hero questGiver, CampaignTime duration, int rewardGold)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(FirstTaskText1, false);
	}

	public void OnSikaQuestUpdated()
	{
		if (questBanishLand.QuestState == 2)
		{
			((QuestBase)this).AddLog(FirstTaskText2, false);
		}
		if (questBanishLand.QuestState == 3)
		{
			((QuestBase)this).AddLog(FirstTaskText3, false);
		}
	}
}
