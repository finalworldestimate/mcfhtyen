using System;
using System.Collections.Generic;
using StoryCamera.NewCreateMyWarband.DataStructure;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods;
using StoryCamera.NewCreateMyWarband.UpgradeGearMethods;
using StoryCamera.NewCreateMyWarband.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.MyWarbandUnit;

public abstract class MyWarbandUnitBase
{
	public abstract bool IsEnable { get; set; }

	public abstract string Name { get; set; }

	public abstract string Id { get; }

	public abstract int SkillPoints { get; set; }

	public abstract EquipmentPriceMultiple UnitEquipmentPriceMultiple { get; set; }

	public abstract UpgradeGearBase UnitUpgradeGearBase { get; set; }

	public abstract int EquipmentPriceBase { get; set; }

	public abstract Func<bool, bool> EnableJudgeAction { get; set; }

	public abstract CharacterObject CharacterObject { get; set; }

	public abstract List<MyWarbandUnitBase> CharacterObjectUpdata { get; set; }

	public abstract SkillPointChangeBase MySkillPointChange { get; set; }

	public abstract SaveCharacterObject MySaveCharacterObject { get; set; }

	public abstract bool EnableJudge();

	public abstract void IsCharacterObjectUpdata();

	public abstract void SkillChange(SkillObject skillObject, bool CounterEffect = false);

	public abstract void ReadSaveCharacterObject();

	public abstract void SaveCharacterObject();

	public abstract void UpgradeGear(EquipmentIndex equipmentIndex, CreateMyWarbandBaseVM createMyWarbandBaseVM);
}
