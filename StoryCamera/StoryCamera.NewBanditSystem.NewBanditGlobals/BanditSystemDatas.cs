using System;
using System.Collections.Generic;
using HarmonyLib;
using SandBox.ViewModelCollection.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;

namespace StoryCamera.NewBanditSystem.NewBanditGlobals;

internal class BanditSystemDatas
{
	[SaveableField(0)]
	internal static List<Banner> _banners = new List<Banner>();

	[SaveableField(1)]
	internal static Dictionary<MobileParty, ImageIdentifierVM> _partyImageMap = new Dictionary<MobileParty, ImageIdentifierVM>();

	[SaveableField(3)]
	internal static List<Settlement> _hideouts = new List<Settlement>();

	[SaveableField(4)]
	internal static MapMobilePartyTrackerVM _mobilePartyTrackerVM;

	[SaveableField(5)]
	internal static Random _rng = new Random();

	[SaveableField(6)]
	internal static List<Equipment> _banditEquipment = new List<Equipment>();

	[SaveableField(7)]
	internal static float _banditPowerPercent;

	[SaveableField(8)]
	internal static IEnumerable<CharacterObject> _recruits;

	[SaveableField(9)]
	internal static float _calculatedDatasPowerLimit;

	[SaveableField(10)]
	internal static float _datasBanditPower;

	[SaveableField(11)]
	internal static double _lastCalculated;

	[SaveableField(12)]
	internal static Dictionary<ItemTypeEnum, List<ItemObject>> _itemTypes = new Dictionary<ItemTypeEnum, List<ItemObject>>();

	[SaveableField(13)]
	internal static List<EquipmentElement> _equipmentItems = new List<EquipmentElement>();

	[SaveableField(14)]
	internal static float _calculatedMaxPartyStrength;

	[SaveableField(15)]
	internal static float _calculatedMaxPartySize;

	[SaveableField(16)]
	internal static int _minSplitSize = 0;

	[SaveableField(17)]
	internal static FieldRef<Settlement, List<Hero>> _heroesWithoutParty = AccessTools.FieldRefAccess<Settlement, List<Hero>>("_heroesWithoutPartyCache");

	[SaveableField(18)]
	internal static List<ItemObject> _arrows = new List<ItemObject>();

	[SaveableField(19)]
	internal static List<ItemObject> _bolts = new List<ItemObject>();

	[SaveableField(20)]
	internal static Settings _settings = new Settings();

	[SaveableField(21)]
	public static Dictionary<Settlement, Dictionary<MobileParty, float>> _settlementDistanceOfTheMobilePartyFromTheHideout = new Dictionary<Settlement, Dictionary<MobileParty, float>>();

	[SaveableField(22)]
	public static Dictionary<Settlement, int> _refugeesCountOfHideout = new Dictionary<Settlement, int>();

	[SaveableField(23)]
	public static Dictionary<MobileParty, Settlement> _equal = new Dictionary<MobileParty, Settlement>();

	[SaveableField(24)]
	public static List<MobileParty> mobileParties = new List<MobileParty>();

	[SaveableField(25)]
	public static List<MobileParty> mobileParties2 = new List<MobileParty>();

	[SaveableField(26)]
	public static Dictionary<Clan, MobileParty> NumberOfRobbers3 = new Dictionary<Clan, MobileParty>();

	[SaveableField(27)]
	public static Dictionary<Clan, MobileParty> NumberOfRobbers2;

	[SaveableField(28)]
	public static bool equalPosition2D = false;

	[SaveableField(29)]
	public static bool open = true;

	[SaveableField(32)]
	internal static readonly Dictionary<string, int> _difficultyXpMap = new Dictionary<string, int>
	{
		{ "关闭", 0 },
		{ "一般", 300 },
		{ "Hard", 600 },
		{ "非常困难", 900 }
	};

	[SaveableField(33)]
	internal static readonly Dictionary<string, int> _goldMap = new Dictionary<string, int>
	{
		{ "微薄", 250 },
		{ "一般", 500 },
		{ "丰厚", 900 },
		{ "非常丰厚", 2000 }
	};

	[SaveableField(34)]
	public static int count = 0;

	[SaveableField(36)]
	public static Dictionary<string, CharacterObject> _createMyCharacterObject = new Dictionary<string, CharacterObject>();

	[SaveableField(37)]
	public static Dictionary<string, Hero> _createMyHero = new Dictionary<string, Hero>();

	[SaveableField(38)]
	public static List<ItemObject> Mounts;

	[SaveableField(39)]
	public static List<ItemObject> Saddles;

	[SaveableProperty(30)]
	public static Dictionary<Clan, MobileParty> NumberOfRobbers
	{
		get
		{
			Dictionary<Clan, MobileParty> dictionary = new Dictionary<Clan, MobileParty>();
			foreach (Clan banditFaction in Clan.BanditFactions)
			{
				dictionary.Add(banditFaction, null);
			}
			return dictionary;
		}
		set
		{
			NumberOfRobbers = value;
		}
	}

	[SaveableProperty(31)]
	internal static float Variance => MBRandom.RandomFloatRanged(0.8f, 1.2f);
}
