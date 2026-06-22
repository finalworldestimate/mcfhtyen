using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BaseOverhaul.GameData;
using BaseOverhaul.Utils;
using Helpers;
using PetSystem.PetManagment;
using QuestSystem.QuestManager;
using SettlementSelfBuild.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Overlay;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TheLandOfSika.CustomGauntletUI;

namespace TheLandOfSika.Behaviors;

internal class CommonBehavior : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnInitDelegate _003C_003E9__13_0;

		public static OnConditionDelegate _003C_003E9__13_1;

		public static OnConsequenceDelegate _003C_003E9__13_2;

		public static OnConditionDelegate _003C_003E9__13_3;

		public static OnConsequenceDelegate _003C_003E9__13_4;

		public static OnConditionDelegate _003C_003E9__13_5;

		public static OnConsequenceDelegate _003C_003E9__13_6;

		public static OnConditionDelegate _003C_003E9__13_7;

		public static OnConsequenceDelegate _003C_003E9__13_8;

		public static OnConditionDelegate _003C_003E9__13_9;

		public static OnConsequenceDelegate _003C_003E9__13_10;

		public static OnConditionDelegate _003C_003E9__13_11;

		public static OnConsequenceDelegate _003C_003E9__13_12;

		public static OnInitDelegate _003C_003E9__14_0;

		public static OnConditionDelegate _003C_003E9__14_1;

		public static OnConsequenceDelegate _003C_003E9__14_2;

		public static OnConditionDelegate _003C_003E9__14_3;

		public static OnConsequenceDelegate _003C_003E9__14_4;

		public static OnConditionDelegate _003C_003E9__14_5;

		public static OnConsequenceDelegate _003C_003E9__14_6;

		public static OnConditionDelegate _003C_003E9__14_7;

		public static OnConsequenceDelegate _003C_003E9__14_8;

		internal void _003CAddPlayerPartyMenu_003Eb__13_0(MenuCallbackArgs args)
		{
			GameState activeState = GameStateManager.Current.ActiveState;
			MapState val;
			if ((val = (MapState)(object)((activeState is MapState) ? activeState : null)) != null)
			{
				val.Handler.TeleportCameraToMainParty();
			}
			args.MenuContext.SetBackgroundMeshName("wait_empire_village");
		}

		internal bool _003CAddPlayerPartyMenu_003Eb__13_1(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)17;
			return true;
		}

		internal void _003CAddPlayerPartyMenu_003Eb__13_2(MenuCallbackArgs x)
		{
			SelfSettlementMissionMethod.OpenSikaCampMission("sika_camp_scene");
		}

		internal bool _003CAddPlayerPartyMenu_003Eb__13_3(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)18;
			bool flag = false;
			if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 14)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddPlayerPartyMenu_003Eb__13_4(MenuCallbackArgs x)
		{
			PetMain.CreateVMLayer();
		}

		internal bool _003CAddPlayerPartyMenu_003Eb__13_5(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)23;
			return true;
		}

		internal void _003CAddPlayerPartyMenu_003Eb__13_6(MenuCallbackArgs x)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			TextObject val = new TextObject("{=strSikaInformationMessage060}Still developing!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString())));
		}

		internal bool _003CAddPlayerPartyMenu_003Eb__13_7(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)5;
			bool flag = false;
			if (QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 1)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddPlayerPartyMenu_003Eb__13_8(MenuCallbackArgs x)
		{
			ToolCreationScreen.CreateVMLayer();
		}

		internal bool _003CAddPlayerPartyMenu_003Eb__13_9(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)18;
			return true;
		}

		internal void _003CAddPlayerPartyMenu_003Eb__13_10(MenuCallbackArgs x)
		{
			GameMenu.SwitchToMenu("PlayerSettingMenu");
		}

		internal bool _003CAddPlayerPartyMenu_003Eb__13_11(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddPlayerPartyMenu_003Eb__13_12(MenuCallbackArgs x)
		{
			PlayerEncounter.Finish(true);
		}

		internal void _003CAddPlayerSettingMenu_003Eb__14_0(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("wait_empire_village");
		}

		internal bool _003CAddPlayerSettingMenu_003Eb__14_1(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)17;
			return true;
		}

		internal void _003CAddPlayerSettingMenu_003Eb__14_2(MenuCallbackArgs x)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			TextObject val = new TextObject("{=strSikaInformationMessage064}Off", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strSikaInformationMessage065}On", (Dictionary<string, object>)null);
			string text;
			if (CustomGameSetting.customGameSetting.IsTorch)
			{
				CustomGameSetting.customGameSetting.IsTorch = false;
				text = ((object)val).ToString();
			}
			else
			{
				CustomGameSetting.customGameSetting.IsTorch = true;
				text = ((object)val2).ToString();
			}
			TextObject val3 = new TextObject("{=strSikaInformationMessage061}Current torch state", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val3).ToString() + text)));
		}

		internal bool _003CAddPlayerSettingMenu_003Eb__14_3(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)17;
			return true;
		}

		internal void _003CAddPlayerSettingMenu_003Eb__14_4(MenuCallbackArgs x)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			TextObject val = new TextObject("{=strSikaInformationMessage064}Off", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strSikaInformationMessage065}On", (Dictionary<string, object>)null);
			string text;
			if (CustomGameSetting.customGameSetting.IsFlag)
			{
				CustomGameSetting.customGameSetting.IsFlag = false;
				text = ((object)val).ToString();
			}
			else
			{
				CustomGameSetting.customGameSetting.IsFlag = true;
				text = ((object)val2).ToString();
			}
			TextObject val3 = new TextObject("{=strSikaInformationMessage062}Current flag state", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val3).ToString() + text)));
		}

		internal bool _003CAddPlayerSettingMenu_003Eb__14_5(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)17;
			return true;
		}

		internal void _003CAddPlayerSettingMenu_003Eb__14_6(MenuCallbackArgs x)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			TextObject val = new TextObject("{=strSikaInformationMessage064}Off", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strSikaInformationMessage065}On", (Dictionary<string, object>)null);
			string text;
			if (CustomGameSetting.customGameSetting.IsFireArrow)
			{
				CustomGameSetting.customGameSetting.IsFireArrow = false;
				text = ((object)val).ToString();
			}
			else
			{
				CustomGameSetting.customGameSetting.IsFireArrow = true;
				text = ((object)val2).ToString();
			}
			TextObject val3 = new TextObject("{=strSikaInformationMessage063}Current fireArrow state", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val3).ToString() + text)));
		}

		internal bool _003CAddPlayerSettingMenu_003Eb__14_7(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddPlayerSettingMenu_003Eb__14_8(MenuCallbackArgs x)
		{
			GameMenu.SwitchToMenu("PlayerPartyMenu");
		}
	}

	private bool initServe = true;

	private bool playerMessage = true;

	public override void RegisterEvents()
	{
		CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener((object)this, (Action)onLoadFinished);
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)CommonDailyEvent);
		CampaignEvents.MobilePartyCreated.AddNonSerializedListener((object)this, (Action<MobileParty>)OnMobilePartyCreated);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)currentSettlementProgress);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)PlayerSettlementGainResources);
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		hint();
		petVoid();
		AddPlayerPartyMenu(campaignGameStarter);
		AddPlayerSettingMenu(campaignGameStarter);
	}

	private void hint()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		TextObject val = new TextObject("{=strSikaInformationMessage001}Due to the engine rendering of MB 2, when you enter the game or enter the battlefield and load the model or map for the first time, the picture will get stuck. Please wait patiently for a few minutes, or wait for the characters in the picture to be fully displayed before you can operate (the specific time varies according to the computer configuration).", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strSikaInformationMessage002}The land of Sika does not recommend that you install other mods or use modifiers, and there is no need to add any pre mods. Installing other mods or using modifiers may cause conflicts or crash bad files. For the crash caused by this kind of situation, please close other mods and modifiers and reopen the new game to play. Thank you for your support.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strSikaInformationMessage003}You are playing the land of Sika version 1.5.0, please pay attention to check the update information. You can join our Discord: V9WZgWP4aZ. Or you can support us through: https://www.patreon.com/TheLandOfSika.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
		InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void TestTickEvent(float dt)
	{
		bool flag = GameStateManager.Current.ActiveState is MapState;
	}

	private void onLoadFinished()
	{
	}

	private void currentSettlementProgress()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected O, but got Unknown
		if (GameSelfSettlementData.instance == null || GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime <= 0)
		{
			return;
		}
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime--;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime <= 0)
		{
			TextObject val = new TextObject("{=strSikaSettlementProgress001}Your settlement's current project:", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strSikaSettlementProgress002}Your settlement's building has completed!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val)?.ToString() + GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName + (object)val2), Colors.Green));
			string text = ((object)new TextObject("{=strTheLandOfSikaUI1211}Farmland", (Dictionary<string, object>)null)).ToString();
			string text2 = ((object)new TextObject("{=strTheLandOfSikaUI1212}LoggingYard", (Dictionary<string, object>)null)).ToString();
			string text3 = ((object)new TextObject("{=strTheLandOfSikaUI1213}Quarry", (Dictionary<string, object>)null)).ToString();
			string text4 = ((object)new TextObject("{=strTheLandOfSikaUI1214}MilitaryCamp", (Dictionary<string, object>)null)).ToString();
			string text5 = ((object)new TextObject("{=strTheLandOfSikaUI1215}Market", (Dictionary<string, object>)null)).ToString();
			string text6 = ((object)new TextObject("{=strTheLandOfSikaUI1216}Clinic", (Dictionary<string, object>)null)).ToString();
			string text7 = ((object)new TextObject("{=strTheLandOfSikaUI1217}PlayerHome", (Dictionary<string, object>)null)).ToString();
			if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text)
			{
				GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel++;
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text2)
			{
				GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel++;
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text3)
			{
				GameSelfSettlementData.instance.PlayerSettlementQuarryLevel++;
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text4)
			{
				GameSelfSettlementData.instance.PlayerSettlementArmyLevel++;
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text5)
			{
				GameSelfSettlementData.instance.PlayerSettlementMarketLevel++;
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text6)
			{
				GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel++;
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName == text7)
			{
				GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel++;
			}
			GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "";
			GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
			GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = 0;
			TextObject val3 = new TextObject("{=strSikaSettlementProgress009}Nothing", (Dictionary<string, object>)null);
			GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val3).ToString();
		}
	}

	private void PlayerSettlementGainResources()
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment != null)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			if (GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel > 0)
			{
				num = GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel * 10;
				GameResourcesData.instance.PlayerFood += num;
			}
			if (GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel > 0)
			{
				num2 = GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel * 10;
				GameResourcesData.instance.PlayerTree += num2;
			}
			if (GameSelfSettlementData.instance.PlayerSettlementQuarryLevel > 0)
			{
				num3 = GameSelfSettlementData.instance.PlayerSettlementQuarryLevel * 10;
				GameResourcesData.instance.PlayerRock += num3;
			}
			if (GameSelfSettlementData.instance.PlayerSettlementVillageLevel > 0)
			{
				num4 = GameSelfSettlementData.instance.PlayerSettlementVillageLevel * 100;
				Hero mainHero = Hero.MainHero;
				mainHero.Gold += num4;
			}
			if (GameSelfSettlementData.instance.PlayerSettlementMarketLevel > 0)
			{
				num5 += GameSelfSettlementData.instance.PlayerSettlementMarketLevel * 100;
				Hero mainHero2 = Hero.MainHero;
				mainHero2.Gold += num5;
			}
			TextObject val = new TextObject("{=strSikaSettlementProgress010}You settlement produced some resources and food:", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strSikaSettlementProgress011}, wood:", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strSikaSettlementProgress012}, stone:", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strSikaSettlementProgress013}. Taxes: ", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strSikaSettlementProgress014}denars. Your market earned: ", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strSikaSettlementProgress015}denars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + num + ((object)val2)?.ToString() + num2 + ((object)val3)?.ToString() + num3 + ((object)val4)?.ToString() + num4 + ((object)val5)?.ToString() + num5 + (object)val6, Colors.Green));
		}
	}

	private void petVoid()
	{
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 14)
		{
			PetMain.CreateVMLayer();
			PetMain.CreateVMLayer();
		}
	}

	private void OnMobilePartyCreated(MobileParty mobileParty)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (mobileParty == MobileParty.MainParty || mobileParty.LeaderHero == null || mobileParty.LeaderHero.Clan.Kingdom == null || (int)mobileParty.LeaderHero.Occupation != 3)
		{
			return;
		}
		float influence = mobileParty.LeaderHero.Clan.Influence;
		if (influence > 1000f)
		{
			Clan clan = mobileParty.LeaderHero.Clan;
			clan.Influence -= 50f;
			CharacterObject val = mobileParty.ActualClan.Kingdom.Culture.BasicTroop;
			while (val != null && val.UpgradeTargets != null)
			{
				val = Extensions.GetRandomElement<CharacterObject>(val.UpgradeTargets);
			}
			if (val != null)
			{
				mobileParty.AddElementToMemberRoster(val, 10, false);
			}
		}
		else if (influence > 600f)
		{
			Clan clan2 = mobileParty.LeaderHero.Clan;
			clan2.Influence -= 10f;
			CharacterObject val2 = mobileParty.ActualClan.Kingdom.Culture.BasicTroop;
			while (val2 != null && val2.UpgradeTargets != null)
			{
				val2 = Extensions.GetRandomElement<CharacterObject>(val2.UpgradeTargets);
			}
			if (val2 != null)
			{
				mobileParty.AddElementToMemberRoster(val2, 10, false);
			}
		}
	}

	private void CommonDailyEvent()
	{
		foreach (Clan item in Clan.All)
		{
			if (item.Leader != null && item.Leader.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomAseraiNegativeFeatTwo))
			{
				item.Influence -= 0.5f;
			}
			if (item.Leader != null && item.Leader.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomBattanianForestFeat))
			{
				item.Influence += 0.5f;
			}
		}
	}

	public void AddPlayerPartyMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__13_0;
		if (obj == null)
		{
			OnInitDelegate val = delegate(MenuCallbackArgs args)
			{
				GameState activeState = GameStateManager.Current.ActiveState;
				MapState val14;
				if ((val14 = (MapState)(object)((activeState is MapState) ? activeState : null)) != null)
				{
					val14.Handler.TeleportCameraToMainParty();
				}
				args.MenuContext.SetBackgroundMeshName("wait_empire_village");
			};
			_003C_003Ec._003C_003E9__13_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddGameMenu("PlayerPartyMenu", "{=strTheLandOfSika001}Camping Menu:{newline}You order your army camp here. Now you can inspect and manage your army, feed your pet or change your tatics.", (OnInitDelegate)obj, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj2 = _003C_003Ec._003C_003E9__13_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)17;
				return true;
			};
			_003C_003Ec._003C_003E9__13_1 = val2;
			obj2 = (object)val2;
		}
		object obj3 = _003C_003Ec._003C_003E9__13_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				SelfSettlementMissionMethod.OpenSikaCampMission("sika_camp_scene");
			};
			_003C_003Ec._003C_003E9__13_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddGameMenuOption("PlayerPartyMenu", "PlayerPartyMenu_option0", "{=strTheLandOfSikaMenu1001}Inspect troops", (OnConditionDelegate)obj2, (OnConsequenceDelegate)obj3, false, 0, false);
		object obj4 = _003C_003Ec._003C_003E9__13_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)18;
				bool flag = false;
				if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 14)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__13_3 = val4;
			obj4 = (object)val4;
		}
		object obj5 = _003C_003Ec._003C_003E9__13_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				PetMain.CreateVMLayer();
			};
			_003C_003Ec._003C_003E9__13_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddGameMenuOption("PlayerPartyMenu", "PlayerPartyMenu_option1", "{=strTheLandOfSika002}Pet Managment", (OnConditionDelegate)obj4, (OnConsequenceDelegate)obj5, false, 1, false);
		object obj6 = _003C_003Ec._003C_003E9__13_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)23;
				return true;
			};
			_003C_003Ec._003C_003E9__13_5 = val6;
			obj6 = (object)val6;
		}
		object obj7 = _003C_003Ec._003C_003E9__13_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Expected O, but got Unknown
				TextObject val14 = new TextObject("{=strSikaInformationMessage060}Still developing!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val14).ToString())));
			};
			_003C_003Ec._003C_003E9__13_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddGameMenuOption("PlayerPartyMenu", "PlayerPartyMenu_option3", "{=strTheLandOfSikaMenu1002}Train troops", (OnConditionDelegate)obj6, (OnConsequenceDelegate)obj7, false, 3, false);
		object obj8 = _003C_003Ec._003C_003E9__13_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)5;
				bool flag = false;
				if (QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 1)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__13_7 = val8;
			obj8 = (object)val8;
		}
		object obj9 = _003C_003Ec._003C_003E9__13_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				ToolCreationScreen.CreateVMLayer();
			};
			_003C_003Ec._003C_003E9__13_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddGameMenuOption("PlayerPartyMenu", "PlayerPartyMenu_option4", "{=strTheLandOfSikaMenu1003}Resources and Tools", (OnConditionDelegate)obj8, (OnConsequenceDelegate)obj9, false, 4, false);
		object obj10 = _003C_003Ec._003C_003E9__13_9;
		if (obj10 == null)
		{
			OnConditionDelegate val10 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)18;
				return true;
			};
			_003C_003Ec._003C_003E9__13_9 = val10;
			obj10 = (object)val10;
		}
		object obj11 = _003C_003Ec._003C_003E9__13_10;
		if (obj11 == null)
		{
			OnConsequenceDelegate val11 = delegate
			{
				GameMenu.SwitchToMenu("PlayerSettingMenu");
			};
			_003C_003Ec._003C_003E9__13_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddGameMenuOption("PlayerPartyMenu", "PlayerPartyMenu_option9", "{=strTheLandOfSikaMenu1004}Game Settings", (OnConditionDelegate)obj10, (OnConsequenceDelegate)obj11, false, 9, false);
		object obj12 = _003C_003Ec._003C_003E9__13_11;
		if (obj12 == null)
		{
			OnConditionDelegate val12 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__13_11 = val12;
			obj12 = (object)val12;
		}
		object obj13 = _003C_003Ec._003C_003E9__13_12;
		if (obj13 == null)
		{
			OnConsequenceDelegate val13 = delegate
			{
				PlayerEncounter.Finish(true);
			};
			_003C_003Ec._003C_003E9__13_12 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddGameMenuOption("PlayerPartyMenu", "PlayerPartyMenu_option10", "{=strTheLandOfSika010}Leave", (OnConditionDelegate)obj12, (OnConsequenceDelegate)obj13, true, 10, false);
	}

	public void AddPlayerSettingMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__14_0;
		if (obj == null)
		{
			OnInitDelegate val = delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("wait_empire_village");
			};
			_003C_003Ec._003C_003E9__14_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddGameMenu("PlayerSettingMenu", "{=strTheLandOfSikaMenu1005}Game Options", (OnInitDelegate)obj, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj2 = _003C_003Ec._003C_003E9__14_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)17;
				return true;
			};
			_003C_003Ec._003C_003E9__14_1 = val2;
			obj2 = (object)val2;
		}
		object obj3 = _003C_003Ec._003C_003E9__14_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Expected O, but got Unknown
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Expected O, but got Unknown
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Expected O, but got Unknown
				TextObject val10 = new TextObject("{=strSikaInformationMessage064}Off", (Dictionary<string, object>)null);
				TextObject val11 = new TextObject("{=strSikaInformationMessage065}On", (Dictionary<string, object>)null);
				string text;
				if (CustomGameSetting.customGameSetting.IsTorch)
				{
					CustomGameSetting.customGameSetting.IsTorch = false;
					text = ((object)val10).ToString();
				}
				else
				{
					CustomGameSetting.customGameSetting.IsTorch = true;
					text = ((object)val11).ToString();
				}
				TextObject val12 = new TextObject("{=strSikaInformationMessage061}Current torch state", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString() + text)));
			};
			_003C_003Ec._003C_003E9__14_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddGameMenuOption("PlayerSettingMenu", "PlayerSettingMenu_option0", "{=strTheLandOfSikaMenu1006}Torch on/off", (OnConditionDelegate)obj2, (OnConsequenceDelegate)obj3, false, 0, false);
		object obj4 = _003C_003Ec._003C_003E9__14_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)17;
				return true;
			};
			_003C_003Ec._003C_003E9__14_3 = val4;
			obj4 = (object)val4;
		}
		object obj5 = _003C_003Ec._003C_003E9__14_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Expected O, but got Unknown
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Expected O, but got Unknown
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Expected O, but got Unknown
				TextObject val10 = new TextObject("{=strSikaInformationMessage064}Off", (Dictionary<string, object>)null);
				TextObject val11 = new TextObject("{=strSikaInformationMessage065}On", (Dictionary<string, object>)null);
				string text;
				if (CustomGameSetting.customGameSetting.IsFlag)
				{
					CustomGameSetting.customGameSetting.IsFlag = false;
					text = ((object)val10).ToString();
				}
				else
				{
					CustomGameSetting.customGameSetting.IsFlag = true;
					text = ((object)val11).ToString();
				}
				TextObject val12 = new TextObject("{=strSikaInformationMessage062}Current flag state", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString() + text)));
			};
			_003C_003Ec._003C_003E9__14_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddGameMenuOption("PlayerSettingMenu", "PlayerSettingMenu_option1", "{=strTheLandOfSikaMenu1007}Flag on/off", (OnConditionDelegate)obj4, (OnConsequenceDelegate)obj5, false, 1, false);
		object obj6 = _003C_003Ec._003C_003E9__14_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)17;
				return true;
			};
			_003C_003Ec._003C_003E9__14_5 = val6;
			obj6 = (object)val6;
		}
		object obj7 = _003C_003Ec._003C_003E9__14_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Expected O, but got Unknown
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Expected O, but got Unknown
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Expected O, but got Unknown
				TextObject val10 = new TextObject("{=strSikaInformationMessage064}Off", (Dictionary<string, object>)null);
				TextObject val11 = new TextObject("{=strSikaInformationMessage065}On", (Dictionary<string, object>)null);
				string text;
				if (CustomGameSetting.customGameSetting.IsFireArrow)
				{
					CustomGameSetting.customGameSetting.IsFireArrow = false;
					text = ((object)val10).ToString();
				}
				else
				{
					CustomGameSetting.customGameSetting.IsFireArrow = true;
					text = ((object)val11).ToString();
				}
				TextObject val12 = new TextObject("{=strSikaInformationMessage063}Current fireArrow state", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString() + text)));
			};
			_003C_003Ec._003C_003E9__14_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddGameMenuOption("PlayerSettingMenu", "PlayerSettingMenu_option2", "{=strTheLandOfSikaMenu1008}FireArrow on/off", (OnConditionDelegate)obj6, (OnConsequenceDelegate)obj7, false, 2, false);
		object obj8 = _003C_003Ec._003C_003E9__14_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__14_7 = val8;
			obj8 = (object)val8;
		}
		object obj9 = _003C_003Ec._003C_003E9__14_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				GameMenu.SwitchToMenu("PlayerPartyMenu");
			};
			_003C_003Ec._003C_003E9__14_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddGameMenuOption("PlayerSettingMenu", "PlayerSettingMenu_option10", "{=strTheLandOfSikaMenu1009}Back to Camp", (OnConditionDelegate)obj8, (OnConsequenceDelegate)obj9, false, 4, false);
	}
}
