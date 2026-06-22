using System;
using System.Collections.Generic;
using BaseOverhaul.GameData;
using StoryCamera.NewCreateMyWarband.DataStructure;
using StoryCamera.NewCreateMyWarband.Globals;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.Screens;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.KeyJudgment;
using StoryCamera.NewCreateMyWarband.UpgradeGearMethods;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.NewCreateMyWarband.Behaviors;

public class CreateMyWarbandBaseBehaviors : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)MenuItems);
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)InitializationCreateMyWarbandBaseDatas);
		CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener((object)this, (Action)sss);
	}

	public void sss()
	{
		GlobalsDatas.SaveCharacterObjects = new Dictionary<string, SaveCharacterObject>();
		GlobalsDatas.MyWarbandUnitBase = new List<MyWarbandUnitBase>();
		UnitGeneration();
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<Dictionary<string, SaveCharacterObject>>("SaveCharacterObjects", ref GlobalsDatas.SaveCharacterObjects);
	}

	public void UnitGeneration()
	{
		InputKeyJudgmentFilter inputKeyJudgmentFilter = new InputKeyJudgmentFilter();
		inputKeyJudgmentFilter.add(new InputKeyJudgment(100, (InputKey)29)).add(new InputKeyJudgment(5, (InputKey)42)).add(new InputKeyJudgment(1, (InputKey)224));
		SkillPointFilter skillPointFilter = new SkillPointFilter();
		skillPointFilter.add(new SingleSkillPointCap(40)).add(new ComprehensiveSkillPointCap(100)).add(new SingleSkillPointMinimum())
			.add(new TotalSkillPointJudge());
		SkillPointFilter skillPointFilter2 = new SkillPointFilter();
		skillPointFilter2.add(new SingleSkillPointCap(60)).add(new ComprehensiveSkillPointCap(210)).add(new SingleSkillPointMinimum())
			.add(new TotalSkillPointJudge());
		SkillPointFilter skillPointFilter3 = new SkillPointFilter();
		skillPointFilter3.add(new SingleSkillPointCap(90)).add(new ComprehensiveSkillPointCap(340)).add(new SingleSkillPointMinimum())
			.add(new TotalSkillPointJudge());
		SkillPointFilter skillPointFilter4 = new SkillPointFilter();
		skillPointFilter4.add(new SingleSkillPointCap(130)).add(new ComprehensiveSkillPointCap(500)).add(new SingleSkillPointMinimum())
			.add(new TotalSkillPointJudge());
		SkillPointFilter skillPointFilter5 = new SkillPointFilter();
		skillPointFilter5.add(new SingleSkillPointCap(170)).add(new ComprehensiveSkillPointCap(680)).add(new SingleSkillPointMinimum())
			.add(new TotalSkillPointJudge());
		SkillPointFilter skillPointFilter6 = new SkillPointFilter();
		skillPointFilter6.add(new SingleSkillPointCap(210)).add(new ComprehensiveSkillPointCap(860)).add(new SingleSkillPointMinimum())
			.add(new TotalSkillPointJudge());
		GlobalsDatas.MyWarbandUnitBase = new List<MyWarbandUnitBase>();
		MyUnit myUnit = new MyUnit("player_build_troops_06", (Func<bool, bool>)Is01, (UpgradeGearBase)new MyUpgradeGear(), (SkillPointChangeBase)new MySkillPointChange(skillPointFilter6, inputKeyJudgmentFilter), new EquipmentPriceMultiple(1000, 300, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1500, 55, 50, 300, 300), 100, 860, (MyWarbandUnitBase[])null);
		MyUnit myUnit2 = new MyUnit("player_build_troops_05", Is01, new MyUpgradeGear(), new MySkillPointChange(skillPointFilter5, inputKeyJudgmentFilter), new EquipmentPriceMultiple(600, 150, 600, 600, 600, 400, 400, 400, 400, 400, 400, 800, 35, 30, 150, 150), 100, 680, myUnit);
		MyUnit myUnit3 = new MyUnit("player_build_troops_04", Is01, new MyUpgradeGear(), new MySkillPointChange(skillPointFilter4, inputKeyJudgmentFilter), new EquipmentPriceMultiple(100, 80, 100, 100, 100, 200, 200, 80, 200, 200, 200, 400, 16, 20, 80, 80), 100, 500, myUnit2);
		MyUnit myUnit4 = new MyUnit("player_build_troops_03", Is01, new MyUpgradeGear(), new MySkillPointChange(skillPointFilter3, inputKeyJudgmentFilter), new EquipmentPriceMultiple(60, 30, 60, 60, 60, 80, 80, 40, 80, 80, 80, 160, 8, 15, 40, 30), 100, 340, myUnit3);
		MyUnit myUnit5 = new MyUnit("player_build_troops_02", Is01, new MyUpgradeGear(), new MySkillPointChange(skillPointFilter2, inputKeyJudgmentFilter), new EquipmentPriceMultiple(30, 12, 30, 30, 30, 40, 40, 20, 40, 40, 40, 60, 4, 10, 15, 10), 100, 210, myUnit4);
		MyUnit item = new MyUnit("player_build_troops_01", Is01, new MyUpgradeGear(), new MySkillPointChange(skillPointFilter, inputKeyJudgmentFilter), new EquipmentPriceMultiple(15, 8, 15, 15, 15, 15, 15, 10, 15, 15, 10, 8, 2, 3, 8, 5), 100, 100, myUnit5);
		GlobalsDatas.MyWarbandUnitBase.Add(myUnit);
		GlobalsDatas.MyWarbandUnitBase.Add(myUnit2);
		GlobalsDatas.MyWarbandUnitBase.Add(myUnit3);
		GlobalsDatas.MyWarbandUnitBase.Add(myUnit4);
		GlobalsDatas.MyWarbandUnitBase.Add(myUnit5);
		GlobalsDatas.MyWarbandUnitBase.Add(item);
	}

	public void InitializationCreateMyWarbandBaseDatas(CampaignGameStarter campaignGameSystemStarter)
	{
		UnitGeneration();
		ScreenManager.PushScreen(ViewCreatorManager.CreateScreenView<CreateMyWarbandBaseScreen>());
		foreach (MyWarbandUnitBase item in GlobalsDatas.MyWarbandUnitBase)
		{
			if (item.EnableJudge())
			{
				item.SaveCharacterObject();
			}
		}
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)this);
		ScreenManager.PopScreen();
	}

	public bool Is01(bool x)
	{
		return x = true;
	}

	public bool Is02(bool x)
	{
		if (GameSelfSettlementData.instance.PlayerSettlementArmyLevel >= 2)
		{
			return x = true;
		}
		return x = false;
	}

	public bool Is03(bool x)
	{
		if (GameSelfSettlementData.instance.PlayerSettlementArmyLevel >= 4)
		{
			return x = true;
		}
		return x = false;
	}

	public bool Is04(bool x)
	{
		if (GameSelfSettlementData.instance.PlayerSettlementArmyLevel >= 6)
		{
			return x = true;
		}
		return x = false;
	}

	public bool Is05(bool x)
	{
		if (GameSelfSettlementData.instance.PlayerSettlementArmyLevel >= 8)
		{
			return x = true;
		}
		return x = false;
	}

	public bool Is06(bool x)
	{
		if (GameSelfSettlementData.instance.PlayerSettlementArmyLevel >= 10)
		{
			return x = true;
		}
		return x = false;
	}

	private void MenuItems(CampaignGameStarter campaignGameSystemStarter)
	{
	}
}
