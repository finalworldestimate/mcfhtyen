using System.Collections.Generic;
using BaseOverhaul.Utils;
using HarmonyLib;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(DefaultPartySizeLimitModel))]
internal static class CustomPartySize
{
	private static class Texts
	{
		public static readonly TextObject _baseSizeText = GameTexts.FindText("str_base_size", (string)null);

		public static readonly TextObject _factionLeaderText = GameTexts.FindText("str_faction_leader_bonus", (string)null);

		public static readonly TextObject _clanTierText = GameTexts.FindText("str_clan_tier_bonus", (string)null);

		public static readonly TextObject _quarterMasterText = GameTexts.FindText("str_clan_role", "quartermaster");

		public static readonly TextObject _randomSizeBonusTemporary = new TextObject("{=hynFV8jC}Extra size bonus (Perk-like Effect)", (Dictionary<string, object>)null);

		public static readonly TextObject _leadershipPerkUltimateLeaderBonusText = GameTexts.FindText("str_leadership_perk_bonus", (string)null);

		public static readonly TextObject _petBonusText = new TextObject("{=strTheLandOfSikaOhtersText1201}Pet Special Addition", (Dictionary<string, object>)null);
	}

	[HarmonyPrefix]
	[HarmonyPatch("CalculateMobilePartyMemberSizeLimit")]
	private static bool PetsAddPartySize(MobileParty party, ref ExplainedNumber __result, bool includeDescriptions = false)
	{
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Expected O, but got Unknown
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Expected O, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		ExplainedNumber result2 = default(ExplainedNumber);
		((ExplainedNumber)(ref result2))._002Ector(20f, includeDescriptions, Texts._baseSizeText);
		if (party.LeaderHero != null && party.LeaderHero.Clan != null && !party.IsCaravan)
		{
			if (party.MapFaction != null && party.MapFaction.IsKingdomFaction && party.LeaderHero.MapFaction.Leader == party.LeaderHero)
			{
				((ExplainedNumber)(ref result2)).Add(20f, Texts._factionLeaderText, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(OneHanded.Prestige))
			{
				((ExplainedNumber)(ref result2)).Add(OneHanded.Prestige.SecondaryBonus, ((PropertyObject)OneHanded.Prestige).Name, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(TwoHanded.Hope))
			{
				((ExplainedNumber)(ref result2)).Add(TwoHanded.Hope.SecondaryBonus, ((PropertyObject)TwoHanded.Hope).Name, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(Athletics.HavingGoing))
			{
				((ExplainedNumber)(ref result2)).Add(Athletics.HavingGoing.SecondaryBonus, ((PropertyObject)Athletics.HavingGoing).Name, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(Bow.MerryMen))
			{
				((ExplainedNumber)(ref result2)).Add(Bow.MerryMen.PrimaryBonus, ((PropertyObject)Bow.MerryMen).Name, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(Tactics.HordeLeader))
			{
				((ExplainedNumber)(ref result2)).Add(Tactics.HordeLeader.PrimaryBonus, ((PropertyObject)Tactics.HordeLeader).Name, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(Scouting.MountedScouts))
			{
				((ExplainedNumber)(ref result2)).Add(Scouting.MountedScouts.SecondaryBonus, ((PropertyObject)Scouting.MountedScouts).Name, (TextObject)null);
			}
			if (party.LeaderHero.GetPerkValue(Leadership.Authority))
			{
				((ExplainedNumber)(ref result2)).Add(Leadership.Authority.SecondaryBonus, ((PropertyObject)Leadership.Authority).Name, (TextObject)null);
			}
			Clan actualClan = party.ActualClan;
			bool flag;
			if (actualClan == null)
			{
				flag = false;
			}
			else
			{
				Hero leader = actualClan.Leader;
				flag = ((leader != null) ? new bool?(leader.GetPerkValue(Leadership.LeaderOfMasses)) : ((bool?)null)) == true;
			}
			if (flag)
			{
				int num = 0;
				foreach (Settlement settlement in party.ActualClan.Settlements)
				{
					if (settlement.IsTown)
					{
						num++;
					}
				}
				float num2 = (float)num * Leadership.LeaderOfMasses.PrimaryBonus;
				if (num2 > 0f)
				{
					((ExplainedNumber)(ref result2)).Add(num2, ((PropertyObject)Leadership.LeaderOfMasses).Name, (TextObject)null);
				}
			}
			if (party.LeaderHero.Clan.Leader == party.LeaderHero)
			{
				if (party.LeaderHero.Clan.Tier >= 5 && party.MapFaction.IsKingdomFaction && ((Kingdom)party.MapFaction).ActivePolicies.Contains(DefaultPolicies.NobleRetinues))
				{
					((ExplainedNumber)(ref result2)).Add(40f, ((PropertyObject)DefaultPolicies.NobleRetinues).Name, (TextObject)null);
				}
				if (party.MapFaction.IsKingdomFaction && party.MapFaction.Leader == party.LeaderHero && ((Kingdom)party.MapFaction).ActivePolicies.Contains(DefaultPolicies.RoyalGuard))
				{
					((ExplainedNumber)(ref result2)).Add(60f, ((PropertyObject)DefaultPolicies.RoyalGuard).Name, (TextObject)null);
				}
				if (party.LeaderHero.Clan.Tier > 0)
				{
					((ExplainedNumber)(ref result2)).Add((float)(party.LeaderHero.Clan.Tier * 25), Texts._clanTierText, (TextObject)null);
				}
			}
			else if (party.LeaderHero.Clan.Tier > 0)
			{
				((ExplainedNumber)(ref result2)).Add((float)(party.LeaderHero.Clan.Tier * 15), Texts._clanTierText, (TextObject)null);
			}
			((ExplainedNumber)(ref result2)).Add((float)(party.EffectiveQuartermaster.GetSkillValue(DefaultSkills.Steward) / 4), Texts._quarterMasterText, (TextObject)null);
			AddMobilePartyLeaderPartySizePerkEffects(party, ref result2);
			AddUltimateLeaderPerkEffectForPartySize(party, ref result2);
		}
		else if (party.IsCaravan)
		{
			if (party.Party.Owner == Hero.MainHero)
			{
				((ExplainedNumber)(ref result2)).Add(10f, Texts._randomSizeBonusTemporary, (TextObject)null);
			}
			else
			{
				Hero owner = party.Party.Owner;
				if (owner != null && owner.IsNotable)
				{
					((ExplainedNumber)(ref result2)).Add((float)(10 * ((party.Party.Owner.Power < 100f) ? 1 : ((party.Party.Owner.Power < 200f) ? 2 : 3))), Texts._randomSizeBonusTemporary, (TextObject)null);
				}
			}
		}
		else if (party.IsVillager)
		{
			((ExplainedNumber)(ref result2)).Add(40f, Texts._randomSizeBonusTemporary, (TextObject)null);
		}
		if (party.LeaderHero != null && party.LeaderHero == Hero.MainHero && PetsData.PlayerPet != null && PetsData.PlayerPet.Level > 1)
		{
			int num3 = PetsData.PlayerPet.Level - 1;
			((ExplainedNumber)(ref result2)).Add((float)(num3 * 5), new TextObject("{=strSikaPetState005}Pet", (Dictionary<string, object>)null), (TextObject)null);
		}
		if (party.LeaderHero != null && party.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomAseraiPostiveFeatThree))
		{
			((ExplainedNumber)(ref result2)).Add(10f, new TextObject("{=strCustomFeats003}Chaebol Lord", (Dictionary<string, object>)null), (TextObject)null);
		}
		__result = result2;
		return result;
	}

	private static void AddUltimateLeaderPerkEffectForPartySize(MobileParty party, ref ExplainedNumber result)
	{
		if (party.LeaderHero != null)
		{
			Hero leader = party.LeaderHero.Clan.Leader;
			if (leader != null && leader.GetSkillValue(DefaultSkills.Leadership) > 250 && party.LeaderHero.Clan.Leader.GetPerkValue(Leadership.UltimateLeader))
			{
				((ExplainedNumber)(ref result)).Add((float)(party.LeaderHero.Clan.Leader.GetSkillValue(DefaultSkills.Leadership) - 250) * Leadership.UltimateLeader.PrimaryBonus, Texts._leadershipPerkUltimateLeaderBonusText, (TextObject)null);
			}
		}
	}

	private static void AddMobilePartyLeaderPartySizePerkEffects(MobileParty party, ref ExplainedNumber result)
	{
		if (party.LeaderHero != null && party.LeaderHero.GetPerkValue(Leadership.UpliftingSpirit))
		{
			((ExplainedNumber)(ref result)).Add(Leadership.UpliftingSpirit.SecondaryBonus, ((PropertyObject)Leadership.UpliftingSpirit).Name, (TextObject)null);
		}
	}
}
