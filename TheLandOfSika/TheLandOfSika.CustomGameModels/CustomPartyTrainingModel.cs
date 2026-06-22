using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TheLandOfSika.CustomGameModels;

public class CustomPartyTrainingModel : DefaultPartyTrainingModel
{
	public override int CalculateXpGainFromBattles(FlattenedTroopRosterElement troopRosterElement, PartyBase party)
	{
		int num = ((FlattenedTroopRosterElement)(ref troopRosterElement)).XpGained;
		if ((party.MapEvent.IsPlayerSimulation || !party.MapEvent.IsPlayerMapEvent) && party.MobileParty.HasPerk(Leadership.TrustedCommander, true))
		{
			num += MathF.Round((float)num * (Leadership.TrustedCommander.SecondaryBonus * 0.01f));
		}
		return num;
	}

	public override int GenerateSharedXp(CharacterObject troop, int xp, MobileParty mobileParty)
	{
		float num = (float)xp * 0.05f;
		if (((BasicCharacterObject)troop).IsHero && !mobileParty.HasPerk(Leadership.LeaderOfMasses, true))
		{
			return 0;
		}
		if (((BasicCharacterObject)troop).IsRanged && troop.IsRegular && mobileParty.HasPerk(Leadership.MakeADifference, true))
		{
			num += num * 0.01f * Leadership.MakeADifference.SecondaryBonus;
		}
		if (((BasicCharacterObject)troop).IsMounted && troop.IsRegular && mobileParty.HasPerk(Leadership.LeadByExample, true))
		{
			num += num * 0.01f * Leadership.LeadByExample.SecondaryBonus;
		}
		return (int)num;
	}

	public override ExplainedNumber GetEffectiveDailyExperience(MobileParty mobileParty, TroopRosterElement troop)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		ExplainedNumber result = default(ExplainedNumber);
		if (mobileParty.IsLordParty && !((BasicCharacterObject)troop.Character).IsHero && (mobileParty.Army == null || mobileParty.Army.LeaderParty != MobileParty.MainParty) && mobileParty.MapEvent == null && (mobileParty.Party.Owner == null || mobileParty.Party.Owner.Clan != Clan.PlayerClan))
		{
			if (mobileParty.LeaderHero != null && mobileParty.LeaderHero == mobileParty.ActualClan.Leader)
			{
				((ExplainedNumber)(ref result)).Add(15f + (float)troop.Character.Tier * 3f, (TextObject)null, (TextObject)null);
			}
			else
			{
				((ExplainedNumber)(ref result)).Add(10f + (float)troop.Character.Tier * 2f, (TextObject)null, (TextObject)null);
			}
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Leadership.CombatTips, false))
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Leadership.CombatTips), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Leadership.RaiseTheMeek, false) && troop.Character.Tier < 3)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Leadership.RaiseTheMeek), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsGarrison)
		{
			Settlement currentSettlement = mobileParty.CurrentSettlement;
			if (((currentSettlement != null) ? currentSettlement.Town.Governor : null) != null && mobileParty.CurrentSettlement.Town.Governor.GetPerkValue(Bow.BullsEye))
			{
				((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Bow.BullsEye), (TextObject)null, (TextObject)null);
			}
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Polearm.Drills, true))
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Polearm.Drills), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(OneHanded.MilitaryTradition, false) && ((BasicCharacterObject)troop.Character).IsInfantry)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(OneHanded.MilitaryTradition), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Athletics.WalkItOff, true) && !((BasicCharacterObject)troop.Character).IsMounted && mobileParty.IsMoving)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Athletics.WalkItOff), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Throwing.Saddlebags, true) && ((BasicCharacterObject)troop.Character).IsInfantry)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Throwing.Saddlebags), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Athletics.AGoodDaysRest, true) && !((BasicCharacterObject)troop.Character).IsMounted && !mobileParty.IsMoving && mobileParty.CurrentSettlement != null)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Athletics.AGoodDaysRest), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Bow.Trainer, true) && ((BasicCharacterObject)troop.Character).IsRanged)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Bow.Trainer), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Crossbow.RenownMarksmen, false) && ((BasicCharacterObject)troop.Character).IsRanged)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Crossbow.RenownMarksmen), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.IsMoving)
		{
			if (mobileParty.Morale > 75f)
			{
				PerkHelper.AddPerkBonusForParty(Scouting.ForcedMarch, mobileParty, false, ref result);
			}
			if (mobileParty.ItemRoster.TotalWeight > (float)mobileParty.InventoryCapacity)
			{
				PerkHelper.AddPerkBonusForParty(Scouting.Unburdened, mobileParty, false, ref result);
			}
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Steward.SevenVeterans, false) && troop.Character.Tier >= 4)
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Steward.SevenVeterans), (TextObject)null, (TextObject)null);
		}
		if (mobileParty.IsActive && mobileParty.HasPerk(Steward.DrillSergant, false))
		{
			((ExplainedNumber)(ref result)).Add((float)GetPerkExperiencesForTroops(Steward.DrillSergant), (TextObject)null, (TextObject)null);
		}
		if (((BasicCultureObject)troop.Character.Culture).IsBandit)
		{
			PerkHelper.AddPerkBonusForParty(Roguery.NoRestForTheWicked, mobileParty, true, ref result);
		}
		return result;
	}

	public override int GetHourlyUpgradeXpFromTraining(MobileParty party)
	{
		Settlement currentSettlement = party.CurrentSettlement;
		if (currentSettlement != null)
		{
			Town town = currentSettlement.Town;
		}
		ExplainedNumber val = default(ExplainedNumber);
		((ExplainedNumber)(ref val))._002Ector(0f, false, (TextObject)null);
		return MathF.Round(((ExplainedNumber)(ref val)).ResultNumber);
	}

	public override int GetMaxTrainedTroops(MobileParty mobileParty)
	{
		return 3;
	}

	public override int GetXpReward(CharacterObject character)
	{
		int num = ((BasicCharacterObject)character).Level + 6;
		return num * num / 3;
	}

	private int GetPerkExperiencesForTroops(PerkObject perk)
	{
		if (perk == Leadership.CombatTips || perk == Leadership.RaiseTheMeek || perk == OneHanded.MilitaryTradition || perk == Crossbow.RenownMarksmen || perk == Steward.SevenVeterans || perk == Steward.DrillSergant)
		{
			return MathF.Round(perk.PrimaryBonus);
		}
		if (perk == Polearm.Drills || perk == Athletics.WalkItOff || perk == Athletics.AGoodDaysRest || perk == Bow.Trainer || perk == Bow.BullsEye || perk == Throwing.Saddlebags)
		{
			return MathF.Round(perk.SecondaryBonus);
		}
		return 0;
	}
}
