using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BaseOverhaul.GameData;
using Helpers;
using QuestSystem.QuestManager;
using SettlementSelfBuild.Utils;
using StoryCamera.NewCreateMyWarband.Screens;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Overlay;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;
using TheLandOfSika.CustomGauntletUI;

namespace TheLandOfSika.Behaviors;

public class SettlementMenuBehavior : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConditionDelegate _003C_003E9__4_0;

		public static OnConsequenceDelegate _003C_003E9__4_1;

		public static OnConditionDelegate _003C_003E9__4_2;

		public static OnConsequenceDelegate _003C_003E9__4_3;

		public static OnConditionDelegate _003C_003E9__5_0;

		public static OnConsequenceDelegate _003C_003E9__5_1;

		public static OnConditionDelegate _003C_003E9__5_2;

		public static OnConsequenceDelegate _003C_003E9__5_3;

		public static OnConditionDelegate _003C_003E9__5_4;

		public static OnConsequenceDelegate _003C_003E9__5_5;

		public static OnConditionDelegate _003C_003E9__5_6;

		public static OnConsequenceDelegate _003C_003E9__5_7;

		public static OnConditionDelegate _003C_003E9__5_8;

		public static OnConsequenceDelegate _003C_003E9__5_9;

		public static OnConditionDelegate _003C_003E9__5_10;

		public static OnConsequenceDelegate _003C_003E9__5_11;

		public static OnConditionDelegate _003C_003E9__5_12;

		public static OnConsequenceDelegate _003C_003E9__5_13;

		public static OnConditionDelegate _003C_003E9__5_14;

		public static OnConsequenceDelegate _003C_003E9__5_15;

		public static OnConditionDelegate _003C_003E9__5_16;

		public static OnConsequenceDelegate _003C_003E9__5_17;

		public static OnConditionDelegate _003C_003E9__5_18;

		public static OnConsequenceDelegate _003C_003E9__5_19;

		public static OnConditionDelegate _003C_003E9__5_20;

		public static OnConsequenceDelegate _003C_003E9__5_21;

		public static OnConditionDelegate _003C_003E9__5_22;

		public static OnConsequenceDelegate _003C_003E9__5_23;

		public static OnConditionDelegate _003C_003E9__5_24;

		public static OnConsequenceDelegate _003C_003E9__5_25;

		public static OnTickDelegate _003C_003E9__5_26;

		public static OnConditionDelegate _003C_003E9__10_0;

		public static OnConsequenceDelegate _003C_003E9__10_1;

		public static OnConditionDelegate _003C_003E9__10_2;

		public static OnConsequenceDelegate _003C_003E9__10_3;

		public static OnConditionDelegate _003C_003E9__11_0;

		public static OnConsequenceDelegate _003C_003E9__11_1;

		public static OnConditionDelegate _003C_003E9__11_2;

		public static OnConsequenceDelegate _003C_003E9__11_3;

		public static OnInitDelegate _003C_003E9__12_0;

		public static OnConditionDelegate _003C_003E9__12_1;

		public static OnConditionDelegate _003C_003E9__12_3;

		public static OnConsequenceDelegate _003C_003E9__12_4;

		internal bool _003CAddSikaPreSettlementMenu_003Eb__4_0(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			return MenuHelper.SetOptionProperties(args, true, false, (TextObject)null);
		}

		internal void _003CAddSikaPreSettlementMenu_003Eb__4_1(MenuCallbackArgs x)
		{
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_resource"), (Location)null, (CharacterObject)null, (string)null);
		}

		internal bool _003CAddSikaPreSettlementMenu_003Eb__4_2(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddSikaPreSettlementMenu_003Eb__4_3(MenuCallbackArgs x)
		{
			PlayerEncounter.LeaveSettlement();
			PlayerEncounter.Finish(true);
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_0(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			return MenuHelper.SetOptionProperties(args, true, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_1(MenuCallbackArgs x)
		{
			CharacterObject val = CharacterObject.Find("story_sika_leader");
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_center"), (Location)null, (CharacterObject)null, (string)null);
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_2(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			bool flag = false;
			if (QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState > 0)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_3(MenuCallbackArgs x)
		{
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_lordshall"), (Location)null, (CharacterObject)null, (string)null);
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_4(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			bool flag = false;
			if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 8)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_5(MenuCallbackArgs x)
		{
			if (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel < 10)
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_house"), (Location)null, (CharacterObject)null, (string)null);
			}
			else if (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel > 9)
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_updatedhouse"), (Location)null, (CharacterObject)null, (string)null);
			}
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_6(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			args.optionLeaveType = (LeaveType)18;
			return MenuHelper.SetOptionProperties(args, false, false, new TextObject("dsa", (Dictionary<string, object>)null));
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_7(MenuCallbackArgs x)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			InformationManager.DisplayMessage(new InformationMessage(string.Format("{=strSettlementSelf012}Town Construction")));
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_8(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)14;
			bool flag = false;
			if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 8)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_9(MenuCallbackArgs x)
		{
			InventoryManager.OpenScreenAsStash(PlayerSettlementstashRoster);
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_10(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)14;
			bool flag = false;
			if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 12)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_11(MenuCallbackArgs x)
		{
			InventoryManager.ActivateTradeWithCurrentSettlement();
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_12(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)18;
			bool flag = false;
			if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 12)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_13(MenuCallbackArgs x)
		{
			PartyScreenManager.OpenScreenAsManageTroops(GameSelfSettlementData.instance.playerSettlementMobileParty);
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_14(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)13;
			bool flag = false;
			if (QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState > 2)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_15(MenuCallbackArgs args)
		{
			ScreenManager.PushScreen(ViewCreatorManager.CreateScreenView<CreateMyWarbandBaseScreen>());
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_16(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			bool flag = true;
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_17(MenuCallbackArgs x)
		{
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_after_resource"), (Location)null, (CharacterObject)null, (string)null);
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_18(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)2;
			bool flag = false;
			if (QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 4)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_19(MenuCallbackArgs x)
		{
			ScreenManager.PushScreen((ScreenBase)(object)new SikaSettlementScreen());
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_20(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)2;
			bool flag = false;
			if (GameSelfSettlementData.instance != null && GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel > 0)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_21(MenuCallbackArgs x)
		{
			GameMenu.SwitchToMenu("player_settlement_medicalcentermenu");
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_22(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)15;
			bool flag = true;
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_23(MenuCallbackArgs x)
		{
			GameMenu.SwitchToMenu("selfsettlement_wait_menus");
		}

		internal bool _003CAddSikaSettlementMenu_003Eb__5_24(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_25(MenuCallbackArgs x)
		{
			PlayerEncounter.LeaveSettlement();
			PlayerEncounter.Finish(true);
			GameMenu.ExitToLast();
		}

		internal void _003CAddSikaSettlementMenu_003Eb__5_26(MenuCallbackArgs args, CampaignTime dt)
		{
		}

		internal bool _003CAddElfSikaSettlementMenu_003Eb__10_0(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			bool flag = false;
			if (QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState > 4)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddElfSikaSettlementMenu_003Eb__10_1(MenuCallbackArgs x)
		{
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_elf_village"), (Location)null, (CharacterObject)null, (string)null);
		}

		internal bool _003CAddElfSikaSettlementMenu_003Eb__10_2(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddElfSikaSettlementMenu_003Eb__10_3(MenuCallbackArgs x)
		{
			PlayerEncounter.LeaveSettlement();
			PlayerEncounter.Finish(true);
		}

		internal bool _003CAddWitchSikaSettlementMenu_003Eb__11_0(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			bool flag = false;
			if (QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState > 1)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddWitchSikaSettlementMenu_003Eb__11_1(MenuCallbackArgs x)
		{
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_witch_house"), (Location)null, (CharacterObject)null, (string)null);
		}

		internal bool _003CAddWitchSikaSettlementMenu_003Eb__11_2(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal void _003CAddWitchSikaSettlementMenu_003Eb__11_3(MenuCallbackArgs x)
		{
			PlayerEncounter.LeaveSettlement();
			PlayerEncounter.Finish(true);
		}

		internal void _003CAddSikaSettlementMedicalCenterMenu_003Eb__12_0(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("wait_empire_village");
		}

		internal bool _003CAddSikaSettlementMedicalCenterMenu_003Eb__12_1(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)17;
			return true;
		}

		internal bool _003CAddSikaSettlementMedicalCenterMenu_003Eb__12_3(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)17;
			return true;
		}

		internal void _003CAddSikaSettlementMedicalCenterMenu_003Eb__12_4(MenuCallbackArgs x)
		{
			GameMenu.SwitchToMenu("Sika_settlement_menu");
		}
	}

	public static ItemRoster PlayerSettlementstashRoster = new ItemRoster();

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<ItemRoster>("_PlayerSettlementstashRoster", ref PlayerSettlementstashRoster);
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		AddSikaPreSettlementMenu(campaignGameStarter);
		AddSikaSettlementMenu(campaignGameStarter);
		AddSikaSettlementMedicalCenterMenu(campaignGameStarter);
		AddElfSikaSettlementMenu(campaignGameStarter);
		AddWitchSikaSettlementMenu(campaignGameStarter);
	}

	private void AddSikaPreSettlementMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		campaignGameStarter.AddGameMenu("Sika_presettlement_menu", "{=strPreSettlementSelf000}You have started the construction of your own settlement. Maybe you can help your workers gather some resource.", new OnInitDelegate(InitPlayerSettlementFunction), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj = _003C_003Ec._003C_003E9__4_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				return MenuHelper.SetOptionProperties(args, true, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__4_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__4_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_resource"), (Location)null, (CharacterObject)null, (string)null);
			};
			_003C_003Ec._003C_003E9__4_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("Sika_presettlement_menu", "presettlement_menu_option00", "{=strPreSettlementSelf001}Go to the wildland nearby", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, -1, false);
		object obj3 = _003C_003Ec._003C_003E9__4_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__4_2 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__4_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
			};
			_003C_003Ec._003C_003E9__4_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("Sika_presettlement_menu", "presettlement_menu_option10", "{=strPreSettlementSelf002}Leave", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, true, 10, false);
	}

	private void AddSikaSettlementMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected O, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected O, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected O, but got Unknown
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected O, but got Unknown
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected O, but got Unknown
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected O, but got Unknown
		//IL_04e1: Expected O, but got Unknown
		//IL_04e1: Expected O, but got Unknown
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Expected O, but got Unknown
		//IL_0512: Expected O, but got Unknown
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected O, but got Unknown
		campaignGameStarter.AddGameMenu("Sika_settlement_menu", "{=strSettlementSelf000}You arrived your own settlement, there are nothing in this settlement, you should start building this place!", new OnInitDelegate(InitPlayerSettlementFunction), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj = _003C_003Ec._003C_003E9__5_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				return MenuHelper.SetOptionProperties(args, true, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__5_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				CharacterObject val30 = CharacterObject.Find("story_sika_leader");
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_center"), (Location)null, (CharacterObject)null, (string)null);
			};
			_003C_003Ec._003C_003E9__5_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option000", "{=strSettlementSelf001}Enter Settlement Center", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, 0, false);
		object obj3 = _003C_003Ec._003C_003E9__5_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				bool flag = false;
				if (QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState > 0)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_2 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__5_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_lordshall"), (Location)null, (CharacterObject)null, (string)null);
			};
			_003C_003Ec._003C_003E9__5_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option001", "{=strSettlementSelf011}Lord Hall", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, false, 1, false);
		object obj5 = _003C_003Ec._003C_003E9__5_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				bool flag = false;
				if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 8)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_4 = val5;
			obj5 = (object)val5;
		}
		object obj6 = _003C_003Ec._003C_003E9__5_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				if (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel < 10)
				{
					PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_house"), (Location)null, (CharacterObject)null, (string)null);
				}
				else if (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel > 9)
				{
					PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("player_settlement_updatedhouse"), (Location)null, (CharacterObject)null, (string)null);
				}
			};
			_003C_003Ec._003C_003E9__5_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option002", "{=strSettlementSelf007}Enter Your Home", (OnConditionDelegate)obj5, (OnConsequenceDelegate)obj6, false, 2, false);
		object obj7 = _003C_003Ec._003C_003E9__5_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Expected O, but got Unknown
				args.optionLeaveType = (LeaveType)18;
				return MenuHelper.SetOptionProperties(args, false, false, new TextObject("dsa", (Dictionary<string, object>)null));
			};
			_003C_003Ec._003C_003E9__5_6 = val7;
			obj7 = (object)val7;
		}
		object obj8 = _003C_003Ec._003C_003E9__5_7;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected O, but got Unknown
				InformationManager.DisplayMessage(new InformationMessage(string.Format("{=strSettlementSelf012}Town Construction")));
			};
			_003C_003Ec._003C_003E9__5_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option003", "{=strSettlementSelf002}Settlement Building", (OnConditionDelegate)obj7, (OnConsequenceDelegate)obj8, false, 3, false);
		object obj9 = _003C_003Ec._003C_003E9__5_8;
		if (obj9 == null)
		{
			OnConditionDelegate val9 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)14;
				bool flag = false;
				if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 8)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_8 = val9;
			obj9 = (object)val9;
		}
		object obj10 = _003C_003Ec._003C_003E9__5_9;
		if (obj10 == null)
		{
			OnConsequenceDelegate val10 = delegate
			{
				InventoryManager.OpenScreenAsStash(PlayerSettlementstashRoster);
			};
			_003C_003Ec._003C_003E9__5_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option004", "{=strSettlementSelf003}Player's Storage", (OnConditionDelegate)obj9, (OnConsequenceDelegate)obj10, false, 4, false);
		object obj11 = _003C_003Ec._003C_003E9__5_10;
		if (obj11 == null)
		{
			OnConditionDelegate val11 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)14;
				bool flag = false;
				if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 12)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_10 = val11;
			obj11 = (object)val11;
		}
		object obj12 = _003C_003Ec._003C_003E9__5_11;
		if (obj12 == null)
		{
			OnConsequenceDelegate val12 = delegate
			{
				InventoryManager.ActivateTradeWithCurrentSettlement();
			};
			_003C_003Ec._003C_003E9__5_11 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option005", "{=strSettlementSelf006}Trade", (OnConditionDelegate)obj11, (OnConsequenceDelegate)obj12, false, 5, false);
		object obj13 = _003C_003Ec._003C_003E9__5_12;
		if (obj13 == null)
		{
			OnConditionDelegate val13 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)18;
				bool flag = false;
				if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 12)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_12 = val13;
			obj13 = (object)val13;
		}
		object obj14 = _003C_003Ec._003C_003E9__5_13;
		if (obj14 == null)
		{
			OnConsequenceDelegate val14 = delegate
			{
				PartyScreenManager.OpenScreenAsManageTroops(GameSelfSettlementData.instance.playerSettlementMobileParty);
			};
			_003C_003Ec._003C_003E9__5_13 = val14;
			obj14 = (object)val14;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option006", "{=strSettlementSelf013}Manage Garrsion", (OnConditionDelegate)obj13, (OnConsequenceDelegate)obj14, false, 6, false);
		object obj15 = _003C_003Ec._003C_003E9__5_14;
		if (obj15 == null)
		{
			OnConditionDelegate val15 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)13;
				bool flag = false;
				if (QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState > 2)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_14 = val15;
			obj15 = (object)val15;
		}
		object obj16 = _003C_003Ec._003C_003E9__5_15;
		if (obj16 == null)
		{
			OnConsequenceDelegate val16 = delegate
			{
				ScreenManager.PushScreen(ViewCreatorManager.CreateScreenView<CreateMyWarbandBaseScreen>());
			};
			_003C_003Ec._003C_003E9__5_15 = val16;
			obj16 = (object)val16;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option007", "{=strSettlementSelf014}Custom Troop", (OnConditionDelegate)obj15, (OnConsequenceDelegate)obj16, false, 7, false);
		object obj17 = _003C_003Ec._003C_003E9__5_16;
		if (obj17 == null)
		{
			OnConditionDelegate val17 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				bool flag = true;
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_16 = val17;
			obj17 = (object)val17;
		}
		object obj18 = _003C_003Ec._003C_003E9__5_17;
		if (obj18 == null)
		{
			OnConsequenceDelegate val18 = delegate
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_after_resource"), (Location)null, (CharacterObject)null, (string)null);
			};
			_003C_003Ec._003C_003E9__5_17 = val18;
			obj18 = (object)val18;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option008", "{=strSettlementSelf015}Resource Deposit", (OnConditionDelegate)obj17, (OnConsequenceDelegate)obj18, false, 8, false);
		object obj19 = _003C_003Ec._003C_003E9__5_18;
		if (obj19 == null)
		{
			OnConditionDelegate val19 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)2;
				bool flag = false;
				if (QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 4)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_18 = val19;
			obj19 = (object)val19;
		}
		object obj20 = _003C_003Ec._003C_003E9__5_19;
		if (obj20 == null)
		{
			OnConsequenceDelegate val20 = delegate
			{
				ScreenManager.PushScreen((ScreenBase)(object)new SikaSettlementScreen());
			};
			_003C_003Ec._003C_003E9__5_19 = val20;
			obj20 = (object)val20;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option009", "{=strSettlementSelf016}Settlement Construction", (OnConditionDelegate)obj19, (OnConsequenceDelegate)obj20, false, 9, false);
		object obj21 = _003C_003Ec._003C_003E9__5_20;
		if (obj21 == null)
		{
			OnConditionDelegate val21 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)2;
				bool flag = false;
				if (GameSelfSettlementData.instance != null && GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel > 0)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_20 = val21;
			obj21 = (object)val21;
		}
		object obj22 = _003C_003Ec._003C_003E9__5_21;
		if (obj22 == null)
		{
			OnConsequenceDelegate val22 = delegate
			{
				GameMenu.SwitchToMenu("player_settlement_medicalcentermenu");
			};
			_003C_003Ec._003C_003E9__5_21 = val22;
			obj22 = (object)val22;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option010", "{=strSettlementSelf017}Hospital", (OnConditionDelegate)obj21, (OnConsequenceDelegate)obj22, false, 10, false);
		object obj23 = _003C_003Ec._003C_003E9__5_22;
		if (obj23 == null)
		{
			OnConditionDelegate val23 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)15;
				bool flag = true;
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__5_22 = val23;
			obj23 = (object)val23;
		}
		object obj24 = _003C_003Ec._003C_003E9__5_23;
		if (obj24 == null)
		{
			OnConsequenceDelegate val24 = delegate
			{
				GameMenu.SwitchToMenu("selfsettlement_wait_menus");
			};
			_003C_003Ec._003C_003E9__5_23 = val24;
			obj24 = (object)val24;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option011", "{=strSettlementSelf033}Continue resting", (OnConditionDelegate)obj23, (OnConsequenceDelegate)obj24, false, 11, false);
		object obj25 = _003C_003Ec._003C_003E9__5_24;
		if (obj25 == null)
		{
			OnConditionDelegate val25 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__5_24 = val25;
			obj25 = (object)val25;
		}
		object obj26 = _003C_003Ec._003C_003E9__5_25;
		if (obj26 == null)
		{
			OnConsequenceDelegate val26 = delegate
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
				GameMenu.ExitToLast();
			};
			_003C_003Ec._003C_003E9__5_25 = val26;
			obj26 = (object)val26;
		}
		campaignGameStarter.AddGameMenuOption("Sika_settlement_menu", "player_settlment_menu_option100", "{=strSettlementSelf004}Leave", (OnConditionDelegate)obj25, (OnConsequenceDelegate)obj26, true, 100, false);
		OnInitDelegate val27 = game_menu_selfsettlement_wait_on_init;
		OnConditionDelegate val28 = game_menu_selfsettlement_wait_on_condition;
		object obj27 = _003C_003Ec._003C_003E9__5_26;
		if (obj27 == null)
		{
			OnTickDelegate val29 = delegate
			{
			};
			_003C_003Ec._003C_003E9__5_26 = val29;
			obj27 = (object)val29;
		}
		campaignGameStarter.AddWaitGameMenu("selfsettlement_wait_menus", "{=strSettlementSelf034}You are resting in your settlement...", val27, val28, (OnConsequenceDelegate)null, (OnTickDelegate)obj27, (MenuAndOptionType)3, (MenuOverlayType)0, 0f, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("selfsettlement_wait_menus", "wait_leave", "{=UqDNAZqM}Stop waiting", new OnConditionDelegate(selfsettlement_back_on_condition), (OnConsequenceDelegate)delegate(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			SwitchToMenuIfThereIsAnInterrupt(args.MenuContext.GameMenu.StringId);
		}, true, -1, false);
	}

	private void game_menu_selfsettlement_wait_on_init(MenuCallbackArgs args)
	{
		if (PlayerEncounter.Current != null)
		{
			PlayerEncounter.Current.IsPlayerWaiting = true;
		}
	}

	private static bool game_menu_selfsettlement_wait_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)15;
		MBTextManager.SetTextVariable("CURRENT_SETTLEMENT", Settlement.CurrentSettlement.EncyclopediaLinkWithName, false);
		return true;
	}

	private static bool selfsettlement_back_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)16;
		return true;
	}

	private void SwitchToMenuIfThereIsAnInterrupt(string currentMenuId)
	{
		GameMenu.SwitchToMenu("Sika_settlement_menu");
	}

	private void AddElfSikaSettlementMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		campaignGameStarter.AddGameMenu("Sika_elfsettlement_menu", "{=strElfSettlement000}You arrive a village!", new OnInitDelegate(InitPlayerSettlementFunction), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj = _003C_003Ec._003C_003E9__10_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				bool flag = false;
				if (QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState > 4)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__10_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__10_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_elf_village"), (Location)null, (CharacterObject)null, (string)null);
			};
			_003C_003Ec._003C_003E9__10_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("Sika_elfsettlement_menu", "elf_settlment_menu_option001", "{=strElfSettlement001}Enter Elin's village", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, 0, false);
		object obj3 = _003C_003Ec._003C_003E9__10_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__10_2 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__10_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
			};
			_003C_003Ec._003C_003E9__10_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("Sika_elfsettlement_menu", "elf_settlment_menu_option100", "{=strElfSettlement004}Leave", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, true, 100, false);
	}

	private void AddWitchSikaSettlementMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		campaignGameStarter.AddGameMenu("Sika_witchsettlement_menu", "{=strQuestMenu1001}You find a mysterious house inside a woods.", new OnInitDelegate(InitPlayerSettlementFunction), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj = _003C_003Ec._003C_003E9__11_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				bool flag = false;
				if (QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState > 1)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__11_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__11_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_witch_house"), (Location)null, (CharacterObject)null, (string)null);
			};
			_003C_003Ec._003C_003E9__11_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("Sika_witchsettlement_menu", "witch_settlment_menu_option001", "{=strQuestMenu1002}Enter the mysterious house", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, 0, false);
		object obj3 = _003C_003Ec._003C_003E9__11_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__11_2 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__11_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
			};
			_003C_003Ec._003C_003E9__11_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("Sika_witchsettlement_menu", "witch_settlment_menu_option100", "{=strElfSettlement004}Leave", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, true, 100, false);
	}

	private void AddSikaSettlementMedicalCenterMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__12_0;
		if (obj == null)
		{
			OnInitDelegate val = delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("wait_empire_village");
			};
			_003C_003Ec._003C_003E9__12_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddGameMenu("player_settlement_medicalcentermenu", "{=strSettlementSelf018}Hospital, you can heal here. (only affect player)", (OnInitDelegate)obj, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj2 = _003C_003Ec._003C_003E9__12_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)17;
				return true;
			};
			_003C_003Ec._003C_003E9__12_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("player_settlement_medicalcentermenu", "player_settlement_medicalcentermenu_0", "{=strSettlementSelf019}Heal", (OnConditionDelegate)obj2, (OnConsequenceDelegate)delegate
		{
			medicalCure();
		}, false, 0, false);
		object obj3 = _003C_003Ec._003C_003E9__12_3;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)17;
				return true;
			};
			_003C_003Ec._003C_003E9__12_3 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__12_4;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				GameMenu.SwitchToMenu("Sika_settlement_menu");
			};
			_003C_003Ec._003C_003E9__12_4 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("player_settlement_medicalcentermenu", "player_settlement_medicalcentermenu_1", "{=strSettlementSelf020}Exit", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, false, 1, false);
	}

	private void medicalCure()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		int num = 0;
		int num2 = GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel * 20;
		bool flag = ((BasicCharacterObject)CharacterObject.PlayerCharacter).HitPoints >= ((BasicCharacterObject)CharacterObject.PlayerCharacter).MaxHitPoints();
		bool flag2 = Hero.MainHero.Gold > 199;
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (flag)
		{
			val = new TextObject("{=strSettlementSelf021}Health Status", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strSettlementSelf022}No need to heal for now.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strSettlementSelf023}No need to heal", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strSettlementSelf023}No need to heal", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strSettlementSelf022}No need to heal for now.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (!flag2)
		{
			val = new TextObject("{=strSettlementSelf024}Lack: Dinars", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strSettlementSelf025}Not enough dinars(less than 200) to heal.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strSettlementSelf026}Cannot heal", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strSettlementSelf026}Cannot heal", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strSettlementSelf025}Not enough dinars(less than 200) to heal.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		}
		else
		{
			val = new TextObject("{=strSettlementSelf026a}Therapy", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strSettlementSelf027}You will spend 200 dinars to heal" + num2 + "{=strSettlementSelf028}HP", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strSettlementSelf029}confirm", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strSettlementSelf030}cancel", (Dictionary<string, object>)null);
			num = 1;
		}
		if (num == 1)
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)medicalCurePosAct, (Action)medicalCureNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
		else
		{
			InquiryData val8 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)medicalCureNegAct, (Action)medicalCureNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
	}

	private void medicalCurePosAct()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		int num = GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel * 20;
		CharacterObject.PlayerCharacter.HeroObject.Heal(num, false);
		TextObject val = new TextObject("{=strSettlementSelf031}You heal in the hospital, you recover ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strSettlementSelf032}HP", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + num + ((object)val2).ToString(), Colors.Green));
	}

	private void medicalCureNegAct()
	{
	}

	private void InitPlayerSettlementFunction(MenuCallbackArgs args)
	{
		Settlement val = ((Settlement.CurrentSettlement == null) ? MobileParty.MainParty.CurrentSettlement : Settlement.CurrentSettlement);
		Campaign.Current.GameMenuManager.MenuLocations.Clear();
		Campaign.Current.GameMenuManager.MenuLocations.AddRange(val.LocationComplex.GetListOfLocations());
		PlayerEncounter.EnterSettlement();
		PlayerEncounter.LocationEncounter = (LocationEncounter)(object)new SikaSettlementEncounter(val);
		GameState activeState = GameStateManager.Current.ActiveState;
		MapState val2;
		if ((val2 = (MapState)(object)((activeState is MapState) ? activeState : null)) != null)
		{
			val2.Handler.TeleportCameraToMainParty();
		}
		args.MenuContext.SetBackgroundMeshName("wait_empire_village");
	}
}
