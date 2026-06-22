using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.SaveSystem;

namespace StoryCamera.NewBanditSystem.NewBanditGlobals;

public class Settings
{
	[SaveableField(0)]
	public static Dictionary<string, Hero> getHero = new Dictionary<string, Hero>();

	[SaveableField(1)]
	public static List<MobileParty> mobileParties = new List<MobileParty>();

	[SaveableField(14)]
	public string XpGift = "1";

	[SaveableField(15)]
	public string GoldReward = "1";

	[SaveableProperty(2)]
	public bool CanTrain { get; private set; } = true;

	[SaveableProperty(3)]
	public int mergeStage1 { get; set; } = 100;

	[SaveableProperty(4)]
	public int mergeStage2 { get; set; } = 200;

	[SaveableProperty(5)]
	public int mergeStage3 { get; set; } = 300;

	[SaveableProperty(6)]
	public int mergeMaximum { get; set; } = 300;

	[SaveableProperty(7)]
	public int MinPartySize { get; set; } = 250;

	[SaveableProperty(8)]
	public float radius { get; private set; } = 2.5f;

	[SaveableProperty(9)]
	public int GrowthChance { get; private set; } = 50;

	[SaveableProperty(10)]
	public int GrowthPercent { get; private set; } = 1;

	[SaveableProperty(11)]
	public bool MilitiaSpawn { get; private set; } = true;

	[SaveableProperty(12)]
	public int SpawnSizeMultiplier { get; private set; } = 1;

	[SaveableProperty(13)]
	public int CooldownHours { get; private set; } = 24;

	[SaveableProperty(16)]
	public int MinPartySizeToConsiderMerge { get; private set; } = 10;

	[SaveableProperty(17)]
	public int RandomSplitChance { get; private set; } = 25;

	[SaveableProperty(18)]
	public int SplitStrengthPercent { get; private set; } = 80;

	[SaveableProperty(19)]
	public int SplitSizePercent { get; private set; } = 80;

	[SaveableProperty(20)]
	public int PartyStrengthPercent { get; private set; } = 90;

	[SaveableProperty(21)]
	public int MaxItemValue { get; private set; } = 3000;

	[SaveableProperty(22)]
	public int LooterUpgradePercent { get; private set; } = 25;

	[SaveableProperty(23)]
	public int MaxStrengthDeltaPercent { get; private set; } = 10;

	[SaveableProperty(24)]
	public int UpgradeUnitsPercent { get; private set; } = 25;

	[SaveableProperty(25)]
	public int GlobalPowerPercent { get; private set; } = 15;

	[SaveableProperty(26)]
	public int MaxTrainingTier { get; private set; } = 4;

	[SaveableProperty(27)]
	public bool Trackers { get; private set; }

	[SaveableProperty(28)]
	public int TrackedSizeMinimum { get; internal set; } = 50;

	[SaveableProperty(29)]
	public bool RandomBanners { get; internal set; } = true;

	[SaveableProperty(30)]
	public bool Debug { get; set; }

	[SaveableProperty(31)]
	public bool TestingMode { get; set; }

	public Settings()
	{
		Debug = true;
		CanTrain = true;
		RandomBanners = true;
		CooldownHours = 8;
		XpGift = "Hard";
		GoldReward = "一般";
		RandomSplitChance = 50;
		radius = 2.5f;
		SplitStrengthPercent = 0;
		SplitSizePercent = 0;
		PartyStrengthPercent = 125;
		MinPartySizeToConsiderMerge = 30;
		GrowthChance = 100;
		GrowthPercent = 3;
		MilitiaSpawn = true;
		SpawnSizeMultiplier = 1;
		MaxItemValue = 8000;
		LooterUpgradePercent = 66;
		MaxStrengthDeltaPercent = 100;
		UpgradeUnitsPercent = 33;
		GlobalPowerPercent = 25;
		MaxTrainingTier = 5;
		mergeStage1 = 100;
		MinPartySize = 250;
		mergeStage2 = 200;
		mergeStage3 = 300;
		mergeMaximum = 300;
	}
}
