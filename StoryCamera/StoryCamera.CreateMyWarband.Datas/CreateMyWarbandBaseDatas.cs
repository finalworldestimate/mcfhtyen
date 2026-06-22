using System.Collections.Generic;
using System.Linq;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace StoryCamera.CreateMyWarband.Datas;

public class CreateMyWarbandBaseDatas
{
	[SaveableField(0)]
	public string _name;

	[SaveableField(1)]
	public int Level;

	[SaveableField(2)]
	public int SkillPoints;

	[SaveableField(3)]
	public string Id;

	[SaveableField(4)]
	public CharacterObject CharacterObjectValue;

	[SaveableField(5)]
	public int Gold;

	public string Name
	{
		get
		{
			return ((object)((BasicCharacterObject)CharacterObjectValue).Name).ToString();
		}
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			Invoke.InvokeNonPublicMethod(CharacterObjectValue, "SetName", (object)new TextObject(value, (Dictionary<string, object>)null));
		}
	}

	private void UpData()
	{
		List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)CharacterObjectValue).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
	}

	private void SetSkillPoints(int Level)
	{
		switch (Level)
		{
		case 1:
			SkillPoints = 25;
			break;
		case 2:
			SkillPoints = 50;
			break;
		case 3:
			SkillPoints = 100;
			break;
		case 4:
			SkillPoints = 120;
			break;
		case 5:
			SkillPoints = 170;
			break;
		case 6:
			SkillPoints = 260;
			break;
		default:
			SkillPoints = 330;
			break;
		}
	}

	private void SetGold(int Level)
	{
		switch (Level)
		{
		case 1:
			Gold = 25;
			break;
		case 2:
			Gold = 50;
			break;
		case 3:
			Gold = 90;
			break;
		case 4:
			Gold = 120;
			break;
		case 5:
			Gold = 170;
			break;
		case 6:
			Gold = 260;
			break;
		default:
			Gold = 330;
			break;
		}
	}

	public CreateMyWarbandBaseDatas(string id, int Level, CharacterObject characterObjectValue)
	{
		Id = id;
		CharacterObjectValue = characterObjectValue;
		this.Level = Level;
		SetSkillPoints(this.Level);
		UpData();
	}

	public CreateMyWarbandBaseDatas(string id, int Level)
	{
		Id = id;
		CreateNewAgent createNewAgent = new CreateNewAgent();
		CharacterObjectValue = createNewAgent.CreateAgent(Id);
		this.Level = Level;
		SetSkillPoints(this.Level);
		SetGold(this.Level);
		UpData();
	}
}
