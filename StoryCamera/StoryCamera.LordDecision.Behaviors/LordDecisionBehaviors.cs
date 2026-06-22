using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Helpers;
using StoryCamera.LordDecision.Language;
using StoryCamera.LordDecision.MyRandomEvents;
using StoryCamera.NewRandomEvents.RandomEventSetting;
using StoryCamera.UISystem.Layer;
using StoryCamera.UISystem.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.LordDecision.Behaviors;

public class LordDecisionBehaviors : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)MenuItems);
		CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener((object)this, (Action)NewFileInitialization);
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)Initialization);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)DailyTickEvents);
	}

	public void NewFileInitialization()
	{
		Globals.DailyEvents = new MyRandomEvent("DailyEvents", isPermittedOperation: true, 3, isPermanent: true, 1f, null, null, isNoRandom: false, Globals.KingsAndTerritoriesNo);
		Globals.GoHunting = new MyRandomEvent("GoHunting", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.NoGoHunting = new MyRandomEvent("NoGoHunting", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.NoMediation = new MyRandomEvent("NoMediation", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.Mediation = new MyRandomEvent("Mediation", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.NoHelp = new MyRandomEvent("NoHelp", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.Help = new MyRandomEvent("Help", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.NoProbe = new MyRandomEvent("NoProbe", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.Probe = new MyRandomEvent("Probe", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.NoManage = new MyRandomEvent("NoManage", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.Manage = new MyRandomEvent("Manage", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.NoReward = new MyRandomEvent("NoReward", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		Globals.Reward = new MyRandomEvent("Reward", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);
		SameInitialization();
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void Initialization(CampaignGameStarter campaignGameSystemStarter)
	{
		SameInitialization();
	}

	public void SameInitialization()
	{
		MyRandomEvent myRandomEvent = new MyRandomEvent("GameInTheForest", isPermittedOperation: true, 1, isPermanent: true, 1f, GameInTheForestOperatingConditions, GameInTheForestOperationHint, isNoRandom: false, GameInTheForestOperationNo, (10, 20), -0.1f);
		Globals.DailyEvents.Add(myRandomEvent);
		MyRandomEvent myRandomEvent2 = new MyRandomEvent("GoHuntingResultone", isPermittedOperation: true, 1, isPermanent: true, 0.4f, null, GoHuntingResult1);
		MyRandomEvent myRandomEvent3 = new MyRandomEvent("GoHuntingResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.4f, null, GoHuntingResult2);
		MyRandomEvent myRandomEvent4 = new MyRandomEvent("GoHuntingResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.2f, null, GoHuntingResult3);
		Globals.GoHunting.Add(myRandomEvent2, myRandomEvent3, myRandomEvent4);
		MyRandomEvent myRandomEvent5 = new MyRandomEvent("NoGoHuntingResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.2f, null, NoGoHuntingResult1);
		MyRandomEvent myRandomEvent6 = new MyRandomEvent("NoGoHuntingResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, NoGoHuntingResult2);
		MyRandomEvent myRandomEvent7 = new MyRandomEvent("NoGoHuntingResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.5f, null, NoGoHuntingResult3);
		Globals.NoGoHunting.Add(myRandomEvent5, myRandomEvent6, myRandomEvent7);
		MyRandomEvent myRandomEvent8 = new MyRandomEvent("ArmyRiot", isPermittedOperation: true, 1, isPermanent: true, 1f, ArmyRiotOperatingConditions, ArmyRiotOperationHint, isNoRandom: false, null, (10, 20), -0.1f);
		Globals.DailyEvents.Add(myRandomEvent8);
		MyRandomEvent myRandomEvent9 = new MyRandomEvent("NoMediationResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.4f, null, NoMediationResult1);
		MyRandomEvent myRandomEvent10 = new MyRandomEvent("NoMediationResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, NoMediationResult2);
		MyRandomEvent myRandomEvent11 = new MyRandomEvent("NoMediationResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, NoMediationResult3);
		Globals.NoMediation.Add(myRandomEvent9, myRandomEvent10, myRandomEvent11);
		MyRandomEvent myRandomEvent12 = new MyRandomEvent("MediationResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.4f, null, MediationResult1);
		MyRandomEvent myRandomEvent13 = new MyRandomEvent("MediationResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.2f, null, MediationResult2);
		MyRandomEvent myRandomEvent14 = new MyRandomEvent("MediationResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.4f, null, MediationResult3);
		Globals.Mediation.Add(myRandomEvent12, myRandomEvent13, myRandomEvent14);
		MyRandomEvent myRandomEvent15 = new MyRandomEvent("LonelyWanderers", isPermittedOperation: true, 1, isPermanent: true, 1f, LonelyWanderersOperatingConditions, LonelyWanderersOperationHint, isNoRandom: false, null, (10, 20), -0.1f);
		Globals.DailyEvents.Add(myRandomEvent15);
		MyRandomEvent myRandomEvent16 = new MyRandomEvent("HelpResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.5f, null, HelpResultResult1);
		MyRandomEvent myRandomEvent17 = new MyRandomEvent("HelpResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, HelpResultResult2);
		MyRandomEvent myRandomEvent18 = new MyRandomEvent("HelpResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.15f, null, HelpResultResult3);
		MyRandomEvent myRandomEvent19 = new MyRandomEvent("HelpResultFour", isPermittedOperation: true, 1, isPermanent: true, 0.05f, null, HelpResultResult4);
		Globals.Help.Add(myRandomEvent16, myRandomEvent17, myRandomEvent18, myRandomEvent19);
		MyRandomEvent myRandomEvent20 = new MyRandomEvent("NoHelpResultOne", isPermittedOperation: true, 1, isPermanent: true, 1f, null, NoHelpResultResult1);
		Globals.NoHelp.Add(myRandomEvent20);
		MyRandomEvent myRandomEvent21 = new MyRandomEvent("AbandonedCamp", isPermittedOperation: true, 1, isPermanent: true, 1f, AbandonedCampOperatingConditions, AbandonedCampOperationHint, isNoRandom: false, null, (10, 20), -0.1f);
		Globals.DailyEvents.Add(myRandomEvent21);
		MyRandomEvent myRandomEvent22 = new MyRandomEvent("HelpResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.5f, null, ProbeResultResult1);
		MyRandomEvent myRandomEvent23 = new MyRandomEvent("HelpResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, ProbeResultResult2);
		MyRandomEvent myRandomEvent24 = new MyRandomEvent("HelpResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.15f, null, ProbeResultResult3);
		MyRandomEvent myRandomEvent25 = new MyRandomEvent("HelpResultFour", isPermittedOperation: true, 1, isPermanent: true, 0.05f, null, ProbeResultResult4);
		Globals.Probe.Add(myRandomEvent22, myRandomEvent23, myRandomEvent24, myRandomEvent25);
		MyRandomEvent myRandomEvent26 = new MyRandomEvent("NoHelpResultOne", isPermittedOperation: true, 1, isPermanent: true, 1f, null, NoProbeResultResult1);
		Globals.NoProbe.Add(myRandomEvent26);
		MyRandomEvent myRandomEvent27 = new MyRandomEvent("NobleMessenger", isPermittedOperation: true, 1, isPermanent: true, 1f, NobleMessengerOperatingConditions, NobleMessengerOperationHint, isNoRandom: false, null, (10, 20), -0.1f);
		Globals.DailyEvents.Add(myRandomEvent27);
		MyRandomEvent myRandomEvent28 = new MyRandomEvent("ManageResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.4f, null, ManageResultResult1);
		MyRandomEvent myRandomEvent29 = new MyRandomEvent("ManageResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, ManageResultResult2);
		MyRandomEvent myRandomEvent30 = new MyRandomEvent("ManageResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.2f, null, ManageResultResult3);
		MyRandomEvent myRandomEvent31 = new MyRandomEvent("ManageResultFour", isPermittedOperation: true, 1, isPermanent: true, 0.1f, null, ManageResultResult4);
		Globals.Manage.Add(myRandomEvent28, myRandomEvent29, myRandomEvent30, myRandomEvent31);
		MyRandomEvent myRandomEvent32 = new MyRandomEvent("NoManageResultOne", isPermittedOperation: true, 1, isPermanent: true, 1f, null, NoManageResultResult1);
		Globals.NoManage.Add(myRandomEvent32);
		MyRandomEvent myRandomEvent33 = new MyRandomEvent("Bard", isPermittedOperation: true, 1, isPermanent: true, 1f, BardOperatingConditions, BardOperationHint, isNoRandom: false, null, (10, 20), -0.1f);
		Globals.DailyEvents.Add(myRandomEvent33);
		MyRandomEvent myRandomEvent34 = new MyRandomEvent("RewardResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.5f, null, RewardResultResult1);
		MyRandomEvent myRandomEvent35 = new MyRandomEvent("RewardResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.3f, null, RewardResultResult2);
		MyRandomEvent myRandomEvent36 = new MyRandomEvent("RewardResultThree", isPermittedOperation: true, 1, isPermanent: true, 0.15f, null, RewardResultResult3);
		MyRandomEvent myRandomEvent37 = new MyRandomEvent("RewardResultFour", isPermittedOperation: true, 1, isPermanent: true, 0.05f, null, RewardResultResult4);
		Globals.Reward.Add(myRandomEvent34, myRandomEvent35, myRandomEvent36, myRandomEvent37);
		MyRandomEvent myRandomEvent38 = new MyRandomEvent("NoRewardResultOne", isPermittedOperation: true, 1, isPermanent: true, 0.8f, null, NoRewardResultResult1);
		MyRandomEvent myRandomEvent39 = new MyRandomEvent("NoRewardResultTwo", isPermittedOperation: true, 1, isPermanent: true, 0.2f, null, NoRewardResultResult2);
		Globals.NoReward.Add(myRandomEvent38, myRandomEvent39);
	}

	public bool GameInTheForestOperatingConditions()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace);
		if ((int)faceTerrainType == 10 && !Hero.MainHero.IsPrisoner)
		{
			return true;
		}
		return false;
	}

	public void GameInTheForestOperationHint()
	{
		EventView eventView = new EventView();
		eventView.SetVenue(((object)GlobalText.GameInTheForestVenue).ToString()).SetTitle(((object)GlobalText.Title).ToString()).SetEventTitle(((object)GlobalText.GameInTheForestEventTitle).ToString())
			.SetEventDescribe(((object)GlobalText.GameInTheForestEventDescribe).ToString())
			.SetCriticalityText(((object)GlobalText.CriticalityText).ToString())
			.SetCriticality(1)
			.AddButtonEvent(Globals.GoHunting, ((object)GlobalText.GameInTheForestButtonEventOne).ToString())
			.AddButtonEvent(Globals.NoGoHunting, ((object)GlobalText.GameInTheForestButtonEventTwo).ToString());
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaEventManager(eventView), false);
	}

	public void GameInTheForestOperationNo()
	{
	}

	private static int GetRandomSeed()
	{
		byte[] array = new byte[4];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		return BitConverter.ToInt32(array, 0);
	}

	public void GoHuntingResult1()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		MobileParty.MainParty.ItemRoster.AddToCounts(MBObjectManager.Instance.GetObject<ItemObject>("meat"), 30);
		TextObject val = new TextObject("{=strRandomEvents1001}Get 30:", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(new TextObject(((object)val).ToString() + (object)MBObjectManager.Instance.GetObject<ItemObject>("meat").Name, (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void GoHuntingResult2()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		List<int> list = new List<int>();
		for (int i = 0; i < MobileParty.MainParty.MemberRoster.GetTroopRoster().Count; i++)
		{
			if (!((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character).IsHero && MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character != CharacterObject.PlayerCharacter)
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			int randomElement = Extensions.GetRandomElement<int>((IReadOnlyList<int>)list);
			TextObject val = new TextObject("{=strRandomEvents1002}is injured while hunting.", (Dictionary<string, object>)null);
			MBInformationManager.AddQuickInformation(new TextObject(((object)((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[randomElement].Character).Name)?.ToString() + ((object)val).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(randomElement, 0, 1, 0, true);
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1003}Your men got nothing...", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void GoHuntingResult3()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		List<int> list = new List<int>();
		for (int i = 0; i < MobileParty.MainParty.MemberRoster.GetTroopRoster().Count; i++)
		{
			if (!((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character).IsHero && MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character != CharacterObject.PlayerCharacter)
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			int randomElement = Extensions.GetRandomElement<int>((IReadOnlyList<int>)list);
			MBInformationManager.AddQuickInformation(new TextObject(((object)((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[randomElement].Character).Name)?.ToString() + "{=strRandomEvents1004} died while hunting.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(randomElement, -1, 0, 0, true);
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1003}Your man get nothing...", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void NoGoHuntingResult1()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		ItemRosterElement val;
		EquipmentElement equipmentElement;
		for (int i = 0; i < MobileParty.MainParty.ItemRoster.Count; i++)
		{
			val = MobileParty.MainParty.ItemRoster[i];
			equipmentElement = ((ItemRosterElement)(ref val)).EquipmentElement;
			if (((EquipmentElement)(ref equipmentElement)).Item.IsFood)
			{
				val = MobileParty.MainParty.ItemRoster[i];
				if (((ItemRosterElement)(ref val)).Amount >= 2)
				{
					list.Add(i);
				}
			}
		}
		if (list.Count > 0)
		{
			int randomElement = Extensions.GetRandomElement<int>((IReadOnlyList<int>)list);
			val = MobileParty.MainParty.ItemRoster[randomElement];
			equipmentElement = ((ItemRosterElement)(ref val)).EquipmentElement;
			MBInformationManager.AddQuickInformation(new TextObject(((object)((EquipmentElement)(ref equipmentElement)).Item.Name)?.ToString() + "{=strRandomEvents1005}:reduce 2", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
			ItemRoster itemRoster = MobileParty.MainParty.ItemRoster;
			val = MobileParty.MainParty.ItemRoster[randomElement];
			itemRoster.AddToCounts(((ItemRosterElement)(ref val)).EquipmentElement, -2);
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void NoGoHuntingResult2()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		MobileParty mainParty = MobileParty.MainParty;
		mainParty.RecentEventsMorale += -5f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1007}Decrease 5 morale.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void NoGoHuntingResult3()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public bool ArmyRiotOperatingConditions()
	{
		if (MobileParty.MainParty.MemberRoster.TotalManCount > 50 && !Hero.MainHero.IsPrisoner)
		{
			return true;
		}
		return false;
	}

	public void ArmyRiotOperationHint()
	{
		EventView eventView = new EventView();
		eventView.SetVenue(((object)GlobalText.ArmyRiotVenue).ToString()).SetTitle(((object)GlobalText.Title).ToString()).SetEventTitle(((object)GlobalText.ArmyRiotEventTitle).ToString())
			.SetEventDescribe(((object)GlobalText.ArmyRiotEventDescribe).ToString())
			.SetCriticalityText(((object)GlobalText.CriticalityText).ToString())
			.SetCriticality(1)
			.AddButtonEvent(Globals.NoMediation, ((object)GlobalText.ArmyRiotButtonEventOne).ToString())
			.AddButtonEvent(Globals.Mediation, ((object)GlobalText.ArmyRiotButtonEventTwo).ToString());
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaEventManager(eventView), false);
	}

	public void NoMediationResult1()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		List<int> list = new List<int>();
		for (int i = 0; i < MobileParty.MainParty.MemberRoster.GetTroopRoster().Count; i++)
		{
			if (!((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character).IsHero)
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(Extensions.GetRandomElement<int>((IReadOnlyList<int>)list), 0, 1, 0, true);
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1017}Some solders got wounded in the argument.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void NoMediationResult2()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		List<int> list = new List<int>();
		for (int i = 0; i < MobileParty.MainParty.MemberRoster.GetTroopRoster().Count; i++)
		{
			if (!((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character).IsHero)
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(Extensions.GetRandomElement<int>((IReadOnlyList<int>)list), -1, 0, 0, true);
			MobileParty.MainParty.MemberRoster.WoundNumberOfTroopsRandomly(1);
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1018}Some solders died and some got wounded in the argument.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void NoMediationResult3()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		for (int i = 0; i < MobileParty.MainParty.MemberRoster.GetTroopRoster().Count; i++)
		{
			if (!((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character).IsHero && MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character.UpgradeTargets != null && MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character.UpgradeTargets.Count() > 0)
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			int randomElement = Extensions.GetRandomElement<int>((IReadOnlyList<int>)list);
			MobileParty.MainParty.MemberRoster.AddToCounts(Extensions.GetRandomElement<CharacterObject>((IReadOnlyList<CharacterObject>)MobileParty.MainParty.MemberRoster.GetTroopRoster()[randomElement].Character.UpgradeTargets.ToList()), 1, false, 0, 0, true, -1);
			MobileParty.MainParty.MemberRoster.RemoveTroop(MobileParty.MainParty.MemberRoster.GetTroopRoster()[randomElement].Character, 1, default(UniqueTroopDescriptor), 0);
			MobileParty.MainParty.MemberRoster.WoundNumberOfTroopsRandomly(1);
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1019}Some solders got wounded in the argument. Some were lucky to get more experience.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void MediationResult1()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 10 * MobileParty.MainParty.MemberRoster.TotalManCount;
		MobileParty mainParty = MobileParty.MainParty;
		mainParty.RecentEventsMorale += 5f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1032}You invited the soldiers to a big meal. The soldiers felt very happy.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void MediationResult2()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		for (int i = 0; i < MobileParty.MainParty.MemberRoster.GetTroopRoster().Count; i++)
		{
			if (MobileParty.MainParty.MemberRoster.Count >= 50)
			{
				TroopRosterElement val = MobileParty.MainParty.MemberRoster.GetTroopRoster()[i];
				int woundedNumber = ((TroopRosterElement)(ref val)).WoundedNumber;
				val = MobileParty.MainParty.MemberRoster.GetTroopRoster()[i];
				if (woundedNumber != ((TroopRosterElement)(ref val)).Number && !((BasicCharacterObject)MobileParty.MainParty.MemberRoster.GetTroopRoster()[i].Character).IsHero)
				{
					list.Add(i);
				}
			}
		}
		if (list.Count > 0)
		{
			MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(Extensions.GetRandomElement<int>((IReadOnlyList<int>)list), -1, 0, 0, true);
			for (int j = 0; j < 4; j++)
			{
				MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(Extensions.GetRandomElement<int>((IReadOnlyList<int>)list), 0, 1, 0, true);
			}
		}
		MobileParty mainParty = MobileParty.MainParty;
		mainParty.RecentEventsMorale += -5f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1033}Not only did your speech not calm things down, but it worsened things.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void MediationResult3()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public bool LonelyWanderersOperatingConditions()
	{
		if (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount > 0 && Hero.MainHero.Gold >= 200 && !Hero.MainHero.IsPrisoner)
		{
			return true;
		}
		return false;
	}

	public void LonelyWanderersOperationHint()
	{
		EventView eventView = new EventView();
		eventView.SetVenue(((object)GlobalText.FieldVenue).ToString()).SetTitle(((object)GlobalText.Title).ToString()).SetEventTitle(((object)GlobalText.LonelyWanderersEventTitle).ToString())
			.SetEventDescribe(((object)GlobalText.LonelyWanderersEventDescribe).ToString())
			.SetCriticalityText(((object)GlobalText.CriticalityText).ToString())
			.SetCriticality(1)
			.AddButtonEvent(Globals.Help, ((object)GlobalText.LonelyWanderersButtonEventOne).ToString())
			.AddButtonEvent(Globals.NoHelp, ((object)GlobalText.LonelyWanderersButtonEventTwo).ToString());
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaEventManager(eventView), false);
	}

	public void HelpResultResult1()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 200;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1025}You helped the lonely wanderer.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void HelpResultResult2()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		MobileParty.MainParty.MemberRoster.AddToCounts(Extensions.GetRandomElement<Clan>((IReadOnlyList<Clan>)Clan.BanditFactions.ToList()).BasicTroop, 1, false, 0, 0, true, -1);
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1026}Lonely wanderers joined your team.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void HelpResultResult3()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		MobileParty.MainParty.MemberRoster.AddToCounts(Hero.MainHero.Culture.BasicTroop, 1, false, 0, 0, true, -1);
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1026}Lonely wanderers joined your team.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void HelpResultResult4()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		MobileParty.MainParty.MemberRoster.AddToCounts(Hero.MainHero.Culture.EliteBasicTroop, 1, false, 0, 0, true, -1);
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1026}Lonely wanderers joined your team.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void NoHelpResultResult1()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public bool AbandonedCampOperatingConditions()
	{
		if (MobileParty.MainParty.Morale >= 50f && !Hero.MainHero.IsPrisoner)
		{
			return true;
		}
		return false;
	}

	public void AbandonedCampOperationHint()
	{
		EventView eventView = new EventView();
		eventView.SetVenue(((object)GlobalText.AbandonedCampVenue).ToString()).SetTitle(((object)GlobalText.Title).ToString()).SetEventTitle(((object)GlobalText.AbandonedCampEventTitle).ToString())
			.SetEventDescribe(((object)GlobalText.AbandonedCampEventDescribe).ToString())
			.SetCriticalityText(((object)GlobalText.CriticalityText).ToString())
			.SetCriticality(1)
			.AddButtonEvent(Globals.Probe, ((object)GlobalText.AbandonedCampButtonEventOne).ToString())
			.AddButtonEvent(Globals.NoProbe, ((object)GlobalText.AbandonedCampButtonEventTwo).ToString());
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaEventManager(eventView), false);
	}

	public void ProbeResultResult1()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		MobileParty mainParty = MobileParty.MainParty;
		mainParty.RecentEventsMorale += -10f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1008}You spent some time and ended up with nothing.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		TextObject val = new TextObject("{=strRandomEvents1009}Your party lost 10 morale.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString()));
	}

	public void ProbeResultResult2()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold += 800;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1010}Found a treasure", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		TextObject val = new TextObject("{=strRandomEvents1011}You earned 800 denars.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString()));
	}

	public void ProbeResultResult3()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold += 2000;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1010}Get a Treasure", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		TextObject val = new TextObject("{=strRandomEvents1012}You earned 2000 denars.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString()));
	}

	public void ProbeResultResult4()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold += 5000;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1010}Get a Treasure", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		TextObject val = new TextObject("{=strRandomEvents1013}You earned 5000 denars.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString()));
	}

	public void NoProbeResultResult1()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public bool NobleMessengerOperatingConditions()
	{
		if (Hero.MainHero.Clan.Tier > 1 && Hero.MainHero.Gold >= 500 && !Hero.MainHero.IsPrisoner)
		{
			return true;
		}
		return false;
	}

	public void NobleMessengerOperationHint()
	{
		EventView eventView = new EventView();
		eventView.SetVenue(((object)GlobalText.FieldVenue).ToString()).SetTitle(((object)GlobalText.Title).ToString()).SetEventTitle(((object)GlobalText.NobleMessengerEventTitle).ToString())
			.SetEventDescribe(((object)GlobalText.NobleMessengerEventDescribe).ToString())
			.SetCriticalityText(((object)GlobalText.CriticalityText).ToString())
			.SetCriticality(1)
			.AddButtonEvent(Globals.Manage, ((object)GlobalText.NobleMessengerButtonEventOne).ToString())
			.AddButtonEvent(Globals.NoManage, ((object)GlobalText.NobleMessengerButtonEventTwo).ToString());
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaEventManager(eventView), false);
	}

	public void ManageResultResult1()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 300;
		Settlement val = SettlementHelper.FindNearestSettlement((Func<Settlement, bool>)((Settlement p) => p != null && p.IsVillage), (IMapPoint)(object)MobileParty.MainParty);
		Hero randomElement = Extensions.GetRandomElement<Hero>((IReadOnlyList<Hero>)val.Notables);
		randomElement.SetPersonalRelation(Hero.MainHero, (int)randomElement.GetRelationWithPlayer() + 3);
		TextObject val2 = new TextObject("{=strRandomEvents1020}You get:", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strRandomEvents1021} ", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strRandomEvents1022}favors.", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(new TextObject(((object)val2).ToString() + ((object)val.Name)?.ToString() + ((object)val3).ToString() + ((object)randomElement.Name).ToString() + ((object)val4).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void ManageResultResult2()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 300;
		Settlement val = SettlementHelper.FindNearestSettlement((Func<Settlement, bool>)((Settlement p) => p != null), (IMapPoint)(object)MobileParty.MainParty);
		Hero randomElement = Extensions.GetRandomElement<Hero>((IReadOnlyList<Hero>)val.OwnerClan.Heroes);
		randomElement.SetPersonalRelation(Hero.MainHero, (int)randomElement.GetRelationWithPlayer() + 3);
		TextObject val2 = new TextObject("{=strRandomEvents1020}You get:", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strRandomEvents1022}favors", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(new TextObject(((object)val2).ToString() + ((object)randomElement.Name).ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void ManageResultResult3()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 500;
		Settlement val = SettlementHelper.FindNearestSettlement((Func<Settlement, bool>)((Settlement p) => p != null && p.IsVillage), (IMapPoint)(object)MobileParty.MainParty);
		foreach (Hero notable in val.Notables)
		{
			notable.SetPersonalRelation(Hero.MainHero, (int)notable.GetRelationWithPlayer() + 3);
		}
		TextObject val2 = new TextObject("{=strRandomEvents1020}You get:", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strRandomEvents1023}all notables favors.", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(new TextObject(((object)val2).ToString() + ((object)val.Name)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void ManageResultResult4()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 500;
		Settlement val = SettlementHelper.FindNearestSettlement((Func<Settlement, bool>)((Settlement p) => p != null && p.IsVillage), (IMapPoint)(object)MobileParty.MainParty);
		foreach (Hero hero in val.Owner.Clan.Heroes)
		{
			hero.SetPersonalRelation(Hero.MainHero, (int)hero.GetRelationWithPlayer() + 3);
		}
		TextObject val2 = new TextObject("{=strRandomEvents1020}You get:", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strRandomEvents1024}all lord favors.", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(new TextObject(((object)val2).ToString() + ((object)val.Owner.Clan)?.ToString() + ((object)val3).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void NoManageResultResult1()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void BardOperationHint()
	{
		EventView eventView = new EventView();
		eventView.SetVenue(((object)GlobalText.FieldVenue).ToString()).SetTitle(((object)GlobalText.Title).ToString()).SetEventTitle(((object)GlobalText.BardEventTitle).ToString())
			.SetEventDescribe(((object)GlobalText.BardEventDescribe).ToString())
			.SetCriticalityText(((object)GlobalText.CriticalityText).ToString())
			.SetCriticality(1)
			.AddButtonEvent(Globals.Reward, ((object)GlobalText.BardButtonEventOne).ToString())
			.AddButtonEvent(Globals.NoReward, ((object)GlobalText.BardButtonEventTwo).ToString());
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaEventManager(eventView), false);
	}

	public bool BardOperatingConditions()
	{
		if (Hero.MainHero.Gold >= 500 && !Hero.MainHero.IsPrisoner)
		{
			return true;
		}
		return false;
	}

	public void RewardResultResult1()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 500;
		Clan clan = Hero.MainHero.Clan;
		clan.Renown += 5f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1027}The story about you is spreading around. (Clan renown +5)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void RewardResultResult2()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 500;
		Clan clan = Hero.MainHero.Clan;
		clan.Renown += 10f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1028}The children in the village hum your story intentionally or unintentionally. (Clan renown +10)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void RewardResultResult3()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 500;
		Clan clan = Hero.MainHero.Clan;
		clan.Renown += 15f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1029}I don't know how far away from home, but I can still hear familiar songs. (Clan renown +15)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void RewardResultResult4()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 500;
		Clan clan = Hero.MainHero.Clan;
		clan.Renown += 20f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1030}Occasionally, I will go to the pub, order a pot of wine, come to several stacks of dishes, and listen to others tell their own stories. (Clan renown +20)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void NoRewardResultResult1()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1006}Nothing happened", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void NoRewardResultResult2()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		Clan clan = Hero.MainHero.Clan;
		clan.Renown -= 5f;
		MBInformationManager.AddQuickInformation(new TextObject("{=strRandomEvents1031}Why does it feel like someone has been looking at me recently? (Clan renown -5)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public void DailyTickEvents()
	{
		Globals.DailyEvents.Run();
	}

	private void MenuItems(CampaignGameStarter campaignGameSystemStarter)
	{
	}
}
