using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BaseOverhaul.GameData;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Overlay;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace BaseOverhaul.BehaviorBases;

public class BaseBehaviour : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConditionDelegate _003C_003E9__6_0;

		public static OnConditionDelegate _003C_003E9__9_0;

		public static OnConsequenceDelegate _003C_003E9__9_1;

		public static OnConditionDelegate _003C_003E9__9_2;

		public static OnConsequenceDelegate _003C_003E9__9_3;

		public static OnConditionDelegate _003C_003E9__9_4;

		public static OnConsequenceDelegate _003C_003E9__9_5;

		public static OnConditionDelegate _003C_003E9__9_6;

		public static OnConsequenceDelegate _003C_003E9__9_7;

		internal bool _003CAddBaseDialogs_003Eb__6_0()
		{
			return Hero.OneToOneConversationHero != null;
		}

		internal bool _003CAddBaseTownMenu_003Eb__9_0(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)18;
			return false;
		}

		internal void _003CAddBaseTownMenu_003Eb__9_1(MenuCallbackArgs x)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			Settlement currentSettlement = Settlement.CurrentSettlement;
			TextObject val = new TextObject("{=strAddBaseTownMenu004}Town Development", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString()));
		}

		internal bool _003CAddBaseTownMenu_003Eb__9_2(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)13;
			return true;
		}

		internal void _003CAddBaseTownMenu_003Eb__9_3(MenuCallbackArgs x)
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Expected O, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected O, but got Unknown
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected O, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Expected O, but got Unknown
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Expected O, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected O, but got Unknown
			if (Hero.MainHero.Clan.Influence > 1f)
			{
				TextObject val = new TextObject("{=strAddBaseTownMenu006}Spend Influence To Recruit Troops", (Dictionary<string, object>)null);
				TextObject val2 = new TextObject("{=strAddBaseTownMenu007}You can spend 2 influence to recruit a local troop.", (Dictionary<string, object>)null);
				TextObject val3 = new TextObject("{=strAddBaseTownMenu008}Confirm Recruiting", (Dictionary<string, object>)null);
				TextObject val4 = new TextObject("{=strAddBaseTownMenu009}Cancel Recruiting", (Dictionary<string, object>)null);
				InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)SommonNewSoilder, (Action)ContinueGameButton, "", 0f, (Action)null);
				InformationManager.ShowInquiry(val5, true, false);
			}
			else
			{
				TextObject val6 = new TextObject("{=strAddBaseTownMenu010}Not Enough Influence", (Dictionary<string, object>)null);
				TextObject val7 = new TextObject("{=strAddBaseTownMenu011}You don't have enough influence to recruit local troop.", (Dictionary<string, object>)null);
				TextObject val8 = new TextObject("{=strAddBaseTownMenu012}Cancel Recruiting", (Dictionary<string, object>)null);
				TextObject val9 = new TextObject("{=strAddBaseTownMenu013}Cancel Recruiting", (Dictionary<string, object>)null);
				InquiryData val10 = new InquiryData(((object)val6).ToString(), ((object)val7).ToString(), true, false, ((object)val8).ToString(), ((object)val9).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
				InformationManager.ShowInquiry(val10, true, false);
			}
		}

		internal bool _003CAddBaseTownMenu_003Eb__9_4(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)13;
			return true;
		}

		internal void _003CAddBaseTownMenu_003Eb__9_5(MenuCallbackArgs x)
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Expected O, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected O, but got Unknown
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected O, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Expected O, but got Unknown
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Expected O, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected O, but got Unknown
			if (Hero.MainHero.Clan.Influence > 19f)
			{
				TextObject val = new TextObject("{=strAddBaseTownMenu015}Spend Influence To Recruit Veteran", (Dictionary<string, object>)null);
				TextObject val2 = new TextObject("{=strAddBaseTownMenu016}You can spend 20 influence to recruit a local veteran.", (Dictionary<string, object>)null);
				TextObject val3 = new TextObject("{=strAddBaseTownMenu017}Confirm Recruiting", (Dictionary<string, object>)null);
				TextObject val4 = new TextObject("{=strAddBaseTownMenu018}Cancel Recruiting", (Dictionary<string, object>)null);
				InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)SommonOldSoilder, (Action)ContinueGameButton, "", 0f, (Action)null);
				InformationManager.ShowInquiry(val5, true, false);
			}
			else
			{
				TextObject val6 = new TextObject("{=strAddBaseTownMenu019}Not Enough Influence", (Dictionary<string, object>)null);
				TextObject val7 = new TextObject("{=strAddBaseTownMenu020}You don't have enough influence to recruit local veteran.", (Dictionary<string, object>)null);
				TextObject val8 = new TextObject("{=strAddBaseTownMenu021}Cancel Rcruiting", (Dictionary<string, object>)null);
				TextObject val9 = new TextObject("{=strAddBaseTownMenu022}Cancel Recruiting", (Dictionary<string, object>)null);
				InquiryData val10 = new InquiryData(((object)val6).ToString(), ((object)val7).ToString(), true, false, ((object)val8).ToString(), ((object)val9).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
				InformationManager.ShowInquiry(val10, true, false);
			}
		}

		internal bool _003CAddBaseTownMenu_003Eb__9_6(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddBaseTownMenu_003Eb__9_7(MenuCallbackArgs x)
		{
			GameMenu.SwitchToMenu("town");
		}
	}

	private int _hero_main_options_normalValue;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)HourlyRecoverStamina);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<CustomGameSetting>("_CustomGameSetting", ref CustomGameSetting.customGameSetting);
		dataStore.SyncData<GameResourcesData>("_GameResourcesData", ref GameResourcesData.instance);
		dataStore.SyncData<GameSelfSettlementData>("_GameSelfSettlementData", ref GameSelfSettlementData.instance);
		dataStore.SyncData<SikaExtensionDataMethod>("_SikaExtensionDataMethod", ref SikaExtensionDataMethod.instance);
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		AddBaseDialogs(campaignGameStarter);
		AddBaseTownMenu(campaignGameStarter);
	}

	private void HourlyRecoverStamina()
	{
		Settlement currentSettlement = Hero.MainHero.CurrentSettlement;
		bool flag = currentSettlement == null || !currentSettlement.IsTown;
		List<Hero> list = new List<Hero>();
		list.AddRange(Hero.MainHero.CompanionsInParty);
		list.AddRange(Hero.MainHero.Siblings);
		list.AddRange(Hero.MainHero.Children);
		list.Add(Hero.MainHero);
		foreach (Hero item in list)
		{
			RecoverStamina(item);
		}
	}

	private void RecoverStamina(Hero hero)
	{
		CraftingCampaignBehavior campaignBehavior = CampaignBehaviorBase.GetCampaignBehavior<CraftingCampaignBehavior>();
		int maxHeroCraftingStamina = campaignBehavior.GetMaxHeroCraftingStamina(hero);
		int heroCraftingStamina = campaignBehavior.GetHeroCraftingStamina(hero);
		int num = maxHeroCraftingStamina / 50;
		if (heroCraftingStamina < maxHeroCraftingStamina)
		{
			campaignBehavior.SetHeroCraftingStamina(hero, heroCraftingStamina + num);
			if (campaignBehavior.GetHeroCraftingStamina(hero) > maxHeroCraftingStamina)
			{
				campaignBehavior.SetHeroCraftingStamina(hero, maxHeroCraftingStamina);
			}
		}
	}

	public void AddBaseDialogs(CampaignGameStarter campaignGameStarter)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected O, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected O, but got Unknown
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected O, but got Unknown
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected O, but got Unknown
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected O, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Expected O, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Expected O, but got Unknown
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected O, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected O, but got Unknown
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Expected O, but got Unknown
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Expected O, but got Unknown
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Expected O, but got Unknown
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Expected O, but got Unknown
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Expected O, but got Unknown
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Expected O, but got Unknown
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Expected O, but got Unknown
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Expected O, but got Unknown
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Expected O, but got Unknown
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Expected O, but got Unknown
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__6_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => Hero.OneToOneConversationHero != null;
			_003C_003Ec._003C_003E9__6_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddPlayerLine("add_tavernkeeperDialog_first", "hero_main_options", "add_tavernkeeperDialog_first_start", "{=strAddBaseDialogs001}Greetings, have you heard anything intersting?", (OnConditionDelegate)obj, new OnConsequenceDelegate(Random_hero_main_options_normalValue), 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_1", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs002}Some people claim that they have seen large triangle shaped buildings in the southern desert.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 1), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_2", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs003}Someone claims that they saw some creatures of legend in the forest to the north.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 2), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_3", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs004}There have been corrupt events happening in the Yan Dynasty recently.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 3), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_4", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs005}Have you seen any werewolves? I saw one of them once during my trip around the world!", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 4), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_5", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs006}Once while traveling beyong this land I met people who are like elves on an island in the sea.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 5), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_6", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs007}Be careful traveler, there are people watching you from the darkness!", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 6), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_7", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs008}No more interesting stories, just another boring day.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 7), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_8", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs009}I heard that one lord sacrificed his soul to the demons.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 8), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_9", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs010}The warbands want to start wars again. It's always people like us who are suffering.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 9), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_10", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs011}If you are lucky enough you may find some treasures.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 10), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_11", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs012}The war is starting again. People never seem to learn from history.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 11), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_12", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs013}My old wound is starting to hurt again and my ankle is in pain.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 12), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_13", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs014}It is very nice to talk to you, we shall meet again.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 13), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_14", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs015}The destiny of human is falling. The wheel of destiny is running again.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 14), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_15", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs016}I recently heard someone was attacked by wolves nearby and all the sheep in the sheepfold were killed.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 15), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_16", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs017}The sky in the west is gloomy. Hope it won't affect the army's march.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 16), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_17", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs018}*Bad words*, where are my new gloves? My old ones are almost worn out.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 17), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_18", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs019}In a few days I will go back to my hometown. I want to know if any of my relatives still live there. It's time to go back and have a look.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 18), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_19", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs020}Rumor says there's a madman wandering the nearby black forest. Many people think it's a monster from the past.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 19), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_20", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs021}There are more and more bandits on the road. We must stay alert.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 20), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_21", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs022}I used to be an adventurer like you, until a blade hit my skull. Look at the nasty scar I have.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 21), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_22", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs023}The roast beef in that tavern is delicious. My brother ate two pounds last time he was here.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 22), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_23", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs024}The nordic invaders are ravaging the northern gulf. Now the transport is cut off and people are escaping from that region.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 23), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_24", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs025}I want to go to Oaks Lake once. It is said that the lake can wash people's hearts.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 24), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_25", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs026}Another nameless small clan from the south won the fief. If you ask me, they are just a bunch of beggars. I am the one who should receive that fief.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 25), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_26", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs027}Some people in the city said that nearby bandits have appeared again. They formed several small bands to intercept patrols on the edge of the city. Thankfully they didn't do anything to the villagers.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 26), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_27", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs028}My eldest son was expelled from school. According to the school, he was involved in a fight. It is obvious that the truth is some childrens from the noble family have been bullying him. I have spent all of my savings for his enrollment. My only choice now is to send him to be an apprentice under a craftsman.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 27), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_28", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs029}Last time when I went for a drink, I met a young man who was dead drunk. I took everything valuable from him. Yes, I did. Someone will take it sooner or later. He's just some drunk.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 28), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_29", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs030}One of my soldiers deserted, just as I predicted. Always complaining about everything. I think this is better for him. A soldier as such won't survive long in battle.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 29), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_30", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs031}Recently a new guy won five times as champion in the arena. People said he was from the other side of the sea. Others say he was just a veteran of war.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 30), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_31", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs032}My deputy who fought alongside me for six years was killed. He took an arrow for me even though my helmet can take that shot. He just fell down without saying a word. Neither did I.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 31), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_32", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs033}Last time I went hunting, I met some robbers looting the villagers. Ha! We drove the robbers away, but all the villagers were dead. Even mere peasants can still possess something valuable. Right?", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 32), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_33", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs034}Have you visited the tavern in town? Yes, the one to the west. You will never forgot those girls in the back street.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 33), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_34", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs035}I saw a brochure in a tavern by a traveler. It's full of ..., if this thing can be mass-produced, it will definitely sell!", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 34), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_35", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs036}It's a beautiful day outside. Birds are singing. Flowers are blooming.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 35), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_36", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs037}Have you heard? Some tribes live in the northern forest and they never seem to leave. Their only connection to the outside world is through trade with the nearby village.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 36), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_37", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs038}A Prouen Caravan was attacked by bandits. Their merchandise include some high quality fur pelts. Some of which belong to the nobles in the empire.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 37), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_38", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs039}We are wasting time, hurry up, we have a whole world to save!", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 38), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_39", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs040}Last time I went to town, a guy with a bucket walked into my horse and got my boots wet. According to the law, such a bastard should be hanged. But now, he's living in prison in a 'moist' way.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 39), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_40", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs041}Rumors say some villagers captured and killed a witch, then a strange plague spread throughout the village.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 40), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("add_tavernkeeperDialog_first_41", "add_tavernkeeperDialog_first_start", "hero_main_options", "{=strAddBaseDialogs042}The recent situation is not very peaceful. Several villages were burned down because of the invasion of foreigners from the east.", (OnConditionDelegate)(() => Hero.OneToOneConversationHero != null && _hero_main_options_normalValue == 41), (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
	}

	private void Random_hero_main_options_normalValue()
	{
		int hero_main_options_normalValue = MBRandom.RandomInt(1, 41);
		_hero_main_options_normalValue = hero_main_options_normalValue;
	}

	private bool Town_twoc_addoption1(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)18;
		bool flag = false;
		if (Hero.MainHero.CurrentSettlement.OwnerClan.Kingdom == Hero.MainHero.Clan.Kingdom)
		{
			flag = true;
		}
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	public void AddBaseTownMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0031: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		campaignGameStarter.AddGameMenuOption("town", "town_twoc_addoption1", "{=strAddBaseTownMenu001}Town Barracks", new OnConditionDelegate(Town_twoc_addoption1), new OnConsequenceDelegate(TownDecisionFunction), false, 0, false);
		campaignGameStarter.AddGameMenu("town_menu_decisionfunction", "{=strAddBaseTownMenu002}You can recruit local troops in the town barracks by spending your influence.", new OnInitDelegate(InitTownOptionFunction), (MenuOverlayType)2, (MenuFlags)0, (object)null);
		object obj = _003C_003Ec._003C_003E9__9_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)18;
				return false;
			};
			_003C_003Ec._003C_003E9__9_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__9_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Expected O, but got Unknown
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Expected O, but got Unknown
				Settlement currentSettlement = Settlement.CurrentSettlement;
				TextObject val9 = new TextObject("{=strAddBaseTownMenu004}Town Development", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val9).ToString()));
			};
			_003C_003Ec._003C_003E9__9_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("town_menu_decisionfunction", "town_test_menu_option1", "{=strAddBaseTownMenu003}Town Development", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, 1, false);
		object obj3 = _003C_003Ec._003C_003E9__9_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)13;
				return true;
			};
			_003C_003Ec._003C_003E9__9_2 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__9_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b3: Expected O, but got Unknown
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c0: Expected O, but got Unknown
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cd: Expected O, but got Unknown
				//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Expected O, but got Unknown
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0122: Expected O, but got Unknown
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Expected O, but got Unknown
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Expected O, but got Unknown
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Expected O, but got Unknown
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Expected O, but got Unknown
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Expected O, but got Unknown
				if (Hero.MainHero.Clan.Influence > 1f)
				{
					TextObject val9 = new TextObject("{=strAddBaseTownMenu006}Spend Influence To Recruit Troops", (Dictionary<string, object>)null);
					TextObject val10 = new TextObject("{=strAddBaseTownMenu007}You can spend 2 influence to recruit a local troop.", (Dictionary<string, object>)null);
					TextObject val11 = new TextObject("{=strAddBaseTownMenu008}Confirm Recruiting", (Dictionary<string, object>)null);
					TextObject val12 = new TextObject("{=strAddBaseTownMenu009}Cancel Recruiting", (Dictionary<string, object>)null);
					InquiryData val13 = new InquiryData(((object)val9).ToString(), ((object)val10).ToString(), true, true, ((object)val11).ToString(), ((object)val12).ToString(), (Action)SommonNewSoilder, (Action)ContinueGameButton, "", 0f, (Action)null);
					InformationManager.ShowInquiry(val13, true, false);
				}
				else
				{
					TextObject val14 = new TextObject("{=strAddBaseTownMenu010}Not Enough Influence", (Dictionary<string, object>)null);
					TextObject val15 = new TextObject("{=strAddBaseTownMenu011}You don't have enough influence to recruit local troop.", (Dictionary<string, object>)null);
					TextObject val16 = new TextObject("{=strAddBaseTownMenu012}Cancel Recruiting", (Dictionary<string, object>)null);
					TextObject val17 = new TextObject("{=strAddBaseTownMenu013}Cancel Recruiting", (Dictionary<string, object>)null);
					InquiryData val18 = new InquiryData(((object)val14).ToString(), ((object)val15).ToString(), true, false, ((object)val16).ToString(), ((object)val17).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
					InformationManager.ShowInquiry(val18, true, false);
				}
			};
			_003C_003Ec._003C_003E9__9_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("town_menu_decisionfunction", "town_test_menu_option2", "{=strAddBaseTownMenu005}Recruit Troops", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, false, 2, false);
		object obj5 = _003C_003Ec._003C_003E9__9_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)13;
				return true;
			};
			_003C_003Ec._003C_003E9__9_4 = val5;
			obj5 = (object)val5;
		}
		object obj6 = _003C_003Ec._003C_003E9__9_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b3: Expected O, but got Unknown
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c0: Expected O, but got Unknown
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cd: Expected O, but got Unknown
				//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Expected O, but got Unknown
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0122: Expected O, but got Unknown
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Expected O, but got Unknown
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Expected O, but got Unknown
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Expected O, but got Unknown
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Expected O, but got Unknown
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Expected O, but got Unknown
				if (Hero.MainHero.Clan.Influence > 19f)
				{
					TextObject val9 = new TextObject("{=strAddBaseTownMenu015}Spend Influence To Recruit Veteran", (Dictionary<string, object>)null);
					TextObject val10 = new TextObject("{=strAddBaseTownMenu016}You can spend 20 influence to recruit a local veteran.", (Dictionary<string, object>)null);
					TextObject val11 = new TextObject("{=strAddBaseTownMenu017}Confirm Recruiting", (Dictionary<string, object>)null);
					TextObject val12 = new TextObject("{=strAddBaseTownMenu018}Cancel Recruiting", (Dictionary<string, object>)null);
					InquiryData val13 = new InquiryData(((object)val9).ToString(), ((object)val10).ToString(), true, true, ((object)val11).ToString(), ((object)val12).ToString(), (Action)SommonOldSoilder, (Action)ContinueGameButton, "", 0f, (Action)null);
					InformationManager.ShowInquiry(val13, true, false);
				}
				else
				{
					TextObject val14 = new TextObject("{=strAddBaseTownMenu019}Not Enough Influence", (Dictionary<string, object>)null);
					TextObject val15 = new TextObject("{=strAddBaseTownMenu020}You don't have enough influence to recruit local veteran.", (Dictionary<string, object>)null);
					TextObject val16 = new TextObject("{=strAddBaseTownMenu021}Cancel Rcruiting", (Dictionary<string, object>)null);
					TextObject val17 = new TextObject("{=strAddBaseTownMenu022}Cancel Recruiting", (Dictionary<string, object>)null);
					InquiryData val18 = new InquiryData(((object)val14).ToString(), ((object)val15).ToString(), true, false, ((object)val16).ToString(), ((object)val17).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
					InformationManager.ShowInquiry(val18, true, false);
				}
			};
			_003C_003Ec._003C_003E9__9_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddGameMenuOption("town_menu_decisionfunction", "town_test_menu_option3", "{=strAddBaseTownMenu014}Recruit Veteran", (OnConditionDelegate)obj5, (OnConsequenceDelegate)obj6, false, 3, false);
		object obj7 = _003C_003Ec._003C_003E9__9_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__9_6 = val7;
			obj7 = (object)val7;
		}
		object obj8 = _003C_003Ec._003C_003E9__9_7;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				GameMenu.SwitchToMenu("town");
			};
			_003C_003Ec._003C_003E9__9_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddGameMenuOption("town_menu_decisionfunction", "town_test_menu_option4", "{=strAddBaseTownMenu023}Leave", (OnConditionDelegate)obj7, (OnConsequenceDelegate)obj8, false, 4, false);
	}

	public static void SommonNewSoilder()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		CharacterObject basicTroop = MobileParty.MainParty.CurrentSettlement.Culture.BasicTroop;
		Clan clan = Hero.MainHero.Clan;
		clan.Influence -= 2f;
		MobileParty.MainParty.AddElementToMemberRoster(basicTroop, 1, false);
		TextObject val = new TextObject("{=strSommonNewSoilder001}You spent 2 influence and ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strSommonNewSoilder002}joined your party.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + ((object)((BasicCharacterObject)basicTroop).Name)?.ToString() + (object)val2));
	}

	public static void SommonOldSoilder()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		CharacterObject val = MobileParty.MainParty.CurrentSettlement.Culture.BasicTroop;
		while (val.UpgradeTargets.Length != 0)
		{
			val = Extensions.GetRandomElement<CharacterObject>(val.UpgradeTargets);
		}
		if (val != null)
		{
			Clan clan = Hero.MainHero.Clan;
			clan.Influence -= 20f;
			MobileParty.MainParty.AddElementToMemberRoster(val, 1, false);
			TextObject val2 = new TextObject("{=strSommonOldSoilder001}You spent 2 influence and ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strSommonOldSoilder002}joined your party.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString() + ((object)((BasicCharacterObject)val).Name)?.ToString() + (object)val3));
		}
	}

	public static void ContinueGameButton()
	{
	}

	private void TownDecisionFunction(MenuCallbackArgs args)
	{
		GameMenu.SwitchToMenu("town_menu_decisionfunction");
	}

	private void InitTownOptionFunction(MenuCallbackArgs args)
	{
	}
}
