using System;
using System.Collections.Generic;
using BaseOverhaul.GameData;
using QuestSystem.QuestManager;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ScreenSystem;
using TheLandOfSika.CustomGauntletUI;

namespace TheLandOfSika.CustomVM;

public class SikaSettlementVM : ViewModel
{
	private ItemCollectionElementViewModel _itemTableau;

	private string _playerSettlementName;

	private string _stringId;

	private string _itemModifierId;

	private string _bannerCode;

	private string _settlementFood;

	private string _settlementWood;

	private string _settlementRock;

	private string _settlementCurrentProject;

	private string _settlementCurrentProjectRemainTime;

	private string _settlementCurrentProjectSpriteID;

	private string _settlementLevelString;

	private string _settlementUpdateButton;

	private string _settlementBuildingFarmland;

	private string _settlementBuildingLoggingYard;

	private string _settlementBuildingQuarry;

	private string _settlementBuildingMilitaryCamp;

	private string _settlementBuildingMarket;

	private string _settlementBuildingClinic;

	private string _settlementBuildingPlayerHome;

	private string _playerSettlementLevel;

	private string _farmlandLevel;

	private string _loggingYardLevel;

	private string _quarryLevel;

	private string _militiaCampLevel;

	private string _marketplaceLevel;

	private string _curePlaceLevel;

	private string _playerHouseLevel;

	[DataSourceProperty]
	public string SikaSettlementManagementText => ((object)new TextObject("{=strTheLandOfSikaUI1201}Settlement Construction", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PlayerSettlementName
	{
		get
		{
			return _playerSettlementName;
		}
		set
		{
			if (value != _playerSettlementName)
			{
				_playerSettlementName = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PlayerSettlementName");
			}
		}
	}

	[DataSourceProperty]
	public ItemCollectionElementViewModel ItemTableau
	{
		get
		{
			return _itemTableau;
		}
		set
		{
			if (value != _itemTableau)
			{
				_itemTableau = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ItemTableau");
			}
		}
	}

	[DataSourceProperty]
	public string ItemModifierId
	{
		get
		{
			return _itemModifierId;
		}
		set
		{
			if (_itemModifierId != value)
			{
				_itemModifierId = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ItemModifierId");
			}
		}
	}

	[DataSourceProperty]
	public string StringId
	{
		get
		{
			return _stringId;
		}
		set
		{
			if (_stringId != value)
			{
				_stringId = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "StringId");
			}
		}
	}

	[DataSourceProperty]
	public string BannerCode
	{
		get
		{
			return _bannerCode;
		}
		set
		{
			if (value != _bannerCode)
			{
				_bannerCode = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "BannerCode");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementFood
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1202}Foods:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _settlementFood;
		}
		set
		{
			if (value != _settlementFood)
			{
				_settlementFood = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementFood");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementWood
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1203}Woods:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _settlementWood;
		}
		set
		{
			if (value != _settlementWood)
			{
				_settlementWood = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementWood");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementRock
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1204}Stones:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _settlementRock;
		}
		set
		{
			if (value != _settlementRock)
			{
				_settlementRock = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementRock");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementCurrentProject
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1205}Current Project:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _settlementCurrentProject;
		}
		set
		{
			if (value != _settlementCurrentProject)
			{
				_settlementCurrentProject = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementCurrentProject");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementCurrentProjectRemainTime
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1206}Remaining time:", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strTheLandOfSikaUI1207}Hours", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _settlementCurrentProjectRemainTime + ((object)val2).ToString();
		}
		set
		{
			if (value != _settlementCurrentProjectRemainTime)
			{
				_settlementCurrentProjectRemainTime = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementCurrentProjectRemainTime");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementCurrentProjectSpriteID
	{
		get
		{
			return _settlementCurrentProjectSpriteID;
		}
		set
		{
			if (value != _settlementCurrentProjectSpriteID)
			{
				_settlementCurrentProjectSpriteID = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementCurrentProjectSpriteID");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementLevelString
	{
		get
		{
			return _settlementLevelString + 1;
		}
		set
		{
			if (value != _settlementLevelString)
			{
				_settlementLevelString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementLevelString");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementUpdateButton
	{
		get
		{
			return _settlementUpdateButton;
		}
		set
		{
			if (value != _settlementUpdateButton)
			{
				_settlementUpdateButton = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementUpdateButton");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingFarmland
	{
		get
		{
			return _settlementBuildingFarmland;
		}
		set
		{
			if (value != _settlementBuildingFarmland)
			{
				_settlementBuildingFarmland = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingFarmland");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingLoggingYard
	{
		get
		{
			return _settlementBuildingLoggingYard;
		}
		set
		{
			if (value != _settlementBuildingLoggingYard)
			{
				_settlementBuildingLoggingYard = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingLoggingYard");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingQuarry
	{
		get
		{
			return _settlementBuildingQuarry;
		}
		set
		{
			if (value != _settlementBuildingQuarry)
			{
				_settlementBuildingQuarry = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingQuarry");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingMilitaryCamp
	{
		get
		{
			return _settlementBuildingMilitaryCamp;
		}
		set
		{
			if (value != _settlementBuildingMilitaryCamp)
			{
				_settlementBuildingMilitaryCamp = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingMilitaryCamp");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingMarket
	{
		get
		{
			return _settlementBuildingMarket;
		}
		set
		{
			if (value != _settlementBuildingMarket)
			{
				_settlementBuildingMarket = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingMarket");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingClinic
	{
		get
		{
			return _settlementBuildingClinic;
		}
		set
		{
			if (value != _settlementBuildingClinic)
			{
				_settlementBuildingClinic = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingClinic");
			}
		}
	}

	[DataSourceProperty]
	public string SettlementBuildingPlayerHome
	{
		get
		{
			return _settlementBuildingPlayerHome;
		}
		set
		{
			if (value != _settlementBuildingPlayerHome)
			{
				_settlementBuildingPlayerHome = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementBuildingPlayerHome");
			}
		}
	}

	[DataSourceProperty]
	public string PlayerSettlementLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1208}Settlement Level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _playerSettlementLevel;
		}
		set
		{
			if (value != _playerSettlementLevel)
			{
				_playerSettlementLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SettlementCurrentProjectRemainTime");
			}
		}
	}

	[DataSourceProperty]
	public string FarmlandLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _farmlandLevel;
		}
		set
		{
			if (value != _farmlandLevel)
			{
				_farmlandLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "FarmlandLevel");
			}
		}
	}

	public string LoggingYardLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _loggingYardLevel;
		}
		set
		{
			if (value != _loggingYardLevel)
			{
				_loggingYardLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "LoggingYardLevel");
			}
		}
	}

	public string QuarryLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _quarryLevel;
		}
		set
		{
			if (value != _quarryLevel)
			{
				_quarryLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "QuarryLevel");
			}
		}
	}

	public string MilitiaCampLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _militiaCampLevel;
		}
		set
		{
			if (value != _militiaCampLevel)
			{
				_militiaCampLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "MilitiaCampLevel");
			}
		}
	}

	public string MarketplaceLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _marketplaceLevel;
		}
		set
		{
			if (value != _marketplaceLevel)
			{
				_marketplaceLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "MarketplaceLevel");
			}
		}
	}

	public string CurePlacLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _curePlaceLevel;
		}
		set
		{
			if (value != _curePlaceLevel)
			{
				_curePlaceLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CurePlacLevel");
			}
		}
	}

	public string PlayerHouseLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strTheLandOfSikaUI1209}Current level:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _playerHouseLevel;
		}
		set
		{
			if (value != _playerHouseLevel)
			{
				_playerHouseLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PlayerHouseLevel");
			}
		}
	}

	[DataSourceProperty]
	public string PlayerSettlementClose => ((object)new TextObject("{=strPetSystemVM007}Close", (Dictionary<string, object>)null)).ToString();

	public SikaSettlementVM()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		ItemObject val = new ItemObject("map_icon_aserai_city_h");
		ItemTableau = new ItemCollectionElementViewModel();
		EquipmentElement val2 = default(EquipmentElement);
		((EquipmentElement)(ref val2))._002Ector(val, (ItemModifier)null, (ItemObject)null, false);
		ItemTableau.FillFrom(val2, "");
		_playerSettlementName = GameSelfSettlementData.instance.PlayerSettlementName;
		_settlementFood = GameResourcesData.instance.PlayerFood.ToString();
		_settlementWood = GameResourcesData.instance.PlayerTree.ToString();
		_settlementRock = GameResourcesData.instance.PlayerRock.ToString();
		_settlementCurrentProject = GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName;
		_settlementCurrentProjectRemainTime = GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime.ToString();
		_settlementCurrentProjectSpriteID = GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID;
		TextObject val3 = new TextObject("{=strTheLandOfSikaUI1208}Settlement Level: ", (Dictionary<string, object>)null);
		_settlementLevelString = ((object)val3).ToString();
		TextObject val4 = new TextObject("{=strTheLandOfSikaUI1226}Upgrade", (Dictionary<string, object>)null);
		_settlementUpdateButton = ((object)val4).ToString();
		TextObject val5 = new TextObject("{=strTheLandOfSikaUI1211}Farmland", (Dictionary<string, object>)null);
		_settlementBuildingFarmland = ((object)val5).ToString();
		TextObject val6 = new TextObject("{=strTheLandOfSikaUI1212}LoggingYard", (Dictionary<string, object>)null);
		_settlementBuildingLoggingYard = ((object)val6).ToString();
		TextObject val7 = new TextObject("{=strTheLandOfSikaUI1213}Quarry", (Dictionary<string, object>)null);
		_settlementBuildingQuarry = ((object)val7).ToString();
		TextObject val8 = new TextObject("{=strTheLandOfSikaUI1214}MilitaryCamp", (Dictionary<string, object>)null);
		_settlementBuildingMilitaryCamp = ((object)val8).ToString();
		TextObject val9 = new TextObject("{=strTheLandOfSikaUI1215}Market", (Dictionary<string, object>)null);
		_settlementBuildingMarket = ((object)val9).ToString();
		TextObject val10 = new TextObject("{=strTheLandOfSikaUI1216}Clinic", (Dictionary<string, object>)null);
		_settlementBuildingClinic = ((object)val10).ToString();
		TextObject val11 = new TextObject("{=strTheLandOfSikaUI1217}PlayerHome", (Dictionary<string, object>)null);
		_settlementBuildingPlayerHome = ((object)val11).ToString();
		_playerSettlementLevel = GameSelfSettlementData.instance.PlayerSettlementVillageLevel.ToString();
		_farmlandLevel = GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel.ToString();
		_loggingYardLevel = GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel.ToString();
		_quarryLevel = GameSelfSettlementData.instance.PlayerSettlementQuarryLevel.ToString();
		_militiaCampLevel = GameSelfSettlementData.instance.PlayerSettlementArmyLevel.ToString();
		_marketplaceLevel = GameSelfSettlementData.instance.PlayerSettlementMarketLevel.ToString();
		_curePlaceLevel = GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel.ToString();
		_playerHouseLevel = GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel.ToString();
	}

	public void ExecuteChangePlayerSettlementName()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		GameTexts.SetVariable("MAX_LETTER_COUNT", 10);
		GameTexts.SetVariable("MIN_LETTER_COUNT", 1);
		TextObject val = new TextObject("{=strTheLandOfSikaUI1210}Rename Settlement", (Dictionary<string, object>)null);
		InformationManager.ShowTextInquiry(new TextInquiryData(((object)val).ToString(), string.Empty, true, true, ((object)GameTexts.FindText("str_done", (string)null)).ToString(), ((object)GameTexts.FindText("str_cancel", (string)null)).ToString(), (Action<string>)OnChangeNameDone, (Action)null, false, (Func<string, Tuple<bool, string>>)null, "", ""), true, false);
	}

	private void OnChangeNameDone(string newClanName)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		GameSelfSettlementData.instance.PlayerSettlementName = newClanName;
		SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Name = new TextObject(newClanName, (Dictionary<string, object>)null);
		RefreshPlayerSettlementData();
	}

	public void ExecuteClose()
	{
		ScreenManager.PopScreen();
	}

	private void RefreshPlayerSettlementData()
	{
		ScreenManager.PopScreen();
		ScreenManager.PushScreen((ScreenBase)(object)new SikaSettlementScreen());
	}

	private void UpgradeFarmlandButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1209}units of food, wood and stone to upgrade Farmland.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under construction, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1203}Settlement's Farmland has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1210}You don't have enough resources to upgrade Farmland! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under construction", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under construction, please wait for a new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1205}Settlement's Farmland has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1207}Farmland Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)FarmlandPosAct, (Action)FarmlandNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)FarmlandNegAct, (Action)FarmlandNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void FarmlandPosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1211}Farmland", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_daily_irrigation";
		RefreshPlayerSettlementData();
	}

	private void FarmlandNegAct()
	{
	}

	private void UpgradeLoggingYardButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1226}points of food, wood and stone to upgrade Logging Yard.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1204}Settlement's Logging Yard has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1211}You don't have enough resources to upgrade Logging Yard! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under constructing", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1214}Settlement's Logging Yard has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1220}Logging Yard Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)LoggingYardPosAct, (Action)LoggingYardNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)LoggingYardNegAct, (Action)LoggingYardNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void LoggingYardPosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1212}LoggingYard", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_daily_train_militia";
		RefreshPlayerSettlementData();
	}

	private void LoggingYardNegAct()
	{
	}

	private void UpgradeQuarryButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1227}points of food, wood and stone to upgrade Quarry.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1205}Settlement's Quarry has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1212}You don't have enough resources to upgrade Quarry! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementQuarryLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under constructing", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementQuarryLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1215}Settlement's Quarry has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1221}Quarry Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)QuarryPosAct, (Action)QuarryNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)QuarryNegAct, (Action)QuarryNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void QuarryPosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementQuarryLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1213}Quarry", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_siege_workshop";
		RefreshPlayerSettlementData();
	}

	private void QuarryNegAct()
	{
	}

	private void UpgradeArmyButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1228}points of food, wood and stone to upgrade Military Camp.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1206}Settlement's Military Camp has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1213}You don't have enough resources to upgrade Military Camp! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementArmyLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under constructing", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementArmyLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1216}Settlement's Military Camp has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1222}Military Camp Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)ArmyPosAct, (Action)ArmyNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)ArmyNegAct, (Action)ArmyNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void ArmyPosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementArmyLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1214}MilitaryCamp", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_militia_barracks";
		RefreshPlayerSettlementData();
	}

	private void ArmyNegAct()
	{
	}

	private void UpgradeMarketButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1229}points of food, wood and stone to upgrade Market.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1207}Settlement's Market has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1214}You don't have enough resources to upgrade Market! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementMarketLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under constructing", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementMarketLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1217}Settlement's Market has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1223}Market Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)MarketPosAct, (Action)MarketNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)MarketNegAct, (Action)MarketNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void MarketPosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementMarketLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1215}Market", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_marketplace";
		RefreshPlayerSettlementData();
	}

	private void MarketNegAct()
	{
	}

	private void UpgradeCurePlaceButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1230}points of food, wood and stone to upgrade Clinic.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1208}Settlement's Clinic has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1215}You don't have enough resources to upgrade Clinic! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under constructing", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1218}Settlement's Clinic has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1224}Clinic Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)CurePlacePosAct, (Action)CurePlaceNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)CurePlaceNegAct, (Action)CurePlaceNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void CurePlacePosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementCurePlaceLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1216}Clinic", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_settlement_fairgrounds";
		RefreshPlayerSettlementData();
	}

	private void CurePlaceNegAct()
	{
	}

	private void UpgradePlayerHouseButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected O, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1208}You will use", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1231}points of food, wood and stone to upgrade Player Home.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1201}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaInformationMessage1202}points of food, wood and stone to construct.", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1209}Settlement's Player Home has reach the highest level, cannot upgrade.", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1216}You don't have enough resources to upgrade Player Home! You need ", (Dictionary<string, object>)null);
		int num = 0;
		int num2 = (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel + 1) * 200;
		bool flag = GameResourcesData.instance.PlayerFood >= num2 && GameResourcesData.instance.PlayerTree >= num2 && GameResourcesData.instance.PlayerRock >= num2;
		TextObject val7;
		TextObject val8;
		TextObject val9;
		TextObject val10;
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState < 9)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow12011}Cannot construct", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow12012}Cannot construct this building", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val8).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime > 0)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1201}Is under constructing", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1202}You settlement is under constructing, please wait for new project.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
		else if (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel > 19)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1204}Cannot upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1219}Settlement's Player Home has reached the highest level, cannot upgrade.", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1206}Stop upgrade", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (flag)
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1225}Player Home Upgrade", (Dictionary<string, object>)null);
			val8 = new TextObject(((object)val).ToString() + num2 + ((object)val2).ToString(), (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1210}Confirm construction", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val7 = new TextObject("{=strTheLandOfSikaWindow1212}Lack of resources", (Dictionary<string, object>)null);
			val8 = new TextObject("{=strTheLandOfSikaWindow1213}You don't have enough resources!", (Dictionary<string, object>)null);
			val9 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			val10 = new TextObject("{=strTheLandOfSikaWindow1211}Stop constructing", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString() + num2 + ((object)val4).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val11 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, true, ((object)val9).ToString(), ((object)val10).ToString(), (Action)PlayerHousePosAct, (Action)CurePlaceNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val11, true, false);
		}
		else
		{
			InquiryData val12 = new InquiryData(((object)val7).ToString(), ((object)val8).ToString(), true, false, ((object)val9).ToString(), ((object)val10).ToString(), (Action)PlayerHouseNegAct, (Action)PlayerHouseNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val12, true, false);
		}
	}

	private void PlayerHousePosAct()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		int num = (GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel + 1) * 200;
		GameResourcesData.instance.PlayerFood -= num;
		GameResourcesData.instance.PlayerTree -= num;
		GameResourcesData.instance.PlayerRock -= num;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime = CampaignTime.Now;
		float num2 = 24f - ((CampaignTime)(ref GameSelfSettlementData.instance.PlayerSettlementCurrentProjectStartTime)).ElapsedHoursUntilNow;
		TextObject val = new TextObject("{=strTheLandOfSikaUI1217}PlayerHome", (Dictionary<string, object>)null);
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectName = ((object)val).ToString();
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectRemainTime = (int)num2;
		GameSelfSettlementData.instance.PlayerSettlementCurrentProjectSpriteID = "building_daily_festivals_and_games";
		RefreshPlayerSettlementData();
	}

	private void PlayerHouseNegAct()
	{
	}

	private void UpgradeUnuseableButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaWindow1203}Cannot construct", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaWindow1232}This project cannot be constructed now!", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaWindow1233}Cancel construction", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strTheLandOfSikaWindow1233}Cancel construction", (Dictionary<string, object>)null);
		InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)null, (Action)null, "", 0f, (Action)null);
		InformationManager.ShowInquiry(val5, true, false);
	}

	public void ShowFarmlandInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1218}The Farmland will provide 10 food per level daily.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowLoggingYardInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1219}The Logging Yard will provide 10 wood per level daily.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowQuarryInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1220}The Quarry will provide 10 stone per level daily.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowArmyInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1221}Every level of Military Camp will reduce 2% self built troops salary.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowMarketInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1222}Market will provide daily denars and trades. It will provide 50 denars per level daily.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowCurePlaceInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1223}Clinic will provide a healing in your settlement. Every level of Clinic will cure 20 points of health.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowPlayerHouseInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1224}Player Home is a place for player to rest. After Player Home reaches level 10, the player home will become a golden palace.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowUnuseableInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1225}This project cannot be used for now!", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ExecuteEndHint()
	{
		MBInformationManager.HideInformations();
	}
}
