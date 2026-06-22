using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using StoryCamera.CreateMyWarband.Behaviors;
using StoryCamera.CreateMyWarband.Datas;
using StoryCamera.CreateMyWarband.Uitls;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.CreateMyWarband.ViewModels;

public class CreateMyWarbandBaseVM : ViewModel
{
	public delegate void setPropertyValue(SkillObject s, int x);

	private MBBindingList<CharacterObject> characterObjectEnable = new MBBindingList<CharacterObject>();

	private MBBindingList<string> characterObjectEnableName = new MBBindingList<string>();

	private string _name;

	private float _percentage;

	private float _percentage2;

	private float _Widthpercentage;

	private string _equipmentText;

	private string _skillText;

	private float percentage = 0.2f;

	private float Widthpercentage = 0.3f;

	private CharacterViewModel _Character;

	private bool _playerCanChangeClanName;

	private CreateMyWarbandBaseDatas createMyWarbandBaseDatas;

	private string _attributeText;

	private MBBindingList<EncyclopediaSkillVM> _skills;

	private string _skillPoints;

	private string _gold;

	private MBBindingList<CharacterEquipmentItemVM> _weapons1;

	private MBBindingList<BindingListStringItem> _weapon1_name;

	private MBBindingList<CharacterEquipmentItemVM> _weapons2;

	private MBBindingList<CharacterEquipmentItemVM> _weapons3;

	private MBBindingList<CharacterEquipmentItemVM> _weapons4;

	private MBBindingList<BindingListStringItem> _weapon2_name;

	private MBBindingList<BindingListStringItem> _weapon3_name;

	private MBBindingList<BindingListStringItem> _weapon4_name;

	private MBBindingList<CharacterEquipmentItemVM> _mount;

	private MBBindingList<CharacterEquipmentItemVM> _harness;

	private MBBindingList<BindingListStringItem> _mount_name;

	private MBBindingList<BindingListStringItem> _harness_name;

	private MBBindingList<CharacterEquipmentItemVM> _helmet;

	private MBBindingList<CharacterEquipmentItemVM> _cape;

	private MBBindingList<CharacterEquipmentItemVM> _chest;

	private MBBindingList<CharacterEquipmentItemVM> _gloves;

	private MBBindingList<CharacterEquipmentItemVM> _boots;

	private bool _hasMount;

	private MBBindingList<BindingListStringItem> _helmet_name;

	private MBBindingList<BindingListStringItem> _cape_name;

	private MBBindingList<BindingListStringItem> _chest_name;

	private MBBindingList<BindingListStringItem> _gloves_name;

	private MBBindingList<BindingListStringItem> _boots_name;

	private bool _isEquipmentSelected = true;

	private bool _isSkillSelected = false;

	[DataSourceProperty]
	public MBBindingList<CharacterObject> CharacterObjectEnable
	{
		get
		{
			return characterObjectEnable;
		}
		set
		{
			if (value != characterObjectEnable)
			{
				characterObjectEnable = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CharacterObjectEnable");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<string> CharacterObjectEnableName
	{
		get
		{
			return characterObjectEnableName;
		}
		set
		{
			if (value != characterObjectEnableName)
			{
				characterObjectEnableName = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CharacterObjectEnableName");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<EncyclopediaSkillVM> Skills
	{
		get
		{
			return _skills;
		}
		set
		{
			if (value != _skills)
			{
				_skills = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Skills");
			}
		}
	}

	[DataSourceProperty]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value != _name)
			{
				_name = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Name");
			}
		}
	}

	[DataSourceProperty]
	public string EquipmentText
	{
		get
		{
			return _equipmentText;
		}
		set
		{
			if (value != _equipmentText)
			{
				_equipmentText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "EquipmentText");
			}
		}
	}

	[DataSourceProperty]
	public string SkillText
	{
		get
		{
			return _skillText;
		}
		set
		{
			if (value != _skillText)
			{
				_skillText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SkillText");
			}
		}
	}

	[DataSourceProperty]
	public float Percentage
	{
		get
		{
			return _percentage;
		}
		set
		{
			if (value != Percentage)
			{
				_percentage = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Percentage");
			}
		}
	}

	[DataSourceProperty]
	public float Percentage2
	{
		get
		{
			return _percentage2;
		}
		set
		{
			if (value != Percentage2)
			{
				_percentage2 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Percentage2");
			}
		}
	}

	[DataSourceProperty]
	public float WidthPercentage
	{
		get
		{
			return _Widthpercentage;
		}
		set
		{
			if (value != Percentage2)
			{
				_Widthpercentage = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "WidthPercentage");
			}
		}
	}

	[DataSourceProperty]
	public CharacterViewModel Character
	{
		get
		{
			return _Character;
		}
		set
		{
			if (value != Character)
			{
				_Character = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Character");
			}
		}
	}

	[DataSourceProperty]
	public bool PlayerCanChangeClanName
	{
		get
		{
			return _playerCanChangeClanName;
		}
		set
		{
			if (value != _playerCanChangeClanName)
			{
				_playerCanChangeClanName = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PlayerCanChangeClanName");
			}
		}
	}

	[DataSourceProperty]
	public string AttributeText
	{
		get
		{
			return _attributeText;
		}
		set
		{
			if (value != _attributeText)
			{
				_attributeText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "AttributeText");
			}
		}
	}

	[DataSourceProperty]
	public string SkillPoints
	{
		get
		{
			return _skillPoints;
		}
		set
		{
			if (value != _skillPoints)
			{
				_skillPoints = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SkillPoints");
			}
		}
	}

	[DataSourceProperty]
	public bool IsEquipmentSelected
	{
		get
		{
			return _isEquipmentSelected;
		}
		set
		{
			if (value != _isEquipmentSelected)
			{
				_isEquipmentSelected = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsEquipmentSelected");
			}
		}
	}

	[DataSourceProperty]
	public bool IsSkillSelected
	{
		get
		{
			return _isSkillSelected;
		}
		set
		{
			if (value != _isSkillSelected)
			{
				_isSkillSelected = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsSkillSelected");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Weapon1
	{
		get
		{
			return _weapons1;
		}
		set
		{
			if (value != _weapons1)
			{
				_weapons1 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Weapons1");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<BindingListStringItem> Weapon1Name
	{
		get
		{
			return _weapon1_name;
		}
		set
		{
			if (value != _weapon1_name)
			{
				_weapon1_name = value;
				((ViewModel)this).OnPropertyChanged("Weapon1Name");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Weapon2
	{
		get
		{
			return _weapons2;
		}
		set
		{
			if (value != _weapons2)
			{
				_weapons2 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Weapons2");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Weapon3
	{
		get
		{
			return _weapons3;
		}
		set
		{
			if (value != _weapons3)
			{
				_weapons3 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Weapons3");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Weapon4
	{
		get
		{
			return _weapons4;
		}
		set
		{
			if (value != _weapons4)
			{
				_weapons4 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Weapons4");
			}
		}
	}

	public MBBindingList<BindingListStringItem> Weapon2Name
	{
		get
		{
			return _weapon2_name;
		}
		set
		{
			if (value != _weapon2_name)
			{
				_weapon2_name = value;
				((ViewModel)this).OnPropertyChanged("Weapon2Name");
			}
		}
	}

	public MBBindingList<BindingListStringItem> Weapon3Name
	{
		get
		{
			return _weapon3_name;
		}
		set
		{
			if (value != _weapon3_name)
			{
				_weapon3_name = value;
				((ViewModel)this).OnPropertyChanged("Weapon3Name");
			}
		}
	}

	public MBBindingList<BindingListStringItem> Weapon4Name
	{
		get
		{
			return _weapon4_name;
		}
		set
		{
			if (value != _weapon4_name)
			{
				_weapon4_name = value;
				((ViewModel)this).OnPropertyChanged("Weapon4Name");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Mount
	{
		get
		{
			return _mount;
		}
		set
		{
			if (value != _mount)
			{
				_mount = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Mount");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Harness
	{
		get
		{
			return _harness;
		}
		set
		{
			if (value != _harness)
			{
				_harness = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Harness");
			}
		}
	}

	public MBBindingList<BindingListStringItem> MountName
	{
		get
		{
			return _mount_name;
		}
		set
		{
			if (value != _mount_name)
			{
				_mount_name = value;
				((ViewModel)this).OnPropertyChanged("MountName");
			}
		}
	}

	public MBBindingList<BindingListStringItem> HarnessName
	{
		get
		{
			return _harness_name;
		}
		set
		{
			if (value != _harness_name)
			{
				_harness_name = value;
				((ViewModel)this).OnPropertyChanged("HarnessName");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Helmet
	{
		get
		{
			return _helmet;
		}
		set
		{
			if (value != _helmet)
			{
				_helmet = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Helmet");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Cape
	{
		get
		{
			return _cape;
		}
		set
		{
			if (value != _cape)
			{
				_cape = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Cape");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Chest
	{
		get
		{
			return _chest;
		}
		set
		{
			if (value != _chest)
			{
				_chest = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Chest");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Gloves
	{
		get
		{
			return _gloves;
		}
		set
		{
			if (value != _gloves)
			{
				_gloves = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Gloves");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> Boots
	{
		get
		{
			return _boots;
		}
		set
		{
			if (value != _boots)
			{
				_boots = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Boots");
			}
		}
	}

	public MBBindingList<BindingListStringItem> HelmetName
	{
		get
		{
			return _helmet_name;
		}
		set
		{
			if (value != _helmet_name)
			{
				_helmet_name = value;
				((ViewModel)this).OnPropertyChanged("HelmetName");
			}
		}
	}

	public MBBindingList<BindingListStringItem> CapeName
	{
		get
		{
			return _cape_name;
		}
		set
		{
			if (value != _cape_name)
			{
				_cape_name = value;
				((ViewModel)this).OnPropertyChanged("CapeName");
			}
		}
	}

	public MBBindingList<BindingListStringItem> ChestName
	{
		get
		{
			return _chest_name;
		}
		set
		{
			if (value != _chest_name)
			{
				_chest_name = value;
				((ViewModel)this).OnPropertyChanged("ChestName");
			}
		}
	}

	public MBBindingList<BindingListStringItem> GlovesName
	{
		get
		{
			return _gloves_name;
		}
		set
		{
			if (value != _gloves_name)
			{
				_gloves_name = value;
				((ViewModel)this).OnPropertyChanged("GlovesName");
			}
		}
	}

	public MBBindingList<BindingListStringItem> BootsName
	{
		get
		{
			return _boots_name;
		}
		set
		{
			if (value != _boots_name)
			{
				_boots_name = value;
				((ViewModel)this).OnPropertyChanged("BootsName");
			}
		}
	}

	[DataSourceProperty]
	public bool HasMount
	{
		get
		{
			return _hasMount;
		}
		set
		{
			if (value != _hasMount)
			{
				_hasMount = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "HasMount");
			}
		}
	}

	[DataSourceProperty]
	public string Gold
	{
		get
		{
			return _gold;
		}
		set
		{
			if (value != _gold)
			{
				_gold = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Gold");
			}
		}
	}

	public void ModifyCharacter(string name)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		createMyWarbandBaseDatas.Name = ((object)new TextObject(name, (Dictionary<string, object>)null)).ToString();
		Updata();
	}

	public void ExecuteChangeClanName()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		GameTexts.SetVariable("MAX_LETTER_COUNT", 50);
		GameTexts.SetVariable("MIN_LETTER_COUNT", 1);
		TextObject val = new TextObject("{=strCustomTroopSystemVM001}Change The name Of Troops", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM002}Done", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strCustomTroopSystemVM003}Cancel", (Dictionary<string, object>)null);
		InformationManager.ShowTextInquiry(new TextInquiryData(((object)val).ToString(), ((object)val).ToString(), true, true, ((object)val2).ToString(), ((object)val3).ToString(), (Action<string>)delegate(string name)
		{
			ModifyCharacter(name);
		}, (Action)null, false, (Func<string, Tuple<bool, string>>)null, "", ""), false, false);
	}

	public void Updata()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected O, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected O, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected O, but got Unknown
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected O, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Expected O, but got Unknown
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Expected O, but got Unknown
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Expected O, but got Unknown
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Expected O, but got Unknown
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Expected O, but got Unknown
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Expected O, but got Unknown
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Expected O, but got Unknown
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Expected O, but got Unknown
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Expected O, but got Unknown
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Expected O, but got Unknown
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Expected O, but got Unknown
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Expected O, but got Unknown
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Expected O, but got Unknown
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Expected O, but got Unknown
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Expected O, but got Unknown
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Expected O, but got Unknown
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Expected O, but got Unknown
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbe: Expected O, but got Unknown
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Expected O, but got Unknown
		Name = createMyWarbandBaseDatas.Name;
		Character = new CharacterViewModel((StanceTypes)0);
		Character.FillFrom((BasicCharacterObject)(object)createMyWarbandBaseDatas.CharacterObjectValue, -1);
		EquipmentText = "装备";
		SkillText = "技能";
		((Collection<CharacterObject>)(object)CharacterObjectEnable).Add(createMyWarbandBaseDatas.CharacterObjectValue);
		((Collection<CharacterObject>)(object)CharacterObjectEnable).Add(createMyWarbandBaseDatas.CharacterObjectValue);
		((Collection<CharacterObject>)(object)CharacterObjectEnable).Add(createMyWarbandBaseDatas.CharacterObjectValue);
		Vec2 desktopResolution = Screen.DesktopResolution;
		Percentage = ((Vec2)(ref desktopResolution)).Y * percentage;
		desktopResolution = Screen.DesktopResolution;
		Percentage2 = ((Vec2)(ref desktopResolution)).Y * (1f - percentage);
		desktopResolution = Screen.DesktopResolution;
		WidthPercentage = ((Vec2)(ref desktopResolution)).X * (1f / Widthpercentage);
		PlayerCanChangeClanName = true;
		AttributeText = "属性";
		SkillPoints = createMyWarbandBaseDatas.SkillPoints.ToString();
		Gold = createMyWarbandBaseDatas.Gold.ToString();
		CalculateSoldierPrice();
		Skills = new MBBindingList<EncyclopediaSkillVM>();
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.OneHanded, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.OneHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.TwoHanded, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.TwoHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Polearm, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Polearm)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Bow, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Bow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Crossbow, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Crossbow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Throwing, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Throwing)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Riding, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Riding)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Athletics, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Athletics)));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon1).Clear();
		Weapon1 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon = Weapon1;
		EquipmentElement val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)0];
		((Collection<CharacterEquipmentItemVM>)(object)weapon).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)Weapon1Name).Clear();
		Weapon1Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon1Name = Weapon1Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)0];
		object obj;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)0];
			obj = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon1Name).Add(new BindingListStringItem("武器 1 : " + (string)obj));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon2).Clear();
		Weapon2 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon2 = Weapon2;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)1];
		((Collection<CharacterEquipmentItemVM>)(object)weapon2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)Weapon2Name).Clear();
		Weapon2Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon2Name = Weapon2Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)1];
		object obj2;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)1];
			obj2 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj2 = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon2Name).Add(new BindingListStringItem("武器 2 : " + (string)obj2));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon3).Clear();
		Weapon3 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon3 = Weapon3;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)2];
		((Collection<CharacterEquipmentItemVM>)(object)weapon3).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)Weapon3Name).Clear();
		Weapon3Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon3Name = Weapon3Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)2];
		object obj3;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)2];
			obj3 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj3 = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon3Name).Add(new BindingListStringItem("武器 3 : " + (string)obj3));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon4).Clear();
		Weapon4 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon4 = Weapon4;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)3];
		((Collection<CharacterEquipmentItemVM>)(object)weapon4).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)Weapon4Name).Clear();
		Weapon4Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon4Name = Weapon4Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)3];
		object obj4;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)3];
			obj4 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj4 = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon4Name).Add(new BindingListStringItem("武器 4 : " + (string)obj4));
		((Collection<CharacterEquipmentItemVM>)(object)Mount).Clear();
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount = Mount;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)MountName).Clear();
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName = MountName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		object obj5;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
			obj5 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj5 = "空";
		}
		((Collection<BindingListStringItem>)(object)mountName).Add(new BindingListStringItem("坐骑 : " + (string)obj5));
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		HasMount = ((EquipmentElement)(ref val)).Item != null;
		((Collection<CharacterEquipmentItemVM>)(object)Helmet).Clear();
		Helmet = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> helmet = Helmet;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)5];
		((Collection<CharacterEquipmentItemVM>)(object)helmet).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)HelmetName).Clear();
		HelmetName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> helmetName = HelmetName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)5];
		object obj6;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)5];
			obj6 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj6 = "空";
		}
		((Collection<BindingListStringItem>)(object)helmetName).Add(new BindingListStringItem("头盔 : " + (string)obj6));
		((Collection<CharacterEquipmentItemVM>)(object)Cape).Clear();
		Cape = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> cape = Cape;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)9];
		((Collection<CharacterEquipmentItemVM>)(object)cape).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)CapeName).Clear();
		CapeName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> capeName = CapeName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)9];
		object obj7;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)9];
			obj7 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj7 = "空";
		}
		((Collection<BindingListStringItem>)(object)capeName).Add(new BindingListStringItem("披肩 : " + (string)obj7));
		((Collection<CharacterEquipmentItemVM>)(object)Chest).Clear();
		Chest = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> chest = Chest;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)6];
		((Collection<CharacterEquipmentItemVM>)(object)chest).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)ChestName).Clear();
		ChestName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> chestName = ChestName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)6];
		object obj8;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)6];
			obj8 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj8 = "空";
		}
		((Collection<BindingListStringItem>)(object)chestName).Add(new BindingListStringItem("胸甲 : " + (string)obj8));
		((Collection<CharacterEquipmentItemVM>)(object)Gloves).Clear();
		Gloves = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> gloves = Gloves;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)8];
		((Collection<CharacterEquipmentItemVM>)(object)gloves).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)GlovesName).Clear();
		GlovesName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> glovesName = GlovesName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)8];
		object obj9;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)8];
			obj9 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj9 = "空";
		}
		((Collection<BindingListStringItem>)(object)glovesName).Add(new BindingListStringItem("手套 : " + (string)obj9));
		((Collection<CharacterEquipmentItemVM>)(object)Boots).Clear();
		Boots = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> boots = Boots;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)7];
		((Collection<CharacterEquipmentItemVM>)(object)boots).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)BootsName).Clear();
		BootsName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> bootsName = BootsName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)7];
		object obj10;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)7];
			obj10 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj10 = "空";
		}
		((Collection<BindingListStringItem>)(object)bootsName).Add(new BindingListStringItem("鞋子 : " + (string)obj10));
		((Collection<CharacterEquipmentItemVM>)(object)Mount).Clear();
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount2 = Mount;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)MountName).Clear();
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName2 = MountName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		object obj11;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
			obj11 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj11 = "空";
		}
		((Collection<BindingListStringItem>)(object)mountName2).Add(new BindingListStringItem("坐骑 : " + (string)obj11));
		((Collection<CharacterEquipmentItemVM>)(object)Harness).Clear();
		Harness = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> harness = Harness;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)11];
		((Collection<CharacterEquipmentItemVM>)(object)harness).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		((Collection<BindingListStringItem>)(object)HarnessName).Clear();
		HarnessName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> harnessName = HarnessName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)11];
		object obj12;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)11];
			obj12 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj12 = "空";
		}
		((Collection<BindingListStringItem>)(object)harnessName).Add(new BindingListStringItem("马具: " + (string)obj12));
	}

	public CreateMyWarbandBaseVM(string id)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected O, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Expected O, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected O, but got Unknown
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Expected O, but got Unknown
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Expected O, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Expected O, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Expected O, but got Unknown
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Expected O, but got Unknown
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Expected O, but got Unknown
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Expected O, but got Unknown
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Expected O, but got Unknown
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Expected O, but got Unknown
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Expected O, but got Unknown
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Expected O, but got Unknown
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Expected O, but got Unknown
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Expected O, but got Unknown
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Expected O, but got Unknown
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Expected O, but got Unknown
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Expected O, but got Unknown
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Expected O, but got Unknown
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Expected O, but got Unknown
		createMyWarbandBaseDatas = CreateMywarbandBaseDataList.Select(id);
		Name = createMyWarbandBaseDatas.Name;
		Character = new CharacterViewModel((StanceTypes)0);
		Character.FillFrom((BasicCharacterObject)(object)createMyWarbandBaseDatas.CharacterObjectValue, -1);
		((Collection<CharacterObject>)(object)CharacterObjectEnable).Add(createMyWarbandBaseDatas.CharacterObjectValue);
		((Collection<CharacterObject>)(object)CharacterObjectEnable).Add(createMyWarbandBaseDatas.CharacterObjectValue);
		((Collection<CharacterObject>)(object)CharacterObjectEnable).Add(createMyWarbandBaseDatas.CharacterObjectValue);
		EquipmentText = "装备";
		SkillText = "技能";
		SkillPoints = createMyWarbandBaseDatas.SkillPoints.ToString();
		Gold = createMyWarbandBaseDatas.Gold.ToString();
		CalculateSoldierPrice();
		Vec2 desktopResolution = Screen.DesktopResolution;
		Percentage = ((Vec2)(ref desktopResolution)).Y * percentage;
		desktopResolution = Screen.DesktopResolution;
		Percentage2 = ((Vec2)(ref desktopResolution)).Y * (1f - percentage);
		desktopResolution = Screen.DesktopResolution;
		WidthPercentage = ((Vec2)(ref desktopResolution)).X * (1f / Widthpercentage);
		PlayerCanChangeClanName = true;
		AttributeText = "属性";
		Skills = new MBBindingList<EncyclopediaSkillVM>();
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.OneHanded, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.OneHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.TwoHanded, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.TwoHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Polearm, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Polearm)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Bow, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Bow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Crossbow, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Crossbow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Throwing, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Throwing)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Riding, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Riding)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Athletics, ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).GetSkillValue(DefaultSkills.Athletics)));
		Weapon1 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon = Weapon1;
		EquipmentElement val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)0];
		((Collection<CharacterEquipmentItemVM>)(object)weapon).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		Weapon1Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon1Name = Weapon1Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)0];
		object obj;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)0];
			obj = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon1Name).Add(new BindingListStringItem("武器 1 : " + (string)obj));
		Weapon2 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon2 = Weapon2;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)1];
		((Collection<CharacterEquipmentItemVM>)(object)weapon2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		Weapon2Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon2Name = Weapon2Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)1];
		object obj2;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)1];
			obj2 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj2 = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon2Name).Add(new BindingListStringItem("武器 2 : " + (string)obj2));
		Weapon3 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon3 = Weapon3;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)2];
		((Collection<CharacterEquipmentItemVM>)(object)weapon3).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		Weapon3Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon3Name = Weapon3Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)2];
		object obj3;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)2];
			obj3 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj3 = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon3Name).Add(new BindingListStringItem("武器 3 : " + (string)obj3));
		Weapon4 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon4 = Weapon4;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)3];
		((Collection<CharacterEquipmentItemVM>)(object)weapon4).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		Weapon4Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon4Name = Weapon4Name;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)3];
		object obj4;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)3];
			obj4 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj4 = "空";
		}
		((Collection<BindingListStringItem>)(object)weapon4Name).Add(new BindingListStringItem("武器 4 : " + (string)obj4));
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount = Mount;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName = MountName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		object obj5;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
			obj5 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj5 = "空";
		}
		((Collection<BindingListStringItem>)(object)mountName).Add(new BindingListStringItem("坐骑 : " + (string)obj5));
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		HasMount = ((EquipmentElement)(ref val)).Item != null;
		Helmet = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> helmet = Helmet;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)5];
		((Collection<CharacterEquipmentItemVM>)(object)helmet).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		HelmetName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> helmetName = HelmetName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)5];
		object obj6;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)5];
			obj6 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj6 = "空";
		}
		((Collection<BindingListStringItem>)(object)helmetName).Add(new BindingListStringItem("头盔 : " + (string)obj6));
		Cape = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> cape = Cape;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)9];
		((Collection<CharacterEquipmentItemVM>)(object)cape).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		CapeName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> capeName = CapeName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)9];
		object obj7;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)9];
			obj7 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj7 = "空";
		}
		((Collection<BindingListStringItem>)(object)capeName).Add(new BindingListStringItem("披肩 : " + (string)obj7));
		Chest = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> chest = Chest;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)6];
		((Collection<CharacterEquipmentItemVM>)(object)chest).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		ChestName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> chestName = ChestName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)6];
		object obj8;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)6];
			obj8 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj8 = "空";
		}
		((Collection<BindingListStringItem>)(object)chestName).Add(new BindingListStringItem("胸甲 : " + (string)obj8));
		Gloves = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> gloves = Gloves;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)8];
		((Collection<CharacterEquipmentItemVM>)(object)gloves).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		GlovesName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> glovesName = GlovesName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)8];
		object obj9;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)8];
			obj9 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj9 = "空";
		}
		((Collection<BindingListStringItem>)(object)glovesName).Add(new BindingListStringItem("手套 : " + (string)obj9));
		Boots = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> boots = Boots;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)7];
		((Collection<CharacterEquipmentItemVM>)(object)boots).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		BootsName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> bootsName = BootsName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)7];
		object obj10;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)7];
			obj10 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj10 = "空";
		}
		((Collection<BindingListStringItem>)(object)bootsName).Add(new BindingListStringItem("鞋子 : " + (string)obj10));
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount2 = Mount;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName2 = MountName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
		object obj11;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)10];
			obj11 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj11 = "空";
		}
		((Collection<BindingListStringItem>)(object)mountName2).Add(new BindingListStringItem("坐骑 : " + (string)obj11));
		Harness = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> harness = Harness;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)11];
		((Collection<CharacterEquipmentItemVM>)(object)harness).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val)).Item));
		HarnessName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> harnessName = HarnessName;
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)11];
		object obj12;
		if (((EquipmentElement)(ref val)).Item != null)
		{
			val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[(EquipmentIndex)11];
			obj12 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
		}
		else
		{
			obj12 = "空";
		}
		((Collection<BindingListStringItem>)(object)harnessName).Add(new BindingListStringItem("马具: " + (string)obj12));
	}

	public void ExecuteEndHint()
	{
		MBInformationManager.HideInformations();
	}

	public void UpdateSkill(CharacterObject characterObject, SkillObject skillObject, int setlevel)
	{
		bool flag = setlevel > 0;
		MBCharacterSkills val = MBObjectManager.Instance.CreateObject<MBCharacterSkills>(((MBObjectBase)characterObject).StringId);
		if (flag)
		{
			SkillPluAndMinus(val, characterObject, skillObject, setlevel, createMyWarbandBaseDatas.SkillPoints);
		}
		else
		{
			SkillPluAndMinus(val, characterObject, skillObject, setlevel, ((BasicCharacterObject)characterObject).GetSkillValue(skillObject));
		}
		Invoke.SetFieldNotPublicPro(characterObject, "CharacterSkills", val);
	}

	public void SkillPluAndMinus(MBCharacterSkills skills, CharacterObject characterObject, SkillObject skillObject, int setlevel, int value)
	{
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.Crossbow, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.Crossbow));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.Bow, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.Bow));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.Throwing, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.Throwing));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.OneHanded, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.OneHanded));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.TwoHanded, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.TwoHanded));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.Polearm, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.Polearm));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.Riding, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.Riding));
		((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(DefaultSkills.Athletics, ((BasicCharacterObject)characterObject).GetSkillValue(DefaultSkills.Athletics));
		if (value != 0)
		{
			if ((Input.IsKeyDown((InputKey)29) || Input.IsKeyDown((InputKey)157)) && value > Math.Abs(setlevel * 100))
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)characterObject).GetSkillValue(skillObject) + setlevel * 100);
				createMyWarbandBaseDatas.SkillPoints -= setlevel * 100;
			}
			else if ((Input.IsKeyDown((InputKey)42) || Input.IsKeyDown((InputKey)54)) && value > Math.Abs(setlevel * 5))
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)characterObject).GetSkillValue(skillObject) + setlevel * 5);
				createMyWarbandBaseDatas.SkillPoints -= setlevel * 5;
			}
			else if (value >= Math.Abs(setlevel))
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)characterObject).GetSkillValue(skillObject) + setlevel);
				createMyWarbandBaseDatas.SkillPoints -= setlevel;
			}
		}
	}

	private static bool isRanged(CharacterObject character)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		for (int i = 0; i < 4; i++)
		{
			EquipmentElement val = ((BasicCharacterObject)character).Equipment[i];
			ItemObject item = ((EquipmentElement)(ref val)).Item;
			if (item != null && ((int)item.ItemType == 8 || (int)item.ItemType == 9))
			{
				return true;
			}
		}
		return false;
	}

	public void SetGroup(CharacterObject character)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		EquipmentElement val;
		if (isRanged(character))
		{
			val = ((BasicCharacterObject)character).Equipment[10];
			if (((EquipmentElement)(ref val)).Item != null)
			{
				typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(character, (object)(FormationClass)3, null);
				((BasicCharacterObject)character).DefaultFormationGroup = 3;
				Invoke.SetFieldNotPublicPro(character, "_isMounted", true);
				Invoke.SetFieldNotPublicPro(character, "_isRanged", true);
				return;
			}
		}
		val = ((BasicCharacterObject)createMyWarbandBaseDatas.CharacterObjectValue).Equipment[10];
		if (((EquipmentElement)(ref val)).Item != null)
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(character, (object)(FormationClass)2, null);
			((BasicCharacterObject)character).DefaultFormationGroup = 2;
			Invoke.SetFieldNotPublicPro(character, "_isMounted", true);
			Invoke.SetFieldNotPublicPro(character, "_isRanged", false);
		}
		else if (isRanged(character))
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(character, (object)(FormationClass)1, null);
			((BasicCharacterObject)character).DefaultFormationGroup = 1;
			Invoke.SetFieldNotPublicPro(character, "_isMounted", false);
			Invoke.SetFieldNotPublicPro(character, "_isRanged", true);
		}
		else
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(character, (object)(FormationClass)0, null);
			((BasicCharacterObject)character).DefaultFormationGroup = 0;
			Invoke.SetFieldNotPublicPro(character, "_isMounted", false);
			Invoke.SetFieldNotPublicPro(character, "_isRanged", false);
		}
	}

	public void Recruit()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		SetGroup(createMyWarbandBaseDatas.CharacterObjectValue);
		if (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount != 0)
		{
			InformationManager.ShowTextInquiry(new TextInquiryData("请输入您需要招兵的数量", "剩余可招兵数量：" + (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount) + " 每个兵所花钱数：" + Gold, true, true, "确定", "取消", (Action<string>)delegate(string s)
			{
				//IL_017e: Unknown result type (might be due to invalid IL or missing references)
				//IL_018f: Expected O, but got Unknown
				//IL_0161: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Expected O, but got Unknown
				//IL_0108: Unknown result type (might be due to invalid IL or missing references)
				//IL_0119: Expected O, but got Unknown
				//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fd: Expected O, but got Unknown
				int result = 0;
				if (int.TryParse(s, out result))
				{
					if (Hero.MainHero.Gold > int.Parse(Gold) * result)
					{
						if (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount >= result)
						{
							Hero mainHero = Hero.MainHero;
							mainHero.Gold -= int.Parse(Gold) * result;
							Hero.MainHero.PartyBelongedTo.AddElementToMemberRoster(createMyWarbandBaseDatas.CharacterObjectValue, int.Parse(s), false);
							MBInformationManager.AddQuickInformation(new TextObject("招聘成功，招聘了：" + int.Parse(s) + "个兵。花费：" + int.Parse(Gold) * result + "元", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
						}
						else
						{
							MBInformationManager.AddQuickInformation(new TextObject("您输入的招兵数量大于您部队的上限", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
						}
					}
					else
					{
						MBInformationManager.AddQuickInformation(new TextObject("您的钱不够招这么多兵,剩余钱数:" + Hero.MainHero.Gold + "剩余钱可招聘人数：" + Hero.MainHero.Gold / int.Parse(Gold), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
					}
				}
				else
				{
					MBInformationManager.AddQuickInformation(new TextObject("请您输入数字", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
				}
			}, (Action)null, false, (Func<string, Tuple<bool, string>>)null, "", ""), false, false);
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("您当前已经招满兵啦", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void Close()
	{
		SetGroup(createMyWarbandBaseDatas.CharacterObjectValue);
		CreateMyWarbandDatas.createMyWarbandCharacterObject1.ADD("CreateMyWarband", new CreateMyWarbandCharacterObject(CreateMywarbandBaseDataList.Select("CreateMyWarband").CharacterObjectValue));
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)this);
		ScreenManager.PopScreen();
	}

	public void OneHandPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.OneHanded, 1);
		Updata();
	}

	public void OneHandMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.OneHanded, -1);
		Updata();
	}

	public void TwoHandPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.TwoHanded, 1);
		Updata();
	}

	public void TwoHandMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.TwoHanded, -1);
		Updata();
	}

	public void PolearmPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Polearm, 1);
		Updata();
	}

	public void PolearmMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Polearm, -1);
		Updata();
	}

	public void BowPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Bow, 1);
		Updata();
	}

	public void BowMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Bow, -1);
		Updata();
	}

	public void CrossbowPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Crossbow, 1);
		Updata();
	}

	public void CrossbowMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Crossbow, -1);
		Updata();
	}

	public void ThrowingPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Throwing, 1);
		Updata();
	}

	public void ThrowingMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Throwing, -1);
		Updata();
	}

	public void RidingPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Riding, 1);
		Updata();
	}

	public void RidingMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Riding, -1);
		Updata();
	}

	public void AthleticsPlus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Athletics, 1);
		Updata();
	}

	public void AthleticsMinus()
	{
		UpdateSkill(createMyWarbandBaseDatas.CharacterObjectValue, DefaultSkills.Athletics, -1);
		Updata();
	}

	public void CalculateSoldierPrice()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		CharacterObject characterObjectValue = createMyWarbandBaseDatas.CharacterObjectValue;
		List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)characterObjectValue).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
		foreach (Equipment item in list)
		{
			num2++;
			EquipmentElement[] array = (EquipmentElement[])Invoke.GetFieldNotPublicPro(item, "_itemSlots");
			EquipmentElement[] array2 = array;
			for (int num3 = 0; num3 < array2.Length; num3++)
			{
				EquipmentElement val = array2[num3];
				if (!((EquipmentElement)(ref val)).IsEmpty)
				{
					num += ((EquipmentElement)(ref val)).Item.Value;
				}
			}
		}
		if (num != 0)
		{
			Gold = (num / 100 / num2).ToString();
		}
	}

	public void ChangeWep1()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)0, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeWep2()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)1, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeWep3()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)2, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeWep4()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)3, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeHelmet()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)5, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeCape()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)9, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeChestArmor()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)6, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeGloves()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)8, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeBoots()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)7, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeMount()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)10, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void ChangeHarness()
	{
		CreateMyWarbandBaseBehaviors.UpgradeGear((EquipmentIndex)11, createMyWarbandBaseDatas.CharacterObjectValue);
		CalculateSoldierPrice();
	}

	public void SetSelectedCategory(int index)
	{
		switch (index)
		{
		case 0:
			IsEquipmentSelected = true;
			IsSkillSelected = false;
			break;
		case 1:
			IsEquipmentSelected = false;
			IsSkillSelected = true;
			break;
		}
	}
}
