using System;
using System.Collections.Generic;
using PetSystem.Behaviour;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace PetSystem.PetVM;

internal class PetSystemVM : ViewModel
{
	private string _stringId = "cat";

	private string _itemModifierId;

	private string _bannerCode;

	private float _initialPanRotation;

	private ItemCollectionElementViewModel _itemTableau;

	private string _itemName;

	private string _petName;

	private string _petLevel;

	private string _petHealthy;

	private string _petHunger;

	private string _petWater;

	private string _petMood;

	private string _petFidelity;

	private string _petTraining;

	private string _petCommonNumber = "/100";

	private bool _autoAdministration = true;

	private bool _autoAdministration2 = false;

	[DataSourceProperty]
	public string PetManagmentText => ((object)new TextObject("{=strPetSystemVM000}Pet Managment", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string ItemName
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM100}Pet:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _itemName;
		}
		set
		{
			if (value != _itemName)
			{
				_itemName = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ItemName");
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
	public string PetActionFeed => ((object)new TextObject("{=strPetSystemVM001}Feed", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetActionWater => ((object)new TextObject("{=strPetSystemVM002}Drink", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetActionFondle => ((object)new TextObject("{=strPetSystemVM003}Pet", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetActionPlay => ((object)new TextObject("{=strPetSystemVM004}Play", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetActionTrain => ((object)new TextObject("{=strPetSystemVM005}Train", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetAttribute => ((object)new TextObject("{=strPetSystemVM006}Pet Attribute", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetName
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM101}Pet:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petName;
		}
		set
		{
			if (value != _petName)
			{
				_petName = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetName");
			}
		}
	}

	[DataSourceProperty]
	public string PetLevel
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM102}PetLevel:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petLevel;
		}
		set
		{
			if (value != _petLevel)
			{
				_petLevel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetLevel");
			}
		}
	}

	[DataSourceProperty]
	public string PetHealthy
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM103}PetHealthy:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petHealthy;
		}
		set
		{
			if (value != _petHealthy)
			{
				_petHealthy = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetHealthy");
			}
		}
	}

	[DataSourceProperty]
	public string PetHunger
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM104}PetHunger:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petHunger;
		}
		set
		{
			if (value != _petHunger)
			{
				_petHunger = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetHunger");
			}
		}
	}

	[DataSourceProperty]
	public string PetWater
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM105}PetWater:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petWater;
		}
		set
		{
			if (value != _petWater)
			{
				_petWater = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetWater");
			}
		}
	}

	[DataSourceProperty]
	public string PetMood
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM106}PetMood:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petMood;
		}
		set
		{
			if (value != _petMood)
			{
				_petMood = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetMood");
			}
		}
	}

	[DataSourceProperty]
	public string PetFidelity
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM107}PetFidelity:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petFidelity;
		}
		set
		{
			if (value != _petFidelity)
			{
				_petHunger = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetFidelity");
			}
		}
	}

	[DataSourceProperty]
	public string PetTrainging
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			TextObject val = new TextObject("{=strPetSystemVM108}PetTrainging:", (Dictionary<string, object>)null);
			return ((object)val).ToString() + _petTraining;
		}
		set
		{
			if (value != _petTraining)
			{
				_petHunger = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "PetTrainging");
			}
		}
	}

	[DataSourceProperty]
	public string PetManagmentClose => ((object)new TextObject("{=strPetSystemVM007}Close", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public string PetManagmentAntoFeed => ((object)new TextObject("{=strPetSystemVM268}AutoFeed", (Dictionary<string, object>)null)).ToString();

	[DataSourceProperty]
	public float InitialPanRotation
	{
		get
		{
			return _initialPanRotation;
		}
		set
		{
			if (value != _initialPanRotation)
			{
				_initialPanRotation = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "InitialPanRotation");
			}
		}
	}

	[DataSourceProperty]
	public bool AutoAdministration
	{
		get
		{
			return _autoAdministration;
		}
		set
		{
			if (value != _autoAdministration)
			{
				_autoAdministration = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "AutoAdministration");
			}
		}
	}

	[DataSourceProperty]
	public bool AutoAdministration2
	{
		get
		{
			return _autoAdministration2;
		}
		set
		{
			if (value != _autoAdministration2)
			{
				_autoAdministration2 = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "AutoAdministration2");
			}
		}
	}

	public PetSystemVM()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (PetsData.PlayerPet == null)
		{
			ItemObject itemObject = new ItemObject("dog");
			TextObject val = new TextObject("{=strPetSystemName001}Dog", (Dictionary<string, object>)null);
			PetsData.PlayerPet = new PetsData(((object)val).ToString(), itemObject, 1);
			Campaign.Current.GetCampaignBehavior<PetBehaiour>().NewPetsData.AllPets.Add(PetsData.PlayerPet);
			Campaign.Current.GetCampaignBehavior<PetBehaiour>().PetAuto = PetAuto;
		}
		Campaign.Current.GetCampaignBehavior<PetBehaiour>().PetAuto = PetAuto;
		ItemTableau = new ItemCollectionElementViewModel();
		EquipmentElement val2 = default(EquipmentElement);
		((EquipmentElement)(ref val2))._002Ector(PetsData.PlayerPet.PetItemObject, (ItemModifier)null, (ItemObject)null, false);
		ItemTableau.FillFrom(val2, "");
		_initialPanRotation = ItemTableau.InitialPanRotation;
		_autoAdministration = PetsData.PlayerPet.AutoAdministration;
		_autoAdministration2 = PetsData.PlayerPet.AutoAdministration2;
		_itemName = PetsData.PlayerPet.Name;
		_petName = PetsData.PlayerPet.Name;
		_petLevel = PetsData.PlayerPet.Level + _petCommonNumber;
		_petHealthy = PetsData.PlayerPet.Healthy + _petCommonNumber;
		_petHunger = $"{PetsData.PlayerPet.PetHunger:F}" + _petCommonNumber;
		_petWater = $"{PetsData.PlayerPet.PetWater:F}" + _petCommonNumber;
		_petMood = $"{PetsData.PlayerPet.PetMood:F}" + _petCommonNumber;
		_petFidelity = $"{PetsData.PlayerPet.PetFidelity:F}" + _petCommonNumber;
		_petTraining = $"{PetsData.PlayerPet.PetTraining:F}" + _petCommonNumber;
		PetsData.updatePetBase(PetsData.PlayerPet);
	}

	public void Feed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		int num = 0;
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (PetsData.PlayerPet.PetHunger > 99f)
		{
			val = new TextObject("{=strPetSystemVM200}No need to feed", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM201}Your pet is well fed.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM202}Stop Feeding", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM202}Stop Feeding", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strPetSystemVM201}Your pet is well fed.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (MobileParty.MainParty.ItemRoster.GetItemNumber(DefaultItems.Grain) > 0)
		{
			val = new TextObject("{=strPetSystemVM203}Pet Feeding", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM204}Feed your pet with grain, raise its hunger.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM205}Feed", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM206}Stop Feeding", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val = new TextObject("{=strPetSystemVM207}Lack: grain", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM208}Not enough grains!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM209}Stop Feeding", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM209}Stop Feeding", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strPetSystemVM208}Not enough grains!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)FeedPosAct, (Action)FeedNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
		else
		{
			InquiryData val8 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)FeedNegAct, (Action)FeedNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
	}

	private void FeedPosAct()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		int num = Math.Max(Hero.MainHero.Level / 5, 1);
		int num2 = MBRandom.RandomInt(1, num + 1);
		int num3 = 7 + num2;
		ItemRosterElement val = default(ItemRosterElement);
		((ItemRosterElement)(ref val))._002Ector(DefaultItems.Grain, 1, (ItemModifier)null);
		MobileParty.MainParty.ItemRoster.Remove(val);
		PetsData.PlayerPet.PetHunger = PetsData.PlayerPet.PetHunger + (float)num3;
		if (PetsData.PlayerPet.PetHunger > 100f)
		{
			PetsData.PlayerPet.PetHunger = 100f;
		}
		TextObject val2 = new TextObject("{=strPetSystemVM266}You feed your pet with 1 grain, increase ", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strPetSystemVM267}hunger", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString() + num3 + ((object)val3).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void FeedNegAct()
	{
	}

	public void Drink()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		int num = 0;
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (PetsData.PlayerPet.PetWater > 99f)
		{
			val = new TextObject("{=strPetSystemVM211}No need to drink", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM212}You may lead your pet to the water, but you cannot make it drink.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM213}Stop Drinking", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM213}Stop Drinking", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strPetSystemVM212}You may lead your pet to the water, but you cannot make it drink.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (Hero.MainHero.Gold > 100)
		{
			val = new TextObject("{=strPetSystemVM210}Drinking", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM214}Buy a barrel of water for your pet for 100 denars, raise thirst by 10.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM215}Drinking", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM216}Stop Drinking", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val = new TextObject("{=strPetSystemVM217}Lack: denars", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM218}Not enough denars to buy water!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM219}Stop drinking", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM219}Stop drinking", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strPetSystemVM220}Not enough denars to feed your pet!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)DrinkPosAct, (Action)DrinkNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
		else
		{
			InquiryData val8 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)DrinkNegAct, (Action)DrinkNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
	}

	private void DrinkPosAct()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		int num = Math.Max(Hero.MainHero.Level / 5, 1);
		int num2 = MBRandom.RandomInt(1, num + 1);
		int num3 = 9 + num2;
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 100;
		PetsData.PlayerPet.PetWater = PetsData.PlayerPet.PetWater + (float)num3;
		if (PetsData.PlayerPet.PetWater > 100f)
		{
			PetsData.PlayerPet.PetWater = 100f;
		}
		TextObject val = new TextObject("{=strPetSystemVM221}You spent 100 denars for a barrel of water, increase your pet ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strPetSystemVM222}thirst", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + num3 + ((object)val2).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void DrinkNegAct()
	{
	}

	public void Fondle()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		int num = 0;
		CraftingCampaignBehavior campaignBehavior = CampaignBehaviorBase.GetCampaignBehavior<CraftingCampaignBehavior>();
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (PetsData.PlayerPet.PetMood > 99f)
		{
			val = new TextObject("{=strPetSystemVM223}No need to pet", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM224}Your pet is very happy. No need to pet.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM225}Stop Petting", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM225}Stop Petting", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strPetSystemVM224}Now your pet is very happy, no need to pet.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (campaignBehavior.GetHeroCraftingStamina(Hero.MainHero) > 10)
		{
			val = new TextObject("{=strPetSystemVM226}Petting", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM227}Spend 10 stamina to pet your pet, increase mood by 10!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM228}Petting", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM229}Stop Petting", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val = new TextObject("{=strPetSystemVM230}Lack: stamina", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM231}Not enough stamina to pet your pet.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM232}Stop Petting", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM232}Stop Petting", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strPetSystemVM231}Not enough stamina to pet your pet.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)FondlePosAct, (Action)FondleNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
		else
		{
			InquiryData val8 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)FondleNegAct, (Action)FondleNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
	}

	private void FondlePosAct()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		int num = Math.Max(Hero.MainHero.Level / 5, 1);
		int num2 = MBRandom.RandomInt(1, num + 2);
		int num3 = 6 + num2;
		CraftingCampaignBehavior campaignBehavior = CampaignBehaviorBase.GetCampaignBehavior<CraftingCampaignBehavior>();
		campaignBehavior.SetHeroCraftingStamina(Hero.MainHero, campaignBehavior.GetHeroCraftingStamina(Hero.MainHero) - 10);
		PetsData.PlayerPet.PetMood = PetsData.PlayerPet.PetMood + (float)num3;
		if (PetsData.PlayerPet.PetMood > 100f)
		{
			PetsData.PlayerPet.PetMood = 100f;
		}
		TextObject val = new TextObject("{=strPetSystemVM233}Spend 10 stamina to pet your pet, increase ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strPetSystemVM234}mood", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + num3 + ((object)val2).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void FondleNegAct()
	{
	}

	public void Play()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		int num = 0;
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (PetsData.PlayerPet.PetFidelity > 99f)
		{
			val = new TextObject("{=strPetSystemVM235}No need to play", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM236}You have already built a solid relation with your pet, no need to play with it for now.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM237}Stop Playing", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM237}Stop Playing", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strPetSystemVM236}You have already built a solid relation with your pet, no need to play with it for now.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (Hero.MainHero.Gold > 1000)
		{
			val = new TextObject("{=strPetSystemVM238}Playing", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM239}Spend 1000 denars to buy some toys and play with you pet, increase relation by 5.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM240}Playing", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM241}Stop Playing", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val = new TextObject("{=strPetSystemVM242}Lack: denars", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM243}Not enough denars to buy toys for your pet!", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM244}Stop Playing", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM244}Stop Playing", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strPetSystemVM243}Not enough denars to buy toys for your pet!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)PlayPosAct, (Action)PlayNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
		else
		{
			InquiryData val8 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)PlayNegAct, (Action)PlayNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
	}

	private void PlayPosAct()
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		int num = Math.Max(Hero.MainHero.Level / 5, 1);
		int num2 = MBRandom.RandomInt(1, num + 2);
		int num3 = 3 + num2;
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 1000;
		PetsData.PlayerPet.PetFidelity = PetsData.PlayerPet.PetFidelity + (float)num3;
		if (PetsData.PlayerPet.PetFidelity >= 100f && PetsData.PlayerPet.PetTraining == 100f)
		{
			if (PetsData.PlayerPet.Level < 10)
			{
				PetsData.PlayerPet.PetTraining = 0f;
				PetsData.PlayerPet.PetFidelity = 0f;
				PetsData.PlayerPet.Level++;
				TextObject val = new TextObject("{=strPetSystemVM245}Pet Upgraded!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			}
			else
			{
				TextObject val2 = new TextObject("{=strPetSystemVM246}Maximum level reached.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
			}
		}
		else if (PetsData.PlayerPet.PetFidelity > 100f)
		{
			PetsData.PlayerPet.PetFidelity = 100f;
		}
		TextObject val3 = new TextObject("{=strPetSystemVM247}Spend 1000 denars to buy some toys and play with pet, increase ", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strPetSystemVM248}relation.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString() + num3 + ((object)val4).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void PlayNegAct()
	{
	}

	public void Train()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		int num = 0;
		CraftingCampaignBehavior campaignBehavior = CampaignBehaviorBase.GetCampaignBehavior<CraftingCampaignBehavior>();
		TextObject val;
		TextObject val2;
		TextObject val3;
		TextObject val4;
		if (PetsData.PlayerPet.PetTraining > 99f)
		{
			val = new TextObject("{=strPetSystemVM249}No need for training", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM250}Your pet has reached its full potential. No further need for training.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM251}Stop Training", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM251}Stop Training", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strPetSystemVM250}Your pet has reached its full potential, no need for further training.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
		}
		else if (Hero.MainHero.Gold > 1000 && campaignBehavior.GetHeroCraftingStamina(Hero.MainHero) > 10)
		{
			val = new TextObject("{=strPetSystemVM252}Training", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM253}Spend 1000 denars and 10 stamina to train your pet, increase 5 pet experience.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM254}Training", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM255}Stop Training", (Dictionary<string, object>)null);
			num = 1;
		}
		else
		{
			val = new TextObject("{=strPetSystemVM256}Lack: denars or stamina", (Dictionary<string, object>)null);
			val2 = new TextObject("{=strPetSystemVM257}You don't have enough stamina or denars to train your pet.", (Dictionary<string, object>)null);
			val3 = new TextObject("{=strPetSystemVM258}Stop Training", (Dictionary<string, object>)null);
			val4 = new TextObject("{=strPetSystemVM258}Stop Training", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strPetSystemVM257}You don't have enough stamina or denars to train your pet.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		}
		if (num == 1)
		{
			InquiryData val7 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, true, ((object)val3).ToString(), ((object)val4).ToString(), (Action)TrainPosAct, (Action)TrainNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val7, true, false);
		}
		else
		{
			InquiryData val8 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)TrainNegAct, (Action)TrainNegAct, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
	}

	private void TrainPosAct()
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		int num = Math.Max(Hero.MainHero.Level / 5, 1);
		int num2 = MBRandom.RandomInt(1, num + 1);
		int num3 = 3 + num2;
		CraftingCampaignBehavior campaignBehavior = CampaignBehaviorBase.GetCampaignBehavior<CraftingCampaignBehavior>();
		campaignBehavior.SetHeroCraftingStamina(Hero.MainHero, campaignBehavior.GetHeroCraftingStamina(Hero.MainHero) - 10);
		Hero mainHero = Hero.MainHero;
		mainHero.Gold -= 1000;
		PetsData.PlayerPet.PetTraining = PetsData.PlayerPet.PetTraining + (float)num3;
		if (PetsData.PlayerPet.PetTraining >= 100f && PetsData.PlayerPet.PetFidelity == 100f)
		{
			if (PetsData.PlayerPet.Level < 10)
			{
				PetsData.PlayerPet.PetTraining = 0f;
				PetsData.PlayerPet.PetFidelity = 0f;
				PetsData.PlayerPet.Level++;
				TextObject val = new TextObject("{=strPetSystemVM245}Pet Upgraded!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			}
			else
			{
				TextObject val2 = new TextObject("{=strPetSystemVM246}Maxium level reached.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
			}
		}
		else if (PetsData.PlayerPet.PetTraining > 100f)
		{
			PetsData.PlayerPet.PetTraining = 100f;
		}
		TextObject val3 = new TextObject("{=strPetSystemVM259}Spend 1000 denars and 10 stamina to train your pet, increase ", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strPetSystemVM260}pet experience", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString() + num3 + ((object)val4).ToString(), Colors.Green));
		RefreshPetData();
	}

	private void TrainNegAct()
	{
	}

	public void ExecuteChangePetName()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		GameTexts.SetVariable("MAX_LETTER_COUNT", 50);
		GameTexts.SetVariable("MIN_LETTER_COUNT", 1);
		TextObject val = new TextObject("{=strPetSystemVM261}Change Pet Name", (Dictionary<string, object>)null);
		InformationManager.ShowTextInquiry(new TextInquiryData(((object)val).ToString(), string.Empty, true, true, ((object)GameTexts.FindText("str_done", (string)null)).ToString(), ((object)GameTexts.FindText("str_cancel", (string)null)).ToString(), (Action<string>)OnChangeClanNameDone, (Action)null, false, (Func<string, Tuple<bool, string>>)null, "", ""), false, false);
	}

	private void OnChangeClanNameDone(string newClanName)
	{
		PetsData.PlayerPet.Name = newClanName.ToString();
		RefreshPetData();
	}

	public void Close()
	{
		PetMain.DeleteVMLayer();
	}

	private void AutoAdministrationMethod()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		AutoAdministration = !AutoAdministration;
		PetsData.PlayerPet.AutoAdministration = !PetsData.PlayerPet.AutoAdministration;
		AutoAdministration2 = !AutoAdministration2;
		PetsData.PlayerPet.AutoAdministration2 = !PetsData.PlayerPet.AutoAdministration2;
		if (AutoAdministration2)
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strPetSystemVM262}Auto feeding: on", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else
		{
			MBInformationManager.AddQuickInformation(new TextObject("{=strPetSystemVM263}Auto feeding: off", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
	}

	private void PetAuto()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		if (!AutoAdministration2)
		{
			return;
		}
		if (PetsData.PlayerPet.PetHunger <= 50f)
		{
			if (MobileParty.MainParty.ItemRoster.GetItemNumber(DefaultItems.Grain) > 0)
			{
				FeedPosAct();
			}
			else
			{
				TextObject val = new TextObject("{=strPetSystemVM208}Not enough grains!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			}
		}
		if (PetsData.PlayerPet.PetWater <= 50f)
		{
			if (Hero.MainHero.Gold > 100)
			{
				DrinkPosAct();
			}
			else
			{
				TextObject val2 = new TextObject("{=strPetSystemVM220}Not enough denars to feed your pet!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
			}
		}
		if (PetsData.PlayerPet.PetMood <= 50f)
		{
			CraftingCampaignBehavior campaignBehavior = CampaignBehaviorBase.GetCampaignBehavior<CraftingCampaignBehavior>();
			if (campaignBehavior.GetHeroCraftingStamina(Hero.MainHero) > 10)
			{
				FondlePosAct();
				return;
			}
			TextObject val3 = new TextObject("{=strPetSystemVM264}You don't have enough stamina to tend to your pet.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
		}
	}

	private void RefreshPetData()
	{
		_itemName = PetsData.PlayerPet.Name;
		_petName = PetsData.PlayerPet.Name;
		_petLevel = PetsData.PlayerPet.Level + _petCommonNumber;
		_petHealthy = PetsData.PlayerPet.Healthy + _petCommonNumber;
		_petHunger = $"{PetsData.PlayerPet.PetHunger:F}" + _petCommonNumber;
		_petWater = $"{PetsData.PlayerPet.PetWater:F}" + _petCommonNumber;
		_petMood = $"{PetsData.PlayerPet.PetMood:F}" + _petCommonNumber;
		_petFidelity = $"{PetsData.PlayerPet.PetFidelity:F}" + _petCommonNumber;
		_petTraining = $"{PetsData.PlayerPet.PetTraining:F}" + _petCommonNumber;
		_autoAdministration = PetsData.PlayerPet.AutoAdministration;
		_autoAdministration2 = PetsData.PlayerPet.AutoAdministration2;
		ItemName = ItemName;
		PetName = PetName;
		PetLevel = PetLevel;
		PetHealthy = PetHealthy;
		PetHunger = PetHunger;
		PetWater = PetWater;
		PetMood = PetMood;
		PetFidelity = PetFidelity;
		PetTrainging = PetTrainging;
	}

	public void ShowPetInformation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		TextObject val = new TextObject("{=strPetSystemVM265}When the hunger, thirst and mood are above 80, your pet is in the perfect condition. When above 50 ,it's in normal condition. When lower than 50, it's in poor condition. The pet will provide speed, morale, heal rate and spotting bonus to your party based on its condition. When relation and pet experience have all reached 100, it will upgrade. The pet can be upgraded to 10 level, each level above 1 will increase your party size for 5 and reduce party wage for 1%.", (Dictionary<string, object>)null);
		MBInformationManager.ShowHint(((object)val).ToString());
	}

	public void ExecuteEndHint()
	{
		InformationManager.HideTooltip();
	}
}
