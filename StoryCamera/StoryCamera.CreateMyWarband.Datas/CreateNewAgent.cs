using System.Collections.Generic;
using StoryCamera.CreateMyWarband.Uitls;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.CreateMyWarband.Datas;

public class CreateNewAgent
{
	private CharacterObject _origincharacterObject;

	private CharacterObject _characterObject;

	public TextObject name;

	public CharacterSkills skills;

	public CharacterObject[] UpgradeTargets = (CharacterObject[])(object)new CharacterObject[1];

	public ItemCategory UpgradeRequiresItemFromCategory;

	public Occupation _occupation;

	public List<Equipment> AllEquipments = new List<Equipment>();

	public MBEquipmentRoster _equipmentRoster;

	public float _age;

	public MBCharacterSkills CharacterSkills = new MBCharacterSkills();

	public MBBodyProperty BodyPropertyRange;

	public CultureObject Culture;

	public string StringId;

	public int Level;

	public EquipmentElement[] _itemSlots;

	public CharacterObject characterObject
	{
		get
		{
			return _characterObject;
		}
		set
		{
			_characterObject = value;
		}
	}

	public CharacterObject CreateAgent(string id)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		_origincharacterObject = CharacterObject.PlayerCharacter.HeroObject.Culture.BasicTroop;
		CharacterObject val = CharacterObject.CreateFrom(_origincharacterObject);
		CharacterObject val2 = MBObjectManager.Instance.CreateObject<CharacterObject>();
		((MBObjectBase)val2).Deserialize(MBObjectManager.Instance, CreateMyWarbandBaseUitls.CharacterObjectNode[_origincharacterObject]);
		((MBObjectBase)val2).StringId = id;
		MBEquipmentRoster instance = (MBEquipmentRoster)Invoke.GetFieldNotPublicPro(val2, "_equipmentRoster");
		Invoke.SetNotPublicPro(val2, "Level", 26);
		List<Equipment> list = (List<Equipment>)Invoke.GetFieldNotPublicPro(instance, "_equipments");
		Equipment item = list[0];
		list.Clear();
		Invoke.SetFieldNotPublicPro(instance, "_equipments", new List<Equipment> { item });
		CharacterSkills = (MBCharacterSkills)Invoke.GetFieldNotPublicPro(_origincharacterObject, "CharacterSkills");
		skills = (CharacterSkills)Invoke.GetNotPublicPro(CharacterSkills, "Skills");
		Invoke.SetNotPublicPro(CharacterSkills, "StringId", ((MBObjectBase)val2).StringId);
		Invoke.SetNotPublicPro(skills, "StringId", ((MBObjectBase)val2).StringId);
		Invoke.SetNotPublicPro(val2, "UpgradeTargets", val.UpgradeTargets);
		Invoke.SetNotPublicPro(val2, "UpgradeRequiresItemFromCategory", val.UpgradeRequiresItemFromCategory);
		return val2;
	}
}
