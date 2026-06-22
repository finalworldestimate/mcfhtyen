using System.Collections.Generic;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace StoryCamera.NewCreateMyWarband.MyWarbandUnit;

public class SaveCharacterObject
{
	[SaveableField(0)]
	public TextObject name;

	[SaveableField(4)]
	public List<Equipment> AllEquipments = new List<Equipment>();

	[SaveableField(5)]
	public MBEquipmentRoster _equipmentRoster = new MBEquipmentRoster();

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
	public int SkillPoints;

	[SaveableField(24)]
	public FormationClass DefaultFormationClass;

	[SaveableField(25)]
	public bool _isMounted;

	[SaveableField(26)]
	public bool _isRanged;

	[SaveableField(27)]
	public int DefaultFormationGroup;

	public SaveCharacterObject(CharacterObject basicCharacterObject)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		name = ((BasicCharacterObject)basicCharacterObject).Name;
		MBCharacterSkills instance = (MBCharacterSkills)Invoke.GetFieldNotPublicPro(basicCharacterObject, "CharacterSkills");
		CharacterSkills val = (CharacterSkills)Invoke.GetNotPublicPro(instance, "Skills");
		Crossbow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Crossbow);
		Bow = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Bow);
		Medicine = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Medicine);
		Throwing = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Throwing);
		OneHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.OneHanded);
		TwoHanded = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.TwoHanded);
		Polearm = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Polearm);
		Riding = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Riding);
		Athletics = ((PropertyOwner<SkillObject>)(object)val).GetPropertyValue(DefaultSkills.Athletics);
		DefaultFormationClass = ((BasicCharacterObject)basicCharacterObject).DefaultFormationClass;
		_isMounted = ((BasicCharacterObject)basicCharacterObject).IsMounted;
		_isRanged = ((BasicCharacterObject)basicCharacterObject).IsRanged;
		AllEquipments = (List<Equipment>)Invoke.GetFieldNotPublicPro((object)(MBEquipmentRoster)Invoke.GetFieldNotPublicPro(basicCharacterObject, "_equipmentRoster"), "_equipments");
	}

	public void getBasicCharacterObject(ref CharacterObject basicCharacterObject)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		Invoke.InvokeNonPublicMethod(basicCharacterObject, "SetName", name);
		CharacterSkills val = new CharacterSkills();
		MBCharacterSkills val2 = new MBCharacterSkills();
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Crossbow, Crossbow);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Bow, Bow);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Medicine, Medicine);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Throwing, Throwing);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.OneHanded, OneHanded);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.TwoHanded, TwoHanded);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Polearm, Polearm);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Riding, Riding);
		((PropertyOwner<SkillObject>)(object)val).SetPropertyValue(DefaultSkills.Athletics, Athletics);
		Invoke.SetNotPublicPro(val2, "Skills", val);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "CharacterSkills", val2);
		List<Equipment> list = new List<Equipment>();
		Equipment val3 = new Equipment();
		if (AllEquipments.Count != 0)
		{
			list = AllEquipments;
			val3 = list[0];
			list.Clear();
		}
		else
		{
			list = new List<Equipment>
			{
				new Equipment(false)
			};
			val3 = list[0];
			list.Clear();
		}
		((MBObjectBase)_equipmentRoster).Initialize();
		Invoke.SetFieldNotPublicPro(_equipmentRoster, "_equipments", new List<Equipment> { val3 });
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_equipmentRoster", _equipmentRoster);
		typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(basicCharacterObject, DefaultFormationClass, null);
		((BasicCharacterObject)basicCharacterObject).DefaultFormationGroup = DefaultFormationGroup;
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_isMounted", _isMounted);
		Invoke.SetFieldNotPublicPro(basicCharacterObject, "_isRanged", _isRanged);
	}
}
