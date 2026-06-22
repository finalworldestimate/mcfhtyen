using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace BaseOverhaul.Utils;

public class CustomDefaultFeats : DefaultCulturalFeats
{
	public static class Cultural
	{
		public static FeatObject CustomAseraiTraderFeat => Instance._CustomcultureAseraiPositiveFeatOne;

		public static FeatObject CustomAseraiDesertFeat => Instance._CustomcultureAseraiPositiveFeatTwo;

		public static FeatObject CustomAseraiPostiveFeatThree => Instance._CustomcultureAseraiPositiveFeatThree;

		public static FeatObject CustomAseraiNegativeWageFeat => Instance._CustomcultureAseraiNegativeFeat;

		public static FeatObject CustomAseraiNegativeFeatTwo => Instance._CustomcultureAseraiNegativeFeatTwo;

		public static FeatObject CustomBattanianForestFeat => Instance._CustomcultureBattaniaPositiveFeatOne;

		public static FeatObject CustomBattanianMilitiaFeat => Instance._CustomcultureBattaniaPositiveFeatTwo;

		public static FeatObject CustomBattanianPositiveFeatThree => Instance._CustomcultureBattaniaPositiveFeatThree;

		public static FeatObject CustomBattanianNegativeConstructionFeat => Instance._CustomcultureBattaniaNegativeFeat;

		public static FeatObject CustomBattanianNegativeFeatTwo => Instance._CustomcultureBattaniaNegativeFeatTwo;

		public static FeatObject CustomEmpireWageFeat => Instance._CustomcultureEmpirePositiveFeatOne;

		public static FeatObject CustomEmpireArmyInfluenceFeat => Instance._CustomcultureEmpirePositiveFeatTwo;

		public static FeatObject CustomEmpirePositiveFeatThree => Instance._CustomcultureEmpirePositiveFeatThree;

		public static FeatObject CustomEmpireNegativeHearthFeat => Instance._CustomcultureEmpireNegativeFeat;

		public static FeatObject CustomEmpireNegativeFeatTwo => Instance._CustomcultureEmpireNegativeFeatTwo;

		public static FeatObject CustomKhuzaitRecruitUpgradeFeat => Instance._CustomcultureKhuzaitPositiveFeatOne;

		public static FeatObject CustomKhuzaitAnimalProductionFeat => Instance._CustomcultureKhuzaitPositiveFeatTwo;

		public static FeatObject CustomKhuzaitPositiveFeatThree => Instance._CustomcultureKhuzaitPositiveFeatThree;

		public static FeatObject CustomKhuzaitNegativeTaxFeat => Instance._CustomcultureKhuzaitNegativeFeat;

		public static FeatObject CustomKhuzaitNegativeFeatTwo => Instance._CustomcultureKhuzaitNegativeFeatTwo;

		public static FeatObject CustomSturgianRecruitUpgradeFeat => Instance._CustomcultureSturgiaPositiveFeatOne;

		public static FeatObject CustomSturgianArmyCohesionFeat => Instance._CustomcultureSturgiaPositiveFeatTwo;

		public static FeatObject CustomSturgianPositiveFeatThree => Instance._CustomcultureSturgiaPositiveFeatThree;

		public static FeatObject CustomSturgianNegativeDecisionPenaltyFeat => Instance._CustomcultureSturgiaNegativeFeat;

		public static FeatObject CustomSturgianNegativeFeatTwo => Instance._CustomcultureSturgiaNegativeFeatTwo;

		public static FeatObject CustomVlandianRenownMercenaryFeat => Instance._CustomcultureVlandiaPositiveFeatOne;

		public static FeatObject CustomVlandianCastleVillageProductionFeat => Instance._CustomcultureVlandiaPositiveFeatTwo;

		public static FeatObject CustomVlandianCastlePositiveFeatThree => Instance._CustomcultureVlandiaPositiveFeatThree;

		public static FeatObject CustomVlandianNegativeInfluenceFeat => Instance._CustomcultureVlandiaNegativeFeat;

		public static FeatObject CustomVlandianNegativeInfluenceFeatTwo => Instance._CustomcultureVlandiaNegativeFeatTwo;

		public static FeatObject CustomLomocaWageFeat => Instance._CustomcultureLomocaPositiveFeatOne;

		public static FeatObject CustomLomocaArmyInfluenceFeat => Instance._CustomcultureLomocaPositiveFeatTwo;

		public static FeatObject CustomLomocaPositiveFeatThree => Instance._CustomcultureLomocaPositiveFeatThree;

		public static FeatObject CustomLomocaNegativeHearthFeat => Instance._CustomcultureLomocaNegativeFeat;

		public static FeatObject CustomLomocaNegativeFeatTwo => Instance._CustomcultureLomocaNegativeFeatTwo;

		public static FeatObject CustomYarianForestFeat => Instance._CustomcultureYarianPositiveFeatOne;

		public static FeatObject CustomYarianMilitiaFeat => Instance._CustomcultureYarianPositiveFeatTwo;

		public static FeatObject CustomYarianPositiveFeatThree => Instance._CustomcultureYarianPositiveFeatThree;

		public static FeatObject CustomYarianNegativeConstructionFeat => Instance._CustomcultureYarianNegativeFeat;

		public static FeatObject CustomYarianNegativeFeatTwo => Instance._CustomcultureYarianNegativeFeatTwo;
	}

	public static CustomDefaultFeats Instance = new CustomDefaultFeats();

	private FeatObject _CustomcultureAseraiPositiveFeatOne;

	private FeatObject _CustomcultureAseraiPositiveFeatTwo;

	private FeatObject _CustomcultureAseraiPositiveFeatThree;

	private FeatObject _CustomcultureAseraiNegativeFeat;

	private FeatObject _CustomcultureAseraiNegativeFeatTwo;

	private FeatObject _CustomcultureBattaniaPositiveFeatOne;

	private FeatObject _CustomcultureBattaniaPositiveFeatTwo;

	private FeatObject _CustomcultureBattaniaPositiveFeatThree;

	private FeatObject _CustomcultureBattaniaNegativeFeat;

	private FeatObject _CustomcultureBattaniaNegativeFeatTwo;

	private FeatObject _CustomcultureEmpirePositiveFeatOne;

	private FeatObject _CustomcultureEmpirePositiveFeatTwo;

	private FeatObject _CustomcultureEmpirePositiveFeatThree;

	private FeatObject _CustomcultureEmpireNegativeFeat;

	private FeatObject _CustomcultureEmpireNegativeFeatTwo;

	private FeatObject _CustomcultureKhuzaitPositiveFeatOne;

	private FeatObject _CustomcultureKhuzaitPositiveFeatTwo;

	private FeatObject _CustomcultureKhuzaitPositiveFeatThree;

	private FeatObject _CustomcultureKhuzaitNegativeFeat;

	private FeatObject _CustomcultureKhuzaitNegativeFeatTwo;

	private FeatObject _CustomcultureSturgiaPositiveFeatOne;

	private FeatObject _CustomcultureSturgiaPositiveFeatTwo;

	private FeatObject _CustomcultureSturgiaPositiveFeatThree;

	private FeatObject _CustomcultureSturgiaNegativeFeat;

	private FeatObject _CustomcultureSturgiaNegativeFeatTwo;

	private FeatObject _CustomcultureVlandiaPositiveFeatOne;

	private FeatObject _CustomcultureVlandiaPositiveFeatTwo;

	private FeatObject _CustomcultureVlandiaPositiveFeatThree;

	private FeatObject _CustomcultureVlandiaNegativeFeat;

	private FeatObject _CustomcultureVlandiaNegativeFeatTwo;

	private FeatObject _CustomcultureLomocaPositiveFeatOne;

	private FeatObject _CustomcultureLomocaPositiveFeatTwo;

	private FeatObject _CustomcultureLomocaPositiveFeatThree;

	private FeatObject _CustomcultureLomocaNegativeFeat;

	private FeatObject _CustomcultureLomocaNegativeFeatTwo;

	private FeatObject _CustomcultureYarianPositiveFeatOne;

	private FeatObject _CustomcultureYarianPositiveFeatTwo;

	private FeatObject _CustomcultureYarianPositiveFeatThree;

	private FeatObject _CustomcultureYarianNegativeFeat;

	private FeatObject _CustomcultureYarianNegativeFeatTwo;

	public CustomDefaultFeats()
	{
		RegisterAll();
	}

	private void RegisterAll()
	{
		_CustomcultureAseraiPositiveFeatOne = Create("CustomAseraiPositiveFeatOne");
		_CustomcultureAseraiPositiveFeatTwo = Create("CustomAseraiPositiveFeatTwo");
		_CustomcultureAseraiPositiveFeatThree = Create("CustomAseraiPositiveFeatThree");
		_CustomcultureAseraiNegativeFeat = Create("CustomAseraiNegativeFeat");
		_CustomcultureAseraiNegativeFeatTwo = Create("CustomAseraiNegativeFeatTwo");
		_CustomcultureBattaniaPositiveFeatOne = Create("CustomBattanianPositiveFeatOne");
		_CustomcultureBattaniaPositiveFeatTwo = Create("CustomBattanianPositiveFeatTwo");
		_CustomcultureBattaniaPositiveFeatThree = Create("CustomBattanianPositiveFeatThree");
		_CustomcultureBattaniaNegativeFeat = Create("CustomBattanianNegativeFeat");
		_CustomcultureBattaniaNegativeFeatTwo = Create("CustomBattanianNegativeFeatTwo");
		_CustomcultureEmpirePositiveFeatOne = Create("CustomEmpirePositiveFeatOne");
		_CustomcultureEmpirePositiveFeatTwo = Create("CustomEmpirePositiveFeatTwo");
		_CustomcultureEmpirePositiveFeatThree = Create("CustomEmpirePositiveFeatThree");
		_CustomcultureEmpireNegativeFeat = Create("CustomEmpireNegativeFeat");
		_CustomcultureEmpireNegativeFeatTwo = Create("CustomEmpireNegativeFeatTwo");
		_CustomcultureKhuzaitPositiveFeatOne = Create("CustomKhuzaitPositiveFeatOne");
		_CustomcultureKhuzaitPositiveFeatTwo = Create("CustomKhuzaitPositiveFeatTwo");
		_CustomcultureKhuzaitPositiveFeatThree = Create("CustomKhuzaitPositiveFeatThree");
		_CustomcultureKhuzaitNegativeFeat = Create("CustomKhuzaitNegativeFeat");
		_CustomcultureKhuzaitNegativeFeatTwo = Create("CustomKhuzaitNegativeFeatTwo");
		_CustomcultureSturgiaPositiveFeatOne = Create("CustomSturgiaPositiveFeatOne");
		_CustomcultureSturgiaPositiveFeatTwo = Create("CustomSturgiaPositiveFeatTwo");
		_CustomcultureSturgiaPositiveFeatThree = Create("CustomSturgiaPositiveFeatThree");
		_CustomcultureSturgiaNegativeFeat = Create("CustomSturgiaNegativeFeat");
		_CustomcultureSturgiaNegativeFeatTwo = Create("CustomSturgiaNegativeFeatTwo");
		_CustomcultureVlandiaPositiveFeatOne = Create("CustomVlandiaPositiveFeatOne");
		_CustomcultureVlandiaPositiveFeatTwo = Create("CustomVlandiaPositiveFeatTwo");
		_CustomcultureVlandiaPositiveFeatThree = Create("CustomVlandiaPositiveFeatThree");
		_CustomcultureVlandiaNegativeFeat = Create("CustomVlandiaNegativeFeat");
		_CustomcultureVlandiaNegativeFeatTwo = Create("CustomVlandiaNegativeFeatTwo");
		_CustomcultureLomocaPositiveFeatOne = Create("CustomLomocaPositiveFeatOne");
		_CustomcultureLomocaPositiveFeatTwo = Create("CustomLomocaPositiveFeatTwo");
		_CustomcultureLomocaPositiveFeatThree = Create("CustomLomocaPositiveFeatThree");
		_CustomcultureLomocaNegativeFeat = Create("CustomLomocaNegativeFeat");
		_CustomcultureLomocaNegativeFeatTwo = Create("CustomLomocaNegativeFeatTwo");
		_CustomcultureYarianPositiveFeatOne = Create("CustomYarianPositiveFeatOne");
		_CustomcultureYarianPositiveFeatTwo = Create("CustomYarianPositiveFeatTwo");
		_CustomcultureYarianPositiveFeatThree = Create("CustomYarianPositiveFeatThree");
		_CustomcultureYarianNegativeFeat = Create("CustomYarianNegativeFeat");
		_CustomcultureYarianNegativeFeatTwo = Create("CustomYarianNegativeFeatTwo");
		InitializeAll();
	}

	private FeatObject Create(string stringId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		return Game.Current.ObjectManager.RegisterPresumedObject<FeatObject>(new FeatObject(stringId));
	}

	private void InitializeAll()
	{
		_CustomcultureAseraiPositiveFeatOne.Initialize("{=!}CustomAseraiPositiveFeatOne", "{=strSikaCultureFeat001}Slave Empire: Prisoner in your party consume 50% less food and prisoner trade generate 10% more revenue.", 0.5f, true, (AdditionType)1);
		_CustomcultureAseraiPositiveFeatTwo.Initialize("{=!}CustomAseraiPositiveFeatTwo", "{=strSikaCultureFeat002}Desert Wanderer: No speed penalty in the desert and spotting distance +1 in deserts.", 1f, true, (AdditionType)1);
		_CustomcultureAseraiPositiveFeatThree.Initialize("{=!}CustomAseraiPositiveFeatThree", "{=strSikaCultureFeat003}Plutocracy: Party size +10.", 10f, true, (AdditionType)1);
		_CustomcultureAseraiNegativeFeat.Initialize("{=!}CustomAseraiNegativeFeat", "{=strSikaCultureFeat004}Freedom Cry: Party morale -2.", 2f, false, (AdditionType)1);
		_CustomcultureAseraiNegativeFeatTwo.Initialize("{=!}CustomAseraiNegativeFeatTwo", "{=strSikaCultureFeat005}The Great Desert: Clan influence -0.5 per day.", 1f, false, (AdditionType)1);
		_CustomcultureBattaniaPositiveFeatOne.Initialize("{=!}CustomBattanianPositiveFeatOne", "{=strSikaCultureFeat006}Tribal Alliance: Clan influence -0.5 per day.", 0.5f, true, (AdditionType)1);
		_CustomcultureBattaniaPositiveFeatTwo.Initialize("{=!}CustomBattanianPositiveFeatTwo", "{=strSikaCultureFeat007}Master Of Wild: Heal rate +2.", 1f, true, (AdditionType)1);
		_CustomcultureBattaniaPositiveFeatThree.Initialize("{=!}CustomBattanianPositiveFeatThree", "{=strSikaCultureFeat008}Unbreakable Army: Party morale +3, speed +0.1.", 0.1f, true, (AdditionType)1);
		_CustomcultureBattaniaNegativeFeat.Initialize("{=!}CustomBattanianNegativeFeat", "{=strSikaCultureFeat009}Barbarous: Town prosperity growth rate -5%.", -0.05f, false, (AdditionType)1);
		_CustomcultureBattaniaNegativeFeatTwo.Initialize("{=!}CustomBattanianNegativeFeatTwo", "{=strSikaCultureFeat010}Reckless Charge: Spotting distance -1.", -0.1f, false, (AdditionType)1);
		_CustomcultureEmpirePositiveFeatOne.Initialize("{=!}EmpirePositiveFeatOne", "{=strSikaCultureFeat011}Fertile Land: Village hearths increase rate +1 and villages generate 10% more recruits.", -0.2f, true, (AdditionType)1);
		_CustomcultureEmpirePositiveFeatTwo.Initialize("{=!}EmpirePositiveFeatTwo", "{=strSikaCultureFeat012}Agricultural Master: 10% production bonus to food in villages.", 0.25f, true, (AdditionType)1);
		_CustomcultureEmpirePositiveFeatThree.Initialize("{=!}EmpirePositiveFeatThree", "{=strSikaCultureFeat013}Will to Defend: 5% less troop wage.", 0.25f, true, (AdditionType)1);
		_CustomcultureEmpireNegativeFeat.Initialize("{=!}EmpireNegativeFeat", "{=strSikaCultureFeat014}Corrupt: Tax income -5%.", -0.2f, false, (AdditionType)1);
		_CustomcultureEmpireNegativeFeatTwo.Initialize("{=!}EmpireNegativeFeatTwo", "{=strSikaCultureFeat015}Separatist Factions: Army cohesion increase cost -10%.", -0.2f, false, (AdditionType)1);
		_CustomcultureKhuzaitPositiveFeatOne.Initialize("{=!}CustomKhuzaitPositiveFeatOne", "{=strSikaCultureFeat016}Spirit Of Nomad: Recruiting and upgrading mounted troops are 10% cheaper.", -0.1f, true, (AdditionType)1);
		_CustomcultureKhuzaitPositiveFeatTwo.Initialize("{=!}CustomKhuzaitPositiveFeatTwo", "{=strSikaCultureFeat017}Horse Whisperer: Party speed +0.15.", 0.15f, true, (AdditionType)1);
		_CustomcultureKhuzaitPositiveFeatThree.Initialize("{=!}CustomKhuzaitPositiveFeatThree", "{=strSikaCultureFeat018}Seasoned Warriors: Troop daily experience +2.", 0.25f, true, (AdditionType)1);
		_CustomcultureKhuzaitNegativeFeat.Initialize("{=!}CustomKhuzaitNegativeFeat", "{=strSikaCultureFeat019}Fragile Fortifications: Town security -1 per day.", -0.2f, false, (AdditionType)1);
		_CustomcultureKhuzaitNegativeFeatTwo.Initialize("{=!}CustomKhuzaitNegativeFeatTwo", "{=strSikaCultureFeat020}Agressor: 20% slower on town construction, 10% less tax income from towns.", -0.2f, false, (AdditionType)1);
		_CustomcultureSturgiaPositiveFeatOne.Initialize("{=!}CustomSturgiaPositiveFeatOne", "{=strSikaCultureFeat021}Land Of Forst: Party morale +2, spotting distance +1, heal rate +0.5 in winter. party speed +0.05 on snow.", 2f, true, (AdditionType)1);
		_CustomcultureSturgiaPositiveFeatTwo.Initialize("{=!}CustomSturgiaPositiveFeatTwo", "{=strSikaCultureFeat022}Taiga Hunters: Archer recruit and upgrade cost -10%", -0.1f, true, (AdditionType)1);
		_CustomcultureSturgiaPositiveFeatThree.Initialize("{=!}CustomSturgiaPositiveFeatThree", "{=strSikaCultureFeat023}Marauder: Gain 5% more money from battle loot and looting villages.", 0.5f, true, (AdditionType)1);
		_CustomcultureSturgiaNegativeFeat.Initialize("{=!}CustomSturgiaNegativeFeat", "{=strSikaCultureFeat024}Loose Alliance: 10% more influence cost when calling lords to join armies, army speed -0.05, morale -1.", 0.2f, false, (AdditionType)1);
		_CustomcultureSturgiaNegativeFeatTwo.Initialize("{=!}CustomSturgiaNegativeFeatTwo", "{=strSikaCultureFeat025}Greedy: Troop wage +5%.", 0.5f, false, (AdditionType)1);
		_CustomcultureVlandiaPositiveFeatOne.Initialize("{=!}CustomVlandiaPositiveFeatOne", "{=strSikaCultureFeat026}Honor Of War: Gain 5% more influence and renown from battle.", 0.05f, true, (AdditionType)1);
		_CustomcultureVlandiaPositiveFeatTwo.Initialize("{=!}CustomVlandiaPositiveFeatTwo", "{=strSikaCultureFeat027}Master Merchant: Sell price penalty for trade goods -10%, sell price penalty for equipments -5%.", 2f, true, (AdditionType)1);
		_CustomcultureVlandiaPositiveFeatThree.Initialize("{=!}CustomVlandiaPositiveFeatThree", "{=strSikaCultureFeat028}Elite Leaders: Town loyalty +0.5 per day, prosperity growth +5%, project build speed +5%.", 0.05f, true, (AdditionType)1);
		_CustomcultureVlandiaNegativeFeat.Initialize("{=!}CustomVlandiaNegativeFeat", "{=strSikaCultureFeat029}Lavish: Town food consume +10% , troop recruit cost +5%.", 0.05f, false, (AdditionType)1);
		_CustomcultureVlandiaNegativeFeatTwo.Initialize("{=!}CustomVlandiaNegativeFeatTwo", "{=strSikaCultureFeat030}Chaotic Rule: Village daily production -5%, ruler income -5%.", 0.2f, false, (AdditionType)1);
		_CustomcultureLomocaPositiveFeatOne.Initialize("{=!}CustomLomocaPositiveFeatOne", "{=strSikaCultureFeat031}Refromist: Town project build speed +10%, party morale +2.", 0.05f, true, (AdditionType)1);
		_CustomcultureLomocaPositiveFeatTwo.Initialize("{=!}CustomLomocaPositiveFeatTwo", "{=strSikaCultureFeat032}Monocultural Society: +1 security and 0.2 loyalty to towns that have the same culture with the owner clan.", 2f, true, (AdditionType)1);
		_CustomcultureLomocaPositiveFeatThree.Initialize("{=!}CustomLomocaPositiveFeatThree", "{=strSikaCultureFeat033}Shogunate: Lord party speed +0.1, -5% recruit cost for lords.", 0.05f, true, (AdditionType)1);
		_CustomcultureLomocaNegativeFeat.Initialize("{=!}CustomLomocaNegativeFeat", "{=strSikaCultureFeat034}Cruelty:-1 security and 0.5 loyalty to towns that have the same culture with the owner clan.", 0.05f, false, (AdditionType)1);
		_CustomcultureLomocaNegativeFeatTwo.Initialize("{=!}CustomLomocaNegativeFeatTwo", "{=strSikaCultureFeat035}Unpopulated Lands: 10% production penalty to food in villages.", 0.2f, false, (AdditionType)1);
		_CustomcultureYarianPositiveFeatOne.Initialize("{=!}CustomYarianPositiveFeatOne", "{=strSikaCultureFeat036}Rule by Faith: Coming Soon!", 0.5f, true, (AdditionType)1);
		_CustomcultureYarianPositiveFeatTwo.Initialize("{=!}CustomYarianPositiveFeatTwo", "{=strSikaCultureFeat037}Jungle Dweller: Speed +0.5 in jungle, archer upgrade cost -10%.", 1f, true, (AdditionType)1);
		_CustomcultureYarianPositiveFeatThree.Initialize("{=!}CustomYarianPositiveFeatThree", "{=strSikaCultureFeat038}Primal Fighters: Troop heal rate +5, army speed +0.2.", 0.1f, true, (AdditionType)1);
		_CustomcultureYarianNegativeFeat.Initialize("{=!}CustomYarianNegativeFeat", "{=strSikaCultureFeat039}Primitive Craftsmanship: Town prosperity growth +5%, project build speed +5%.", -0.05f, false, (AdditionType)1);
		_CustomcultureYarianNegativeFeatTwo.Initialize("{=!}CustomYarianNegativeFeatTwo", "{=strSikaCultureFeat040}Strategic Passivity: Coming Soon!", -0.1f, false, (AdditionType)1);
	}
}
