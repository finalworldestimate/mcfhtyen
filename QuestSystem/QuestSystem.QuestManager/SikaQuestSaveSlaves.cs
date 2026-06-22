using System;
using System.Collections.Generic;
using Helpers;
using QuestSystem.Behaviour;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace QuestSystem.QuestManager;

public class SikaQuestSaveSlaves : QuestBase
{
	public static SikaQuestSaveSlaves sikaQuestSaveSlaves;

	public override TextObject Title => new TextObject("{=strQuestName002}A Despairing Slave", (Dictionary<string, object>)null);

	[SaveableProperty(1)]
	public int QuestState { get; set; }

	public override bool IsRemainingTimeHidden => true;

	public override bool IsSpecialQuest => true;

	private TextObject SaveSlavesQuestText1
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected O, but got Unknown
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
			Settlement val2 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			TextObject val3 = new TextObject("{=strQuestDescription001}You accidently destroyed a warband belonging to the Slavers. The will most likely hunt you down for that. You released a slave girl nammed Sally, who claims her people can help you fight against the Slavers. Better go into the tavern ", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strQuestDescription002} and see if Vilken knows anything about these Slavers.", (Dictionary<string, object>)null);
			return new TextObject(((object)val3).ToString() + ((object)val2.EncyclopediaLinkWithName)?.ToString() + (object)val4, (Dictionary<string, object>)null);
		}
	}

	private TextObject SaveSlavesQuestTextUpdate
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
			TextObject val2 = new TextObject("{=strQuestDescription003}Vilken told you that you have stired up a beehive. Those Slavers are a very powerful faction on this continent. If you want to stay alive, you must find a way to fight them. The slave girl Sally told you to go to ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestDescription004} and save her people. They can help you fight the slavers.", (Dictionary<string, object>)null);
			return new TextObject(((object)val2).ToString() + ((object)val.EncyclopediaLinkWithName)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null);
		}
	}

	private TextObject SaveSlavesQuestText2
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			Settlement val = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
			return new TextObject("{=strQuestDescription005}Mission completed! With the help of the Sika Knights, you successfully rescued the Sikans from the Slavers's hand. Some choose to leave because they believe your party is too weak to protect them. The rest decide to view you as their new master. Their elder, Monnai, suggests you should find a location to establish your own settlement.", (Dictionary<string, object>)null);
		}
	}

	protected override void InitializeQuestOnGameLoad()
	{
	}

	protected override void SetDialogs()
	{
	}

	public SikaQuestSaveSlaves(string questId, Hero questGiver, CampaignTime duration, int rewardGold, Settlement targetSettlement)
		: base(questId, questGiver, duration, rewardGold)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((QuestBase)this).AddLog(SaveSlavesQuestText1, false);
	}

	public void OnSaveSlavesQuestUpdated()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (sikaQuestSaveSlaves.QuestState == 0)
		{
			((QuestBase)this).AddLog(SaveSlavesQuestTextUpdate, false);
		}
		if (sikaQuestSaveSlaves.QuestState == 1)
		{
			CharacterObject characterObject = Hero.MainHero.CharacterObject;
			CharacterObject val = CharacterObject.Find("slave_sally");
			EquipmentElement val2 = default(EquipmentElement);
			((EquipmentElement)(ref val2))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("burlap_sack_dress"), (ItemModifier)null, (ItemObject)null, false);
			((BasicCharacterObject)val).Equipment.AddEquipmentToSlotWithoutAgent((EquipmentIndex)6, val2);
			ConversationCharacterData val3 = default(ConversationCharacterData);
			((ConversationCharacterData)(ref val3))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
			ConversationCharacterData val4 = default(ConversationCharacterData);
			((ConversationCharacterData)(ref val4))._002Ector(val, (PartyBase)null, false, false, false, false, false);
			CampaignMapConversation.OpenConversation(val3, val4);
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
		((QuestBase)this).AddLog(SaveSlavesQuestText2, false);
		((QuestBase)this).CompleteQuestWithSuccess();
	}
}
