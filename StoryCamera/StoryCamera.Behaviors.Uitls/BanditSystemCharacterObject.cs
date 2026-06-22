using System.Collections.Generic;
using System.Linq;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace StoryCamera.Behaviors.Uitls;

public class BanditSystemCharacterObject
{
	[SaveableField(0)]
	public TextObject name;

	[SaveableField(1)]
	public CharacterObject[] UpgradeTargets = (CharacterObject[])(object)new CharacterObject[1];

	[SaveableField(2)]
	public ItemCategory UpgradeRequiresItemFromCategory;

	[SaveableField(3)]
	public Occupation _occupation;

	[SaveableField(4)]
	public List<Equipment> AllEquipments = new List<Equipment>();

	[SaveableField(5)]
	public MBEquipmentRoster _equipmentRoster;

	[SaveableField(6)]
	public float _age;

	[SaveableField(7)]
	public MBCharacterSkills CharacterSkills = new MBCharacterSkills();

	[SaveableField(8)]
	public MBBodyProperty BodyPropertyRange;

	[SaveableField(10)]
	public CultureObject Culture;

	[SaveableField(11)]
	public string StringId;

	[SaveableField(12)]
	public int Level;

	[SaveableField(13)]
	public EquipmentElement[] _itemSlots;

	[SaveableField(14)]
	public int Crossbow;

	[SaveableField(15)]
	public int Bow;

	[SaveableField(16)]
	public int Throwing;

	[SaveableField(17)]
	public int OneHanded;

	[SaveableField(18)]
	public int TwoHanded;

	[SaveableField(19)]
	public int Polearm;

	[SaveableField(20)]
	public int Riding;

	[SaveableField(21)]
	public int Athletics;

	[SaveableField(22)]
	public int Medicine;

	[SaveableField(23)]
	public Hero hero;

	public BanditSystemCharacterObject(CharacterObject basicCharacterObject)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		name = ((BasicCharacterObject)basicCharacterObject).Name;
		MBCharacterSkills instance = (MBCharacterSkills)Invoke.GetFieldNotPublicPro(basicCharacterObject, "CharacterSkills");
		CharacterSkills val = (CharacterSkills)Invoke.GetNotPublicPro(instance, "Skills");
		hero = basicCharacterObject.HeroObject;
		Crossbow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Crossbow);
		Bow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Bow);
		Medicine = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Medicine);
		Throwing = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Throwing);
		OneHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.OneHanded);
		TwoHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.TwoHanded);
		Polearm = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Polearm);
		Riding = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Riding);
		Athletics = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Athletics);
		UpgradeTargets = basicCharacterObject.UpgradeTargets;
		UpgradeRequiresItemFromCategory = basicCharacterObject.UpgradeRequiresItemFromCategory;
		BodyPropertyRange = ((BasicCharacterObject)basicCharacterObject).BodyPropertyRange;
		Culture = basicCharacterObject.Culture;
		_occupation = basicCharacterObject.Occupation;
		_age = ((BasicCharacterObject)basicCharacterObject).Age;
		StringId = ((MBObjectBase)basicCharacterObject).StringId;
		_equipmentRoster = MBObjectManager.Instance.CreateObject<MBEquipmentRoster>(((MBObjectBase)basicCharacterObject).StringId);
		List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)basicCharacterObject).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
		foreach (Equipment item in list)
		{
			AllEquipments.Add(item);
		}
		Level = ((BasicCharacterObject)basicCharacterObject).Level;
	}

	public void getBasicCharacterObject(ref BasicCharacterObject basicCharacterObject)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		Invoke.InvokeNonPublicMethod(basicCharacterObject, "SetName", name);
		bool flag = true;
		MBCharacterSkills instance = (MBCharacterSkills)Invoke.GetFieldNotPublicPro(basicCharacterObject, "CharacterSkills");
		CharacterSkills val = (CharacterSkills)Invoke.GetNotPublicPro(instance, "Skills", ref flag);
		if (flag)
		{
			Crossbow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Crossbow);
			Bow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Bow);
			Medicine = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Medicine);
			Throwing = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Throwing);
			OneHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.OneHanded);
			TwoHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.TwoHanded);
			Polearm = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Polearm);
			Riding = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Riding);
			Athletics = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Athletics);
		}
		CharacterSkills val2 = new CharacterSkills();
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Crossbow, Crossbow);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Bow, Bow);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Medicine, Medicine);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Throwing, Throwing);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.OneHanded, OneHanded);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.TwoHanded, TwoHanded);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Polearm, Polearm);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Riding, Riding);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Athletics, Athletics);
		Invoke.SetNotPublicPro(CharacterSkills, "Skills", val2);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "CharacterSkills", CharacterSkills);
		Invoke.SetNotPublicPro(basicCharacterObject, "UpgradeTargets", UpgradeTargets);
		Invoke.SetNotPublicPro(basicCharacterObject, "UpgradeRequiresItemFromCategory", UpgradeRequiresItemFromCategory);
		Invoke.SetNotPublicPro(basicCharacterObject, "BodyPropertyRange", BodyPropertyRange);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_occupation", _occupation);
		Invoke.SetFieldNotPublicPro(_equipmentRoster, "_equipments", AllEquipments);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_equipmentRoster", _equipmentRoster);
		basicCharacterObject.Level = Level;
		basicCharacterObject.Age = _age;
		((MBObjectBase)basicCharacterObject).StringId = StringId;
		basicCharacterObject.Culture = (BasicCultureObject)(object)Culture;
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_heroObject", hero);
	}

	public void getBasicCharacterObject(ref CharacterObject basicCharacterObject)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		Invoke.InvokeNonPublicMethod(basicCharacterObject, "SetName", name);
		bool flag = true;
		MBCharacterSkills instance = (MBCharacterSkills)Invoke.GetFieldNotPublicPro(basicCharacterObject, "CharacterSkills");
		CharacterSkills val = (CharacterSkills)Invoke.GetNotPublicPro(instance, "Skills", ref flag);
		if (flag)
		{
			Crossbow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Crossbow);
			Bow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Bow);
			Medicine = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Medicine);
			Throwing = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Throwing);
			OneHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.OneHanded);
			TwoHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.TwoHanded);
			Polearm = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Polearm);
			Riding = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Riding);
			Athletics = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Athletics);
		}
		CharacterSkills val2 = new CharacterSkills();
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Crossbow, Crossbow);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Bow, Bow);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Medicine, Medicine);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Throwing, Throwing);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.OneHanded, OneHanded);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.TwoHanded, TwoHanded);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Polearm, Polearm);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Riding, Riding);
		((PropertyOwner<SkillObject>)(object)val2).SetPropertyValue(DefaultSkills.Athletics, Athletics);
		Invoke.SetNotPublicPro(CharacterSkills, "Skills", val2);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "CharacterSkills", CharacterSkills);
		Invoke.SetNotPublicPro(basicCharacterObject, "UpgradeTargets", UpgradeTargets);
		Invoke.SetNotPublicPro(basicCharacterObject, "UpgradeRequiresItemFromCategory", UpgradeRequiresItemFromCategory);
		Invoke.SetNotPublicPro(basicCharacterObject, "BodyPropertyRange", BodyPropertyRange);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_occupation", _occupation);
		Invoke.SetFieldNotPublicPro(_equipmentRoster, "_equipments", AllEquipments);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_equipmentRoster", _equipmentRoster);
		((BasicCharacterObject)basicCharacterObject).Level = Level;
		((BasicCharacterObject)basicCharacterObject).Age = _age;
		((MBObjectBase)basicCharacterObject).StringId = StringId;
		basicCharacterObject.Culture = Culture;
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_heroObject", hero);
	}
}
