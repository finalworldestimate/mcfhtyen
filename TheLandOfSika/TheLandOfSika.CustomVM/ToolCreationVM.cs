using System;
using System.Collections.Generic;
using BaseOverhaul.GameData;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TheLandOfSika.CustomGauntletUI;

namespace TheLandOfSika.CustomVM;

public class ToolCreationVM : ViewModel
{
	private ItemCollectionElementViewModel _itemTableau1;

	private ItemCollectionElementViewModel _itemTableau2;

	private string _resource;

	private string _toolMaking;

	private string _makeString;

	private string _woodenAxe;

	private string _woodenPickaxe;

	[DataSourceProperty]
	public ItemCollectionElementViewModel ItemTableau1
	{
		get
		{
			return _itemTableau1;
		}
		set
		{
			if (value != _itemTableau1)
			{
				_itemTableau1 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ItemTableau1");
			}
		}
	}

	[DataSourceProperty]
	public ItemCollectionElementViewModel ItemTableau2
	{
		get
		{
			return _itemTableau2;
		}
		set
		{
			if (value != _itemTableau2)
			{
				_itemTableau2 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ItemTableau2");
			}
		}
	}

	[DataSourceProperty]
	public string Resources
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _resource;
		}
		set
		{
			if (value != _resource)
			{
				_resource = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Resources");
			}
		}
	}

	[DataSourceProperty]
	public string ToolMaking
	{
		get
		{
			return _toolMaking;
		}
		set
		{
			if (value != _toolMaking)
			{
				_toolMaking = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ToolMaking");
			}
		}
	}

	[DataSourceProperty]
	public string MakeString
	{
		get
		{
			return _makeString;
		}
		set
		{
			if (value != _makeString)
			{
				_makeString = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "MakeString");
			}
		}
	}

	[DataSourceProperty]
	public string WoodenAxe
	{
		get
		{
			return _woodenAxe;
		}
		set
		{
			if (value != _woodenAxe)
			{
				_woodenAxe = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "WoodenAxe");
			}
		}
	}

	[DataSourceProperty]
	public string WoodenPickaxe
	{
		get
		{
			return _woodenPickaxe;
		}
		set
		{
			if (value != _woodenPickaxe)
			{
				_woodenPickaxe = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "WoodenPickaxe");
			}
		}
	}

	[DataSourceProperty]
	public string ToolMakingManagmentClose => ((object)new TextObject("{=strPetSystemVM007}Close", (Dictionary<string, object>)null)).ToString();

	public ToolCreationVM()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		ItemObject val = new ItemObject("fct_gather_axe");
		_itemTableau1 = new ItemCollectionElementViewModel();
		EquipmentElement val2 = default(EquipmentElement);
		((EquipmentElement)(ref val2))._002Ector(val, (ItemModifier)null, (ItemObject)null, false);
		_itemTableau1.FillFrom(val2, "");
		ItemTableau1 = _itemTableau1;
		ItemObject val3 = new ItemObject("fct_gather_pickaxe");
		_itemTableau2 = new ItemCollectionElementViewModel();
		EquipmentElement val4 = default(EquipmentElement);
		((EquipmentElement)(ref val4))._002Ector(val3, (ItemModifier)null, (ItemObject)null, false);
		_itemTableau2.FillFrom(val4, "");
		ItemTableau2 = _itemTableau2;
		TextObject val5 = new TextObject("{=strTheLandOfSikaUI1301}Wood:", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=strTheLandOfSikaUI1302}Stone:", (Dictionary<string, object>)null);
		TextObject val7 = new TextObject("{=strTheLandOfSikaUI1303}Food:", (Dictionary<string, object>)null);
		TextObject val8 = new TextObject("{=strTheLandOfSikaUI1306}ToolMaking", (Dictionary<string, object>)null);
		_toolMaking = ((object)val8).ToString();
		TextObject val9 = new TextObject("{=strTheLandOfSikaUI1307}Make", (Dictionary<string, object>)null);
		_makeString = ((object)val9).ToString();
		TextObject val10 = new TextObject("{=strTheLandOfSikaUI1308}WoodenAxe", (Dictionary<string, object>)null);
		_woodenAxe = ((object)val10).ToString();
		TextObject val11 = new TextObject("{=strTheLandOfSikaUI1309}WoodenPickaxe", (Dictionary<string, object>)null);
		_woodenPickaxe = ((object)val11).ToString();
		_resource = ((object)val5).ToString() + GameResourcesData.instance.PlayerTree + ((object)val6).ToString() + GameResourcesData.instance.PlayerRock + ((object)val7).ToString() + GameResourcesData.instance.PlayerFood;
	}

	public void ExecuteCreateWoodTool()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		int num = 0;
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (GameResourcesData.instance.PlayerTree >= 10 && GameResourcesData.instance.PlayerRock >= 5)
		{
			num = 1;
			val = new TextObject("{=strTheLandOfSikaWindow1305}Create a WoodenAxe", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strTheLandOfSikaWindow1306}Consumed 10 wood and 5 stone to make a Wooden Axe!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strTheLandOfSikaWindow1301}Confirm Make", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strTheLandOfSikaWindow1302}Stop Make", (Dictionary<string, object>)null);
		}
		else
		{
			val = new TextObject("{=strTheLandOfSikaWindow1303}Lack of Material", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strTheLandOfSikaWindow1304}You don't have enough Material!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strTheLandOfSikaWindow1302}Stop Make", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strTheLandOfSikaWindow1302}Stop Make", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1301}You don't have enough Material!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val6 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)WoodPosAct, (Action)WoodNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val6, true, false);
		}
		else
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)WoodNegAct, (Action)WoodNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
	}

	private void WoodPosAct()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		GameResourcesData.instance.PlayerTree -= 10;
		GameResourcesData.instance.PlayerRock -= 5;
		ItemObject val = MBObjectManager.Instance.GetObject<ItemObject>("fct_gather_axe");
		MobileParty.MainParty.ItemRoster.AddToCounts(val, 1);
		TextObject val2 = new TextObject("{=strTheLandOfSikaInformationMessage1302}You consumed 10 wood and 5 stone for one Wooden Axe.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void WoodNegAct()
	{
	}

	public void ExecuteCreateRockTool()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		int num = 0;
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (GameResourcesData.instance.PlayerTree >= 5 && GameResourcesData.instance.PlayerRock >= 10)
		{
			num = 1;
			val = new TextObject("{=strTheLandOfSikaWindow1307}Create a Wooden WoodenPickaxe", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strTheLandOfSikaWindow1308}Consumed 5 wood and 10 stone to make a Wooden Pickaxe!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strTheLandOfSikaWindow1301}Confirm Make", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strTheLandOfSikaWindow1302}Stop Make", (Dictionary<string, object>)null);
		}
		else
		{
			val = new TextObject("{=strTheLandOfSikaWindow1303}Lack of Material", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strTheLandOfSikaWindow1304}You don't have enough Material!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strTheLandOfSikaWindow1302}Stop Make", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strTheLandOfSikaWindow1302}Stop Make", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1301}You don't have enough Material!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val6 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)RockPosAct, (Action)RockNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val6, true, false);
		}
		else
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)RockNegAct, (Action)RockNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
	}

	private void RockPosAct()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		GameResourcesData.instance.PlayerTree -= 5;
		GameResourcesData.instance.PlayerRock -= 10;
		ItemObject val = MBObjectManager.Instance.GetObject<ItemObject>("fct_gather_pickaxe");
		MobileParty.MainParty.ItemRoster.AddToCounts(val, 1);
		TextObject val2 = new TextObject("{=strTheLandOfSikaInformationMessage1303}You consumed 5 wood and 10 stone for one Wooden Pickaxe.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void RockNegAct()
	{
	}

	public void Close()
	{
		ToolCreationScreen.DeleteVMLayer();
	}

	public void ShowCreateWoodTool()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1304}Need 10 wood and 5 stone to make a Wooden Axe.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ShowCreateRockTool()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaUI1305}Need 5 wood and 10 stone to make a Wooden Pickaxe.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ExecuteEndHint()
	{
		MBInformationManager.HideInformations();
	}

	private void RefreshPetData()
	{
		ToolCreationScreen.CreateVMLayer();
		ToolCreationScreen.CreateVMLayer();
	}
}
