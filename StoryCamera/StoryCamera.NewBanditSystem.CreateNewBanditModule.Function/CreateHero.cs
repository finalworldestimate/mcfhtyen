using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Helpers;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.NewBanditSystem.NewBanditGlobals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewBanditSystem.CreateNewBanditModule.Function;

public class CreateHero
{
	private event Func<Hero, Hero> HeroGoldEvent;

	private event Func<Hero, Hero> HeroEquipmentEvent;

	private event Func<Hero, Hero> HeroCharacterObjectEvent;

	private event Func<Hero, Hero> HeroGenderEvent;

	private event Func<Hero, Hero> HeroTrainEvent;

	private event Func<Hero, Hero> HeroCultureEvent;

	private event Func<Hero, Hero> HeroExtraFeaturesEvent;

	public CreateHero(ref Hero _hero, MobileParty mobileParty, Func<Hero, Hero> HeroExtraFeaturesEvent = null, Func<Hero, Hero> HeroEquipmentEvent = null, Func<Hero, Hero> HeroCharacterObjectEvent = null, Func<Hero, Hero> HeroGenderEvent = null, Func<Hero, Hero> HeroTrainEvent = null, Func<Hero, Hero> HeroCultureEvent = null)
	{
		this.HeroEquipmentEvent = HeroEquipmentEvent;
		this.HeroCharacterObjectEvent = HeroCharacterObjectEvent;
		this.HeroGenderEvent = HeroGenderEvent;
		this.HeroTrainEvent = HeroTrainEvent;
		this.HeroCultureEvent = HeroCultureEvent;
		this.HeroExtraFeaturesEvent = HeroExtraFeaturesEvent;
		HeroCharacterObjectEvent.Enable(ref _hero, HeroCharacterObjectDefault);
		_hero.Clan = mobileParty.ActualClan;
		HeroGenderEvent.Enable(ref _hero, HeroGenderDefault);
		this.HeroGoldEvent.Enable(ref _hero, HeroGoldDefault);
		mobileParty.MemberRoster.AddToCounts(_hero.CharacterObject, 1, false, 0, 0, true, 0);
		HeroEquipmentEvent.Enable(ref _hero, HeroEquipmentDefault);
		HeroTrainEvent.Enable(ref _hero, HeroTrainDefault);
		HeroCultureEvent.Enable(ref _hero, HeroCultureDefault);
		HeroExtraFeaturesEvent.Enable(ref _hero);
	}

	private Hero HeroCharacterObjectDefault(Hero _hero)
	{
		Hero val = SikaHeroCreator.SikaCreateHeroAtOccupation((Occupation)15);
		((MBObjectBase)val).StringId = ((MBObjectBase)val).StringId + "Bandit_Militia";
		bool flag = val.CanBecomePrisoner();
		val.ChangeState((CharacterStates)6);
		Traverse.Create((object)val.CharacterObject).Method("set_HiddenInEncylopedia", new object[1] { true }).GetValue();
		_hero = val;
		return _hero;
	}

	private Hero HeroGenderDefault(Hero _hero)
	{
		if (MBRandom.RandomInt(0, 2) == 0)
		{
			_hero.UpdatePlayerGender(true);
			_hero.FirstName.SetTextVariable("FEMALE", 1);
			StringHelpers.SetCharacterProperties("HERO", _hero.CharacterObject, _hero.FirstName, false);
		}
		return _hero;
	}

	private Hero HeroTrainDefault(Hero _hero)
	{
		if (BanditSystemDatas._settings.CanTrain)
		{
			Traverse.Create((object)_hero).Method("SetSkillValueInternal", new object[2]
			{
				DefaultSkills.Leadership,
				150
			}).GetValue();
			Traverse.Create((object)_hero).Method("SetPerkValueInternal", new object[2]
			{
				Leadership.VeteransRespect,
				true
			}).GetValue();
		}
		return _hero;
	}

	private Hero HeroCultureDefault(Hero _hero)
	{
		Hero hero = _hero;
		Clan val = Clan.BanditFactions.FirstOrDefault((Clan x) => hero.MapFaction.Name == x.Name);
		CultureObject culture;
		if (val != null)
		{
			culture = val.Culture;
		}
		else
		{
			Clan val2 = Clan.BanditFactions.FirstOrDefault();
			culture = ((val2 != null) ? val2.Culture : null);
		}
		hero.Culture = culture;
		_hero = hero;
		return _hero;
	}

	private Hero HeroEquipmentDefault(Hero _hero)
	{
		EquipmentHelper.AssignHeroEquipmentFromEquipment(_hero, Extensions.GetRandomElement<Equipment>((IReadOnlyList<Equipment>)BanditSystemDatas._banditEquipment));
		return _hero;
	}

	private Hero HeroGoldDefault(Hero _hero)
	{
		_hero.Gold = new Random().Next(1000, 10000);
		return _hero;
	}
}
