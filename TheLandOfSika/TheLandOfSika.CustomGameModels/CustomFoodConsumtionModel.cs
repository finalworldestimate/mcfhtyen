using BaseOverhaul.Utils;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TheLandOfSika.CustomGameModels;

public class CustomFoodConsumtionModel : DefaultMobilePartyFoodConsumptionModel
{
	public override ExplainedNumber CalculateDailyFoodConsumptionf(MobileParty party, ExplainedNumber baseConsumption)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = 0; i < party.MemberRoster.Count; i++)
		{
			if (((BasicCultureObject)party.MemberRoster.GetCharacterAtIndex(i).Culture).IsBandit)
			{
				num += party.MemberRoster.GetElementNumber(i);
			}
		}
		for (int j = 0; j < party.PrisonRoster.Count; j++)
		{
			if (((BasicCultureObject)party.PrisonRoster.GetCharacterAtIndex(j).Culture).IsBandit)
			{
				num += party.PrisonRoster.GetElementNumber(j);
			}
		}
		int num2 = party.Party.NumberOfPrisoners / 2;
		if (party.LeaderHero != null && party.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomAseraiTraderFeat))
		{
			num2 = party.Party.NumberOfPrisoners / 4;
		}
		int num3 = party.Party.NumberOfAllMembers + num2;
		if (party.LeaderHero != null && party.LeaderHero.GetPerkValue(Roguery.Promises) && num != 0)
		{
			num3 += (int)((float)num * Roguery.Promises.PrimaryBonus * 0.01f);
		}
		num3 = ((num3 < 1) ? 1 : num3);
		float num4 = (0f - (float)num3) / 20f;
		ExplainedNumber result = default(ExplainedNumber);
		((ExplainedNumber)(ref result))._002Ector(num4, false, (TextObject)null);
		CalculatePerkEffects(party, ref result);
		return result;
	}

	public override bool DoesPartyConsumeFood(MobileParty mobileParty)
	{
		if (mobileParty.LeaderHero == null)
		{
			return false;
		}
		return mobileParty.IsActive && (mobileParty.LeaderHero == null || mobileParty.LeaderHero.IsNotable || mobileParty.LeaderHero.Clan == Clan.PlayerClan || mobileParty.LeaderHero.IsMinorFactionHero) && !mobileParty.IsGarrison && !mobileParty.IsCommonAreaParty && !mobileParty.IsCaravan && !mobileParty.IsBandit && !mobileParty.IsMilitia && !mobileParty.IsVillager;
	}

	private void CalculatePerkEffects(MobileParty party, ref ExplainedNumber result)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		PerkHelper.AddPerkBonusForParty(Athletics.Spartan, party, false, ref result);
		PerkHelper.AddPerkBonusForParty(Steward.Spartan, party, true, ref result);
		if (party.EffectiveQuartermaster != null)
		{
			PerkHelper.AddEpicPerkBonusForCharacter(Steward.PriceOfLoyalty, party.EffectiveQuartermaster.CharacterObject, DefaultSkills.Steward, true, ref result, 200);
		}
		TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace);
		if ((int)faceTerrainType == 10 || (int)faceTerrainType == 3)
		{
			PerkHelper.AddPerkBonusForParty(Scouting.Foragers, party, true, ref result);
		}
		if (party.IsGarrison && party.CurrentSettlement != null && party.CurrentSettlement.Town.IsUnderSiege)
		{
			PerkHelper.AddPerkBonusForTown(Athletics.StrongLegs, party.CurrentSettlement.Town, ref result);
		}
		if (party.Army != null)
		{
			PerkHelper.AddPerkBonusForParty(Steward.StiffUpperLip, party, true, ref result);
		}
		if (party.SiegeEvent?.BesiegerCamp != null)
		{
			if (((object)party.SiegeEvent.BesiegerCamp.BesiegerParty).Equals((object)party.Party) && party.HasPerk(Steward.SoundReserves, true))
			{
				PerkHelper.AddPerkBonusForParty(Steward.SoundReserves, party, false, ref result);
			}
			if (party.HasPerk(Steward.MasterOfPlanning, false))
			{
				((ExplainedNumber)(ref result)).AddFactor(Steward.MasterOfPlanning.PrimaryBonus, ((PropertyObject)Steward.MasterOfPlanning).Name);
			}
		}
	}
}
