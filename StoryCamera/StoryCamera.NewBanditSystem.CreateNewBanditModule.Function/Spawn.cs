using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Helpers;
using SandBox.View.Map;
using SandBox.ViewModelCollection.Map;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Behaviors;
using StoryCamera.NewBanditSystem.NewBanditGlobals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace StoryCamera.NewBanditSystem.CreateNewBanditModule.Function;

internal class Spawn
{
	private Random random = new Random();

	public MobileParty CreateNewBandit(Clan clan)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		List<Settlement> list = Settlement.FindAll((Func<Settlement, bool>)((Settlement x) => x.IsHideout)).ToList();
		Hero _hero = HeroCreator.CreateHeroAtOccupation((Occupation)15, Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)list));
		MobileParty mobileParty = BanditPartyComponent.CreateBanditParty("Bandit_Militia", clan, Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)BanditSystemDatas._hideouts).Hideout, false);
		mobileParty.ActualClan = clan;
		new CreateHero(ref _hero, mobileParty);
		MobilePartyAttribute(ref _hero, ref mobileParty);
		TroopRoster memberRoster = TroopRoster.CreateDummyTroopRoster();
		TroopRoster prisonerRoster = TroopRoster.CreateDummyTroopRoster();
		CreateTroopRoster(ref clan, ref memberRoster, ref prisonerRoster, 0.5);
		mobileParty.InitializeMobilePartyAroundPosition(memberRoster, prisonerRoster, ((SettlementComponent)Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)BanditSystemDatas._hideouts).Hideout).Settlement.Position2D, 10f, 5f);
		InformationMessage(mobileParty);
		CreateMobilePartyTrackerVM(ref mobileParty);
		return mobileParty;
	}

	public void CreateTroopRoster(ref Clan clan, ref TroopRoster memberRoster, ref TroopRoster prisonerRoster, double ratio)
	{
		for (int i = 0; i < CreateNewBanditBehaviors.BanditCharacters[clan].Count; i++)
		{
			int num = (int)((double)(float)BanditSystemDatas._settings.MinPartySize * Math.Pow(ratio, i + 1));
			if (i != CreateNewBanditBehaviors.BanditCharacters[clan].Count - 1)
			{
				memberRoster.AddToCounts(CreateNewBanditBehaviors.BanditCharacters[clan][i], num, false, 0, 0, true, -1);
				continue;
			}
			memberRoster.AddToCounts(CreateNewBanditBehaviors.BanditCharacters[clan][i], num, false, 0, 0, true, -1);
			memberRoster.AddToCounts(CreateNewBanditBehaviors.BanditCharacters[clan][0], BanditSystemDatas._settings.MinPartySize - memberRoster.TotalManCount, false, 0, 0, true, -1);
		}
	}

	public CharacterObject TroopGetRandomElement(CharacterObject BasicTroop)
	{
		if (random.Next(0, 2) == 0)
		{
			return BasicTroop;
		}
		if (BasicTroop.UpgradeTargets != null && BasicTroop.UpgradeTargets.Length != 0)
		{
			return TroopGetRandomElement(Extensions.GetRandomElement<CharacterObject>(BasicTroop.UpgradeTargets));
		}
		return BasicTroop;
	}

	public void MobilePartyAttribute(ref Hero hero, ref MobileParty mobileParty)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		mobileParty.ShouldJoinPlayerBattles = true;
		TextObject val = new TextObject("{=strNewBanditSystem1001}Bandit Army ", (Dictionary<string, object>)null);
		string text = ((object)hero.FirstName).ToString() + ((object)val).ToString();
		mobileParty.SetCustomName(new TextObject(text, (Dictionary<string, object>)null));
		mobileParty.ChangePartyLeader(hero);
	}

	public void InformationMessage(MobileParty mobileParty)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		Settlement val = SettlementHelper.FindNearestSettlement((Func<Settlement, bool>)((Settlement p) => p != null && p.IsFortification), (IMapPoint)(object)mobileParty);
		TextObject val2 = new TextObject("{=strNewBanditSystem1002}Hear about that ", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strNewBanditSystem1003}Hang around ", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString() + ((object)mobileParty.Name).ToString() + ((object)val3).ToString() + ((object)val.Name).ToString(), Colors.Red));
	}

	public void CreateMobilePartyTrackerVM(ref MobileParty mobileParty1)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		MobileParty mobileParty2 = mobileParty1;
		MapMobilePartyTrackerVM mobilePartyTrackerVM = BanditSystemDatas._mobilePartyTrackerVM;
		MobilePartyTrackItemVM val = ((mobilePartyTrackerVM != null) ? ((IEnumerable<MobilePartyTrackItemVM>)mobilePartyTrackerVM.Trackers)?.FirstOrDefault((MobilePartyTrackItemVM t) => t.TrackedParty == mobileParty2) : null);
		MobilePartyTrackItemVM val2 = val;
		if (BanditSystemDatas._settings.Trackers && val2 == null && mobileParty2.MemberRoster.TotalManCount >= BanditSystemDatas._settings.TrackedSizeMinimum)
		{
			val2 = new MobilePartyTrackItemVM(mobileParty2, MapScreen.Instance.MapCamera, (Action<Vec2>)null);
			MapMobilePartyTrackerVM mobilePartyTrackerVM2 = BanditSystemDatas._mobilePartyTrackerVM;
			if (mobilePartyTrackerVM2 != null)
			{
				((Collection<MobilePartyTrackItemVM>)(object)mobilePartyTrackerVM2.Trackers)?.Add(val2);
			}
		}
		else if (val2 != null)
		{
			((Collection<MobilePartyTrackItemVM>)(object)BanditSystemDatas._mobilePartyTrackerVM.Trackers).Remove(val2);
		}
		mobileParty1 = mobileParty2;
	}
}
