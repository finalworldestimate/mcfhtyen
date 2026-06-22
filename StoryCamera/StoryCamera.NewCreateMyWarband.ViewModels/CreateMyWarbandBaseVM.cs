using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using StoryCamera.NewCreateMyWarband.Globals;
using StoryCamera.NewCreateMyWarband.Harmony;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.Screens;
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

namespace StoryCamera.NewCreateMyWarband.ViewModels;

public class CreateMyWarbandBaseVM : ViewModel
{
	public delegate void setPropertyValue(SkillObject s, int x);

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

	private string _attributeText;

	private MBBindingList<EncyclopediaSkillVM> _skills = new MBBindingList<EncyclopediaSkillVM>();

	private string _skillPoints;

	private string _gold;

	private MBBindingList<UnitViewModel> characterObjectEnable = new MBBindingList<UnitViewModel>();

	private string _customTroopSelectBranch;

	private string _customTroopLevelString;

	private string _customTroopNameString;

	private string _customTroopCompleteString;

	private string _customTroopHireString;

	private string _customTroopWeaponString;

	private string _customTroopChangeString;

	private string _customTroopMountString;

	private string _customTroopArmorString;

	private string _customTroopIncreaseString;

	private string _customTroopDecreaseString;

	private string _customTroopSkillPoints;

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

	public MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	[DataSourceProperty]
	public MBBindingList<UnitViewModel> CharacterObjectEnable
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
	public string CustomTroopSelectBranch
	{
		get
		{
			return _customTroopSelectBranch;
		}
		set
		{
			if (value != _customTroopSelectBranch)
			{
				_customTroopSelectBranch = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopSelectBranch");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopLevelString
	{
		get
		{
			return _customTroopLevelString;
		}
		set
		{
			if (value != _customTroopLevelString)
			{
				_customTroopLevelString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopLevelString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopNameString
	{
		get
		{
			return _customTroopNameString;
		}
		set
		{
			if (value != _customTroopNameString)
			{
				_customTroopNameString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopNameString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopCompleteString
	{
		get
		{
			return _customTroopCompleteString;
		}
		set
		{
			if (value != _customTroopCompleteString)
			{
				_customTroopCompleteString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopCompleteString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopHireString
	{
		get
		{
			return _customTroopHireString;
		}
		set
		{
			if (value != _customTroopHireString)
			{
				_customTroopHireString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopHireString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopWeaponString
	{
		get
		{
			return _customTroopWeaponString;
		}
		set
		{
			if (value != _customTroopWeaponString)
			{
				_customTroopWeaponString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopWeaponString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopChangeString
	{
		get
		{
			return _customTroopChangeString;
		}
		set
		{
			if (value != _customTroopChangeString)
			{
				_customTroopChangeString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopChangeString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopMountString
	{
		get
		{
			return _customTroopMountString;
		}
		set
		{
			if (value != _customTroopMountString)
			{
				_customTroopMountString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopMountString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopArmorString
	{
		get
		{
			return _customTroopArmorString;
		}
		set
		{
			if (value != _customTroopArmorString)
			{
				_customTroopArmorString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopArmorString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopIncreaseString
	{
		get
		{
			return _customTroopIncreaseString;
		}
		set
		{
			if (value != _customTroopIncreaseString)
			{
				_customTroopIncreaseString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopIncreaseString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopDecreaseString
	{
		get
		{
			return _customTroopDecreaseString;
		}
		set
		{
			if (value != _customTroopDecreaseString)
			{
				_customTroopDecreaseString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopDecreaseString");
			}
		}
	}

	[DataSourceProperty]
	public string CustomTroopSkillPoints
	{
		get
		{
			return _customTroopSkillPoints;
		}
		set
		{
			if (value != _customTroopSkillPoints)
			{
				_customTroopSkillPoints = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CustomTroopSkillPoints");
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

	public void Examination()
	{
		((Collection<UnitViewModel>)(object)characterObjectEnable).Clear();
		foreach (MyWarbandUnitBase item in GlobalsDatas.MyWarbandUnitBase)
		{
			if (item.EnableJudge())
			{
				((Collection<UnitViewModel>)(object)characterObjectEnable).Add(new UnitViewModel(item, this));
				item.IsCharacterObjectUpdata();
			}
		}
	}

	public void ModifyCharacter(string name)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		MyWarbandUnitBase.Name = ((object)new TextObject(name, (Dictionary<string, object>)null)).ToString();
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
		TextObject val = new TextObject("{=strCustomTroopSystemVM001}Change the name of troops", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM002}Done", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strCustomTroopSystemVM003}Cancel", (Dictionary<string, object>)null);
		InformationManager.ShowTextInquiry(new TextInquiryData(((object)val).ToString(), ((object)val).ToString(), true, true, ((object)val2).ToString(), ((object)val3).ToString(), (Action<string>)delegate(string name)
		{
			ModifyCharacter(name);
		}, (Action)null, false, (Func<string, Tuple<bool, string>>)null, "", ""), false, false);
	}

	public void Updata()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected O, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected O, but got Unknown
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected O, but got Unknown
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected O, but got Unknown
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected O, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Expected O, but got Unknown
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Expected O, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Expected O, but got Unknown
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Expected O, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Expected O, but got Unknown
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Expected O, but got Unknown
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected O, but got Unknown
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Expected O, but got Unknown
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Expected O, but got Unknown
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Expected O, but got Unknown
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Expected O, but got Unknown
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0935: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Expected O, but got Unknown
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Expected O, but got Unknown
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Expected O, but got Unknown
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Expected O, but got Unknown
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Expected O, but got Unknown
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Expected O, but got Unknown
		//IL_0ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Expected O, but got Unknown
		//IL_0bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Expected O, but got Unknown
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Expected O, but got Unknown
		//IL_0cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d16: Expected O, but got Unknown
		Examination();
		Name = MyWarbandUnitBase.Name;
		Character = new CharacterViewModel((StanceTypes)0);
		Character.FillFrom((BasicCharacterObject)(object)MyWarbandUnitBase.CharacterObject, -1);
		TextObject val = new TextObject("{=strCustomTroopSystemVM004}Equipment", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM005}Skills", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strCustomTroopSystemVM006}Attribute", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strCustomTroopSystemVM007}Weapon 1 : ", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strCustomTroopSystemVM008}Weapon 2 : ", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strCustomTroopSystemVM009}Weapon 3 : ", (Dictionary<string, object>)null);
		TextObject val7 = new TextObject("{=strCustomTroopSystemVM010}Weapon 4 : ", (Dictionary<string, object>)null);
		TextObject val8 = new TextObject("{=strCustomTroopSystemVM011}Mount : ", (Dictionary<string, object>)null);
		TextObject val9 = new TextObject("{=strCustomTroopSystemVM012}Head Armor : ", (Dictionary<string, object>)null);
		TextObject val10 = new TextObject("{=strCustomTroopSystemVM013}Cape : ", (Dictionary<string, object>)null);
		TextObject val11 = new TextObject("{=strCustomTroopSystemVM014}Body Armor : ", (Dictionary<string, object>)null);
		TextObject val12 = new TextObject("{=strCustomTroopSystemVM015}Hand Armor : ", (Dictionary<string, object>)null);
		TextObject val13 = new TextObject("{=strCustomTroopSystemVM016}Foot Armor : ", (Dictionary<string, object>)null);
		TextObject val14 = new TextObject("{=strCustomTroopSystemVM017}Horse Harness : ", (Dictionary<string, object>)null);
		TextObject val15 = new TextObject("{=strCustomTroopSystemVM018}Nothing", (Dictionary<string, object>)null);
		EquipmentText = ((object)val).ToString();
		SkillText = ((object)val2).ToString();
		Vec2 desktopResolution = Screen.DesktopResolution;
		Percentage = ((Vec2)(ref desktopResolution)).Y * percentage;
		desktopResolution = Screen.DesktopResolution;
		Percentage2 = ((Vec2)(ref desktopResolution)).Y * (1f - percentage);
		desktopResolution = Screen.DesktopResolution;
		WidthPercentage = ((Vec2)(ref desktopResolution)).X * (1f / Widthpercentage);
		PlayerCanChangeClanName = true;
		AttributeText = ((object)val3).ToString();
		SkillPoints = MyWarbandUnitBase.SkillPoints.ToString();
		Gold = "0";
		CalculateSoldierPrice();
		Skills = new MBBindingList<EncyclopediaSkillVM>();
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.OneHanded, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.OneHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.TwoHanded, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.TwoHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Polearm, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Polearm)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Bow, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Bow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Crossbow, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Crossbow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Throwing, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Throwing)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Riding, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Riding)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Athletics, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Athletics)));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon1).Clear();
		Weapon1 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon = Weapon1;
		EquipmentElement val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)0];
		((Collection<CharacterEquipmentItemVM>)(object)weapon).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)Weapon1Name).Clear();
		Weapon1Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon1Name = Weapon1Name;
		string text = ((object)val4).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)0];
		string text2;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)0];
			text2 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text2 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon1Name).Add(new BindingListStringItem(text + text2));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon2).Clear();
		Weapon2 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon2 = Weapon2;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)1];
		((Collection<CharacterEquipmentItemVM>)(object)weapon2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)Weapon2Name).Clear();
		Weapon2Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon2Name = Weapon2Name;
		string text3 = ((object)val5).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)1];
		string text4;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)1];
			text4 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text4 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon2Name).Add(new BindingListStringItem(text3 + text4));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon3).Clear();
		Weapon3 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon3 = Weapon3;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)2];
		((Collection<CharacterEquipmentItemVM>)(object)weapon3).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)Weapon3Name).Clear();
		Weapon3Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon3Name = Weapon3Name;
		string text5 = ((object)val6).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)2];
		string text6;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)2];
			text6 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text6 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon3Name).Add(new BindingListStringItem(text5 + text6));
		((Collection<CharacterEquipmentItemVM>)(object)Weapon4).Clear();
		Weapon4 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon4 = Weapon4;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)3];
		((Collection<CharacterEquipmentItemVM>)(object)weapon4).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)Weapon4Name).Clear();
		Weapon4Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon4Name = Weapon4Name;
		string text7 = ((object)val7).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)3];
		string text8;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)3];
			text8 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text8 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon4Name).Add(new BindingListStringItem(text7 + text8));
		((Collection<CharacterEquipmentItemVM>)(object)Mount).Clear();
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount = Mount;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)MountName).Clear();
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName = MountName;
		string text9 = ((object)val8).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		string text10;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
			text10 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text10 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)mountName).Add(new BindingListStringItem(text9 + text10));
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		HasMount = ((EquipmentElement)(ref val16)).Item != null;
		((Collection<CharacterEquipmentItemVM>)(object)Helmet).Clear();
		Helmet = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> helmet = Helmet;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)5];
		((Collection<CharacterEquipmentItemVM>)(object)helmet).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)HelmetName).Clear();
		HelmetName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> helmetName = HelmetName;
		string text11 = ((object)val9).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)5];
		string text12;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)5];
			text12 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text12 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)helmetName).Add(new BindingListStringItem(text11 + text12));
		((Collection<CharacterEquipmentItemVM>)(object)Cape).Clear();
		Cape = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> cape = Cape;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)9];
		((Collection<CharacterEquipmentItemVM>)(object)cape).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)CapeName).Clear();
		CapeName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> capeName = CapeName;
		string text13 = ((object)val10).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)9];
		string text14;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)9];
			text14 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text14 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)capeName).Add(new BindingListStringItem(text13 + text14));
		((Collection<CharacterEquipmentItemVM>)(object)Chest).Clear();
		Chest = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> chest = Chest;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)6];
		((Collection<CharacterEquipmentItemVM>)(object)chest).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)ChestName).Clear();
		ChestName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> chestName = ChestName;
		string text15 = ((object)val11).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)6];
		string text16;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)6];
			text16 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text16 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)chestName).Add(new BindingListStringItem(text15 + text16));
		((Collection<CharacterEquipmentItemVM>)(object)Gloves).Clear();
		Gloves = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> gloves = Gloves;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)8];
		((Collection<CharacterEquipmentItemVM>)(object)gloves).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)GlovesName).Clear();
		GlovesName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> glovesName = GlovesName;
		string text17 = ((object)val12).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)8];
		string text18;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)8];
			text18 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text18 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)glovesName).Add(new BindingListStringItem(text17 + text18));
		((Collection<CharacterEquipmentItemVM>)(object)Boots).Clear();
		Boots = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> boots = Boots;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)7];
		((Collection<CharacterEquipmentItemVM>)(object)boots).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)BootsName).Clear();
		BootsName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> bootsName = BootsName;
		string text19 = ((object)val13).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)7];
		string text20;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)7];
			text20 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text20 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)bootsName).Add(new BindingListStringItem(text19 + text20));
		((Collection<CharacterEquipmentItemVM>)(object)Mount).Clear();
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount2 = Mount;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)MountName).Clear();
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName2 = MountName;
		string text21 = ((object)val8).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		string text22;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
			text22 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text22 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)mountName2).Add(new BindingListStringItem(text21 + text22));
		((Collection<CharacterEquipmentItemVM>)(object)Harness).Clear();
		Harness = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> harness = Harness;
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)11];
		((Collection<CharacterEquipmentItemVM>)(object)harness).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val16)).Item));
		((Collection<BindingListStringItem>)(object)HarnessName).Clear();
		HarnessName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> harnessName = HarnessName;
		string text23 = ((object)val14).ToString();
		val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)11];
		string text24;
		if (((EquipmentElement)(ref val16)).Item != null)
		{
			val16 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)11];
			text24 = ((object)((EquipmentElement)(ref val16)).Item.Name).ToString();
		}
		else
		{
			text24 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)harnessName).Add(new BindingListStringItem(text23 + text24));
	}

	public CreateMyWarbandBaseVM()
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected O, but got Unknown
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Expected O, but got Unknown
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected O, but got Unknown
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Expected O, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Expected O, but got Unknown
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected O, but got Unknown
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Expected O, but got Unknown
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Expected O, but got Unknown
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Expected O, but got Unknown
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected O, but got Unknown
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Expected O, but got Unknown
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Expected O, but got Unknown
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Expected O, but got Unknown
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Expected O, but got Unknown
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Expected O, but got Unknown
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Expected O, but got Unknown
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Expected O, but got Unknown
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Expected O, but got Unknown
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Expected O, but got Unknown
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Expected O, but got Unknown
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Expected O, but got Unknown
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Expected O, but got Unknown
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Expected O, but got Unknown
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3b: Expected O, but got Unknown
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb7: Expected O, but got Unknown
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Expected O, but got Unknown
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Expected O, but got Unknown
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Expected O, but got Unknown
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Expected O, but got Unknown
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Expected O, but got Unknown
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de5: Expected O, but got Unknown
		Examination();
		MyWarbandUnitBase = GlobalsDatas.MyWarbandUnitBase[0];
		for (int i = 0; i < GlobalsDatas.MyWarbandUnitBase.Count; i++)
		{
			if (((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Level > ((BasicCharacterObject)GlobalsDatas.MyWarbandUnitBase[i].CharacterObject).Level)
			{
				MyWarbandUnitBase = GlobalsDatas.MyWarbandUnitBase[i];
			}
		}
		Name = MyWarbandUnitBase.Name;
		Character = new CharacterViewModel((StanceTypes)0);
		Character.FillFrom((BasicCharacterObject)(object)MyWarbandUnitBase.CharacterObject, -1);
		TextObject val = new TextObject("{=strCustomTroopSystemVM004}Equipment", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM005}Skills", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strCustomTroopSystemVM006}Attribute", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strCustomTroopSystemVM007}Weapon 1 : ", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strCustomTroopSystemVM008}Weapon 2 : ", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strCustomTroopSystemVM009}Weapon 3 : ", (Dictionary<string, object>)null);
		TextObject val7 = new TextObject("{=strCustomTroopSystemVM010}Weapon 4 : ", (Dictionary<string, object>)null);
		TextObject val8 = new TextObject("{=strCustomTroopSystemVM011}Mount : ", (Dictionary<string, object>)null);
		TextObject val9 = new TextObject("{=strCustomTroopSystemVM012}Head Armor : ", (Dictionary<string, object>)null);
		TextObject val10 = new TextObject("{=strCustomTroopSystemVM013}Cape : ", (Dictionary<string, object>)null);
		TextObject val11 = new TextObject("{=strCustomTroopSystemVM014}Body Armor : ", (Dictionary<string, object>)null);
		TextObject val12 = new TextObject("{=strCustomTroopSystemVM015}Hand Armor : ", (Dictionary<string, object>)null);
		TextObject val13 = new TextObject("{=strCustomTroopSystemVM016}Foot Armor : ", (Dictionary<string, object>)null);
		TextObject val14 = new TextObject("{=strCustomTroopSystemVM017}Horse Harness : ", (Dictionary<string, object>)null);
		TextObject val15 = new TextObject("{=strCustomTroopSystemVM018}Nothing", (Dictionary<string, object>)null);
		TextObject val16 = new TextObject("{=strXmlText001}Branch select", (Dictionary<string, object>)null);
		_customTroopSelectBranch = ((object)val16).ToString();
		TextObject val17 = new TextObject("{=strXmlText002}Level:", (Dictionary<string, object>)null);
		_customTroopLevelString = ((object)val17).ToString();
		TextObject val18 = new TextObject("{=strXmlText003}Name:", (Dictionary<string, object>)null);
		_customTroopNameString = ((object)val18).ToString();
		TextObject val19 = new TextObject("{=strXmlText004}Done", (Dictionary<string, object>)null);
		_customTroopCompleteString = ((object)val19).ToString();
		TextObject val20 = new TextObject("{=strXmlText005}Recruit", (Dictionary<string, object>)null);
		_customTroopHireString = ((object)val20).ToString();
		TextObject val21 = new TextObject("{=strXmlText006}Weapon", (Dictionary<string, object>)null);
		_customTroopWeaponString = ((object)val21).ToString();
		TextObject val22 = new TextObject("{=strXmlText007}Change", (Dictionary<string, object>)null);
		_customTroopChangeString = ((object)val22).ToString();
		TextObject val23 = new TextObject("{=strXmlText008}Mount", (Dictionary<string, object>)null);
		_customTroopMountString = ((object)val23).ToString();
		TextObject val24 = new TextObject("{=strXmlText009}Armor", (Dictionary<string, object>)null);
		_customTroopArmorString = ((object)val24).ToString();
		TextObject val25 = new TextObject("{=strXmlText010}Increase", (Dictionary<string, object>)null);
		_customTroopIncreaseString = ((object)val25).ToString();
		TextObject val26 = new TextObject("{=strXmlText011}Decrease", (Dictionary<string, object>)null);
		_customTroopDecreaseString = ((object)val26).ToString();
		TextObject val27 = new TextObject("{=strXmlText012}SkillPoint:", (Dictionary<string, object>)null);
		_customTroopSkillPoints = ((object)val27).ToString();
		EquipmentText = ((object)val).ToString();
		SkillText = ((object)val2).ToString();
		SkillPoints = MyWarbandUnitBase.SkillPoints.ToString();
		Gold = "0";
		CalculateSoldierPrice();
		Vec2 desktopResolution = Screen.DesktopResolution;
		Percentage = ((Vec2)(ref desktopResolution)).Y * percentage;
		desktopResolution = Screen.DesktopResolution;
		Percentage2 = ((Vec2)(ref desktopResolution)).Y * (1f - percentage);
		desktopResolution = Screen.DesktopResolution;
		WidthPercentage = ((Vec2)(ref desktopResolution)).X * (1f / Widthpercentage);
		PlayerCanChangeClanName = true;
		AttributeText = ((object)val3).ToString();
		Skills = new MBBindingList<EncyclopediaSkillVM>();
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.OneHanded, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.OneHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.TwoHanded, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.TwoHanded)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Polearm, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Polearm)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Bow, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Bow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Crossbow, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Crossbow)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Throwing, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Throwing)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Riding, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Riding)));
		((Collection<EncyclopediaSkillVM>)(object)Skills).Add(new EncyclopediaSkillVM(DefaultSkills.Athletics, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(DefaultSkills.Athletics)));
		Weapon1 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon = Weapon1;
		EquipmentElement val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)0];
		((Collection<CharacterEquipmentItemVM>)(object)weapon).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		Weapon1Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon1Name = Weapon1Name;
		string text = ((object)val4).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)0];
		string text2;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)0];
			text2 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text2 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon1Name).Add(new BindingListStringItem(text + text2));
		Weapon2 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon2 = Weapon2;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)1];
		((Collection<CharacterEquipmentItemVM>)(object)weapon2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		Weapon2Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon2Name = Weapon2Name;
		string text3 = ((object)val5).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)1];
		string text4;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)1];
			text4 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text4 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon2Name).Add(new BindingListStringItem(text3 + text4));
		Weapon3 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon3 = Weapon3;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)2];
		((Collection<CharacterEquipmentItemVM>)(object)weapon3).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		Weapon3Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon3Name = Weapon3Name;
		string text5 = ((object)val6).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)2];
		string text6;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)2];
			text6 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text6 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon3Name).Add(new BindingListStringItem(text5 + text6));
		Weapon4 = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> weapon4 = Weapon4;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)3];
		((Collection<CharacterEquipmentItemVM>)(object)weapon4).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		Weapon4Name = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> weapon4Name = Weapon4Name;
		string text7 = ((object)val7).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)3];
		string text8;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)3];
			text8 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text8 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)weapon4Name).Add(new BindingListStringItem(text7 + text8));
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount = Mount;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName = MountName;
		string text9 = ((object)val8).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		string text10;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
			text10 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text10 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)mountName).Add(new BindingListStringItem(text9 + text10));
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		HasMount = ((EquipmentElement)(ref val28)).Item != null;
		Helmet = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> helmet = Helmet;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)5];
		((Collection<CharacterEquipmentItemVM>)(object)helmet).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		HelmetName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> helmetName = HelmetName;
		string text11 = ((object)val9).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)5];
		string text12;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)5];
			text12 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text12 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)helmetName).Add(new BindingListStringItem(text11 + text12));
		Cape = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> cape = Cape;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)9];
		((Collection<CharacterEquipmentItemVM>)(object)cape).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		CapeName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> capeName = CapeName;
		string text13 = ((object)val10).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)9];
		string text14;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)9];
			text14 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text14 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)capeName).Add(new BindingListStringItem(text13 + text14));
		Chest = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> chest = Chest;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)6];
		((Collection<CharacterEquipmentItemVM>)(object)chest).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		ChestName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> chestName = ChestName;
		string text15 = ((object)val11).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)6];
		string text16;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)6];
			text16 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text16 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)chestName).Add(new BindingListStringItem(text15 + text16));
		Gloves = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> gloves = Gloves;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)8];
		((Collection<CharacterEquipmentItemVM>)(object)gloves).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		GlovesName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> glovesName = GlovesName;
		string text17 = ((object)val12).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)8];
		string text18;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)8];
			text18 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text18 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)glovesName).Add(new BindingListStringItem(text17 + text18));
		Boots = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> boots = Boots;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)7];
		((Collection<CharacterEquipmentItemVM>)(object)boots).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		BootsName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> bootsName = BootsName;
		string text19 = ((object)val13).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)7];
		string text20;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)7];
			text20 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text20 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)bootsName).Add(new BindingListStringItem(text19 + text20));
		Mount = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> mount2 = Mount;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		((Collection<CharacterEquipmentItemVM>)(object)mount2).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		MountName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> mountName2 = MountName;
		string text21 = ((object)val8).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
		string text22;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)10];
			text22 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text22 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)mountName2).Add(new BindingListStringItem(text21 + text22));
		Harness = new MBBindingList<CharacterEquipmentItemVM>();
		MBBindingList<CharacterEquipmentItemVM> harness = Harness;
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)11];
		((Collection<CharacterEquipmentItemVM>)(object)harness).Add(new CharacterEquipmentItemVM(((EquipmentElement)(ref val28)).Item));
		HarnessName = new MBBindingList<BindingListStringItem>();
		MBBindingList<BindingListStringItem> harnessName = HarnessName;
		string text23 = ((object)val14).ToString();
		val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)11];
		string text24;
		if (((EquipmentElement)(ref val28)).Item != null)
		{
			val28 = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[(EquipmentIndex)11];
			text24 = ((object)((EquipmentElement)(ref val28)).Item.Name).ToString();
		}
		else
		{
			text24 = ((object)val15).ToString();
		}
		((Collection<BindingListStringItem>)(object)harnessName).Add(new BindingListStringItem(text23 + text24));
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
			SkillPluAndMinus(val, characterObject, skillObject, setlevel, MyWarbandUnitBase.SkillPoints);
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
				MyWarbandUnitBase.SkillPoints -= setlevel * 100;
			}
			else if ((Input.IsKeyDown((InputKey)42) || Input.IsKeyDown((InputKey)54)) && value > Math.Abs(setlevel * 5))
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)characterObject).GetSkillValue(skillObject) + setlevel * 5);
				MyWarbandUnitBase.SkillPoints -= setlevel * 5;
			}
			else if (value >= Math.Abs(setlevel))
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)characterObject).GetSkillValue(skillObject) + setlevel);
				MyWarbandUnitBase.SkillPoints -= setlevel;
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
		val = ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).Equipment[10];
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
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		SetGroup(MyWarbandUnitBase.CharacterObject);
		if (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount != 0)
		{
			TextObject val = new TextObject("{=strCustomTroopSystemVM019}Please enter the number of troops you need", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strCustomTroopSystemVM020}Remaining conscription quantity", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strCustomTroopSystemVM021}; denars each soldier costs", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strCustomTroopSystemVM022}Done", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strCustomTroopSystemVM023}Cancel", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM024 = new TextObject("{=strCustomTroopSystemVM024}The recruitment was successful. You recruited ", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM25 = new TextObject("{=strCustomTroopSystemVM025}soldier", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM26 = new TextObject("{=strCustomTroopSystemVM026}Cost ", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM27 = new TextObject("{=strCustomTroopSystemVM027}denar.", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM29 = new TextObject("{=strCustomTroopSystemVM029}Not enough money to recruit so many soldiers.", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM30 = new TextObject("{=strCustomTroopSystemVM030}Remaining denars:", (Dictionary<string, object>)null);
			TextObject strCustomTroopSystemVM31 = new TextObject("{=strCustomTroopSystemVM031};Number of soldiers that remaining denars can recruit:", (Dictionary<string, object>)null);
			InformationManager.ShowTextInquiry(new TextInquiryData(((object)val).ToString(), ((object)val2).ToString() + (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount) + ((object)val3).ToString() + int.Parse(Gold).SettlementArmyCalculate(), true, true, ((object)val4).ToString(), ((object)val5).ToString(), (Action<string>)delegate(string s)
			{
				//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_0210: Expected O, but got Unknown
				//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f3: Expected O, but got Unknown
				//IL_0150: Unknown result type (might be due to invalid IL or missing references)
				//IL_0161: Expected O, but got Unknown
				//IL_0134: Unknown result type (might be due to invalid IL or missing references)
				//IL_0145: Expected O, but got Unknown
				int result = 0;
				if (int.TryParse(s, out result))
				{
					if (Hero.MainHero.Gold.SettlementArmyCalculate() > int.Parse(Gold).SettlementArmyCalculate() * result)
					{
						if (MobileParty.MainParty.LimitedPartySize - MobileParty.MainParty.MemberRoster.TotalManCount >= result)
						{
							Hero mainHero = Hero.MainHero;
							mainHero.Gold -= int.Parse(Gold).SettlementArmyCalculate() * result;
							Hero.MainHero.PartyBelongedTo.AddElementToMemberRoster(MyWarbandUnitBase.CharacterObject, int.Parse(s), false);
							MBInformationManager.AddQuickInformation(new TextObject(((object)strCustomTroopSystemVM024).ToString() + int.Parse(s) + ((object)strCustomTroopSystemVM25).ToString() + ((object)strCustomTroopSystemVM26).ToString() + int.Parse(Gold).SettlementArmyCalculate() * result + ((object)strCustomTroopSystemVM27).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
						}
						else
						{
							MBInformationManager.AddQuickInformation(new TextObject("{=strCustomTroopSystemVM028}The number of conscripts you recruit is bigger than the maximum capacity of your current army.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
						}
					}
					else
					{
						MBInformationManager.AddQuickInformation(new TextObject(((object)strCustomTroopSystemVM29).ToString() + ((object)strCustomTroopSystemVM30).ToString() + Hero.MainHero.Gold + ((object)strCustomTroopSystemVM31).ToString() + Hero.MainHero.Gold / int.Parse(Gold).SettlementArmyCalculate(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
					}
				}
				else
				{
					MBInformationManager.AddQuickInformation(new TextObject("{=strCustomTroopSystemVM032}Please type in a number", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
				}
			}, (Action)null, false, (Func<string, Tuple<bool, string>>)null, "", ""), false, false);
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strCustomTroopSystemVM033}Your troops have reached the maximum recruitment limit.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	public void Close()
	{
		SetGroup(MyWarbandUnitBase.CharacterObject);
		foreach (MyWarbandUnitBase item in GlobalsDatas.MyWarbandUnitBase)
		{
			if (item.EnableJudge())
			{
				item.SaveCharacterObject();
			}
		}
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)CreateMyWarbandBaseScreen._dataSource);
		ScreenManager.PopScreen();
	}

	public void OneHandPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.OneHanded);
		Updata();
	}

	public void OneHandMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.OneHanded, CounterEffect: true);
		Updata();
	}

	public void TwoHandPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.TwoHanded);
		Updata();
	}

	public void TwoHandMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.TwoHanded, CounterEffect: true);
		Updata();
	}

	public void PolearmPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Polearm);
		Updata();
	}

	public void PolearmMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Polearm, CounterEffect: true);
		Updata();
	}

	public void BowPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Bow);
		Updata();
	}

	public void BowMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Bow, CounterEffect: true);
		Updata();
	}

	public void CrossbowPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Crossbow);
		Updata();
	}

	public void CrossbowMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Crossbow, CounterEffect: true);
		Updata();
	}

	public void ThrowingPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Throwing);
		Updata();
	}

	public void ThrowingMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Throwing, CounterEffect: true);
		Updata();
	}

	public void RidingPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Riding);
		Updata();
	}

	public void RidingMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Riding, CounterEffect: true);
		Updata();
	}

	public void AthleticsPlus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Athletics);
		Updata();
	}

	public void AthleticsMinus()
	{
		MyWarbandUnitBase.SkillChange(DefaultSkills.Athletics, CounterEffect: true);
		Updata();
	}

	public void CalculateSoldierPrice()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		CharacterObject characterObject = MyWarbandUnitBase.CharacterObject;
		List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)characterObject).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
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
		if (num < 10000)
		{
			Gold = (100 / num2).ToString();
		}
		else
		{
			Gold = (num / 100 / num2).ToString();
		}
	}

	public void ChangeWep1()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)0, this);
		CalculateSoldierPrice();
	}

	public void ChangeWep2()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)1, this);
		CalculateSoldierPrice();
	}

	public void ChangeWep3()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)2, this);
		CalculateSoldierPrice();
	}

	public void ChangeWep4()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)3, this);
		CalculateSoldierPrice();
	}

	public void ChangeHelmet()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)5, this);
		CalculateSoldierPrice();
	}

	public void ChangeCape()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)9, this);
		CalculateSoldierPrice();
	}

	public void ChangeChestArmor()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)6, this);
		CalculateSoldierPrice();
	}

	public void ChangeGloves()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)8, this);
		CalculateSoldierPrice();
	}

	public void ChangeBoots()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)7, this);
		CalculateSoldierPrice();
	}

	public void ChangeMount()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)10, this);
		CalculateSoldierPrice();
	}

	public void ChangeHarness()
	{
		MyWarbandUnitBase.UpgradeGear((EquipmentIndex)11, this);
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
			MyWarbandUnitBase.SkillChange(DefaultSkills.OneHanded);
			MyWarbandUnitBase.SkillChange(DefaultSkills.OneHanded, CounterEffect: true);
			Updata();
			break;
		}
	}
}
