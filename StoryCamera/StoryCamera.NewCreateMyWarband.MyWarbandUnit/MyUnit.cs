using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.NewCreateMyWarband.DataStructure;
using StoryCamera.NewCreateMyWarband.Globals;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods;
using StoryCamera.NewCreateMyWarband.UpgradeGearMethods;
using StoryCamera.NewCreateMyWarband.ViewModels;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewCreateMyWarband.MyWarbandUnit;

public class MyUnit : MyWarbandUnitBase
{
	public override bool IsEnable { get; set; } = false;

	public override Func<bool, bool> EnableJudgeAction { get; set; }

	public override CharacterObject CharacterObject { get; set; }

	public override List<MyWarbandUnitBase> CharacterObjectUpdata { get; set; } = new List<MyWarbandUnitBase>();

	public List<CharacterObject> UpgradeTargets { get; private set; } = new List<CharacterObject>();

	public override string Name { get; set; }

	public override string Id { get; }

	public override int SkillPoints { get; set; }

	public override SaveCharacterObject MySaveCharacterObject { get; set; }

	public override int EquipmentPriceBase { get; set; }

	public override UpgradeGearBase UnitUpgradeGearBase { get; set; }

	public override EquipmentPriceMultiple UnitEquipmentPriceMultiple { get; set; }

	public override SkillPointChangeBase MySkillPointChange { get; set; }

	public MyUnit(string Id, Func<bool, bool> enableJudgeAction, UpgradeGearBase unitUpgradeGearBase, SkillPointChangeBase mySkillPointChange, EquipmentPriceMultiple unitEquipmentPriceMultiple, int equipmentPriceBase = 1000, int SkillPoints = 20, params MyWarbandUnitBase[] characterObjectUpdata)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		this.Id = Id;
		CharacterObject = Game.Current.ObjectManager.GetObject<CharacterObject>(this.Id);
		Name = ((object)((MBObjectBase)CharacterObject).GetName()).ToString();
		this.SkillPoints = SkillPoints;
		MySkillPointChange = mySkillPointChange;
		if (characterObjectUpdata != null)
		{
			CharacterObjectUpdata = characterObjectUpdata.ToList();
		}
		MBEquipmentRoster instance = (MBEquipmentRoster)Invoke.GetFieldNotPublicPro(CharacterObject, "_equipmentRoster");
		List<Equipment> list = (List<Equipment>)Invoke.GetFieldNotPublicPro(instance, "_equipments");
		Equipment item = list[0];
		list.Clear();
		Invoke.SetFieldNotPublicPro(instance, "_equipments", new List<Equipment> { item });
		EquipmentPriceBase = equipmentPriceBase;
		EnableJudgeAction = enableJudgeAction;
		UnitUpgradeGearBase = unitUpgradeGearBase;
		UnitEquipmentPriceMultiple = unitEquipmentPriceMultiple;
	}

	public override bool EnableJudge()
	{
		if (EnableJudgeAction != null)
		{
			IsEnable = EnableJudgeAction(IsEnable);
		}
		return IsEnable;
	}

	public override void IsCharacterObjectUpdata()
	{
		UpgradeTargets.Clear();
		foreach (MyWarbandUnitBase characterObjectUpdatum in CharacterObjectUpdata)
		{
			if (characterObjectUpdatum.EnableJudge())
			{
				UpgradeTargets.Add(characterObjectUpdatum.CharacterObject);
			}
		}
		CharacterObject.ReflectionAttribute<CharacterObject, CharacterObject[]>("UpgradeTargets", UpgradeTargets.ToArray());
	}

	public override void ReadSaveCharacterObject()
	{
		if (MySaveCharacterObject != null)
		{
			CharacterObject basicCharacterObject = CharacterObject;
			MySaveCharacterObject.getBasicCharacterObject(ref basicCharacterObject);
			CharacterObject = basicCharacterObject;
			Name = ((object)((MBObjectBase)basicCharacterObject).GetName()).ToString();
			SkillPoints = MySaveCharacterObject.SkillPoints;
		}
	}

	public override void SaveCharacterObject()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		Invoke.InvokeNonPublicMethod(CharacterObject, "SetName", (object)new TextObject(Name, (Dictionary<string, object>)null));
		MySaveCharacterObject = new SaveCharacterObject(CharacterObject);
		MySaveCharacterObject.SkillPoints = SkillPoints;
		MySaveCharacterObject.name = new TextObject(Name, (Dictionary<string, object>)null);
		GlobalsDatas.SaveCharacterObjects.ADD(Id, MySaveCharacterObject);
	}

	public override void UpgradeGear(EquipmentIndex equipmentIndex, CreateMyWarbandBaseVM createMyWarbandBaseVM)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (UnitUpgradeGearBase != null)
		{
			UnitUpgradeGearBase.UpgradeGear(equipmentIndex, CharacterObject, EquipmentPriceBase, UnitEquipmentPriceMultiple, createMyWarbandBaseVM);
		}
	}

	public override void SkillChange(SkillObject skillObject, bool CounterEffect = false)
	{
		MySkillPointChange.StartUp(this, skillObject, CounterEffect);
		SaveCharacterObject();
	}
}
