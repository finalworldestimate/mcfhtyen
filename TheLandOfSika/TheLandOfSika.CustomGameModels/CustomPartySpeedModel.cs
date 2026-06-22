using System.Collections.Generic;
using BaseOverhaul.Utils;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TheLandOfSika.Behaviors;

namespace TheLandOfSika.CustomGameModels;

public class CustomPartySpeedModel : DefaultPartySpeedCalculatingModel
{
	private static readonly TextObject _textCargo = new TextObject("{=fSGY71wd}Cargo within capacity", (Dictionary<string, object>)null);

	private static readonly TextObject _textOverburdened = new TextObject("{=xgO3cCgR}Overburdened", (Dictionary<string, object>)null);

	private static readonly TextObject _textOverPartySize = new TextObject("{=bO5gL3FI}Men within party size", (Dictionary<string, object>)null);

	private static readonly TextObject _textOverPrisonerSize = new TextObject("{=Ix8YjLPD}Men within prisoner size", (Dictionary<string, object>)null);

	private static readonly TextObject _textCavalry = new TextObject("{=YVGtcLHF}Cavalry", (Dictionary<string, object>)null);

	private static readonly TextObject _textKhuzaitCavalryBonus = new TextObject("{=yi07dBks}Khuzait Cavalry Bonus", (Dictionary<string, object>)null);

	private static readonly TextObject _textMountedFootmen = new TextObject("{=5bSWSaPl}Footmen on horses", (Dictionary<string, object>)null);

	private static readonly TextObject _textWounded = new TextObject("{=aLsVKIRy}Wounded Members", (Dictionary<string, object>)null);

	private static readonly TextObject _textPrisoners = new TextObject("{=N6QTvjMf}Prisoners", (Dictionary<string, object>)null);

	private static readonly TextObject _textHerd = new TextObject("{=NhAMSaWU}Herd", (Dictionary<string, object>)null);

	private static readonly TextObject _textHighMorale = new TextObject("{=aDQcIGfH}High Morale", (Dictionary<string, object>)null);

	private static readonly TextObject _textLowMorale = new TextObject("{=ydspCDIy}Low Morale", (Dictionary<string, object>)null);

	private static readonly TextObject _textCaravan = new TextObject("{=vvabqi2w}Caravan", (Dictionary<string, object>)null);

	private static readonly TextObject _textDisorganized = new TextObject("{=JuwBb2Yg}Disorganized", (Dictionary<string, object>)null);

	private static readonly TextObject _movingInForest = new TextObject("{=rTFaZCdY}Forest", (Dictionary<string, object>)null);

	private static readonly TextObject _fordEffect = new TextObject("{=NT5fwUuJ}Fording", (Dictionary<string, object>)null);

	private static readonly TextObject _night = new TextObject("{=fAxjyMt5}Night", (Dictionary<string, object>)null);

	private static readonly TextObject _snow = new TextObject("{=vLjgcdgB}Snow", (Dictionary<string, object>)null);

	private static readonly TextObject _desert = new TextObject("{=ecUwABe2}Desert", (Dictionary<string, object>)null);

	private static readonly TextObject _sturgiaSnowBonus = new TextObject("{=0VfEGekD}Sturgia Snow Bonus", (Dictionary<string, object>)null);

	private static readonly TextObject _culture = GameTexts.FindText("str_culture", (string)null);

	private const float BaseSpeed = 5f;

	private const float MininumSpeed = 1f;

	private const float MovingAtForestEffect = -0.3f;

	private const float MovingAtWaterEffect = -0.3f;

	private const float MovingAtNightEffect = -0.25f;

	private const float MovingOnSnowEffect = -0.1f;

	private const float MovingInDesertEffect = -0.1f;

	private const float CavalryEffect = 0.4f;

	private const float MountedFootMenEffect = 0.2f;

	private const float HerdEffect = -0.4f;

	private const float WoundedEffect = -0.05f;

	private const float CargoEffect = -0.02f;

	private const float OverburdenedEffect = -0.4f;

	private const float HighMoraleThresold = 70f;

	private const float LowMoraleThresold = 30f;

	private const float HighMoraleEffect = 0.05f;

	private const float LowMoraleEffect = -0.1f;

	private const float DisorganizedEffect = -0.4f;

	public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Invalid comparison between Unknown and I4
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Invalid comparison between Unknown and I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Invalid comparison between Unknown and I4
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Invalid comparison between Unknown and I4
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Invalid comparison between Unknown and I4
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected O, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Invalid comparison between Unknown and I4
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Expected O, but got Unknown
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Expected O, but got Unknown
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Expected O, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		if (mobileParty.IsCustomParty && !MBMath.ApproximatelyEqualsTo(((CustomPartyComponent)mobileParty.PartyComponent).CustomPartyBaseSpeed, 0f, 1E-05f))
		{
			((ExplainedNumber)(ref finalSpeed))._002Ector(((CustomPartyComponent)mobileParty.PartyComponent).CustomPartyBaseSpeed, false, (TextObject)null);
		}
		PartyBase party = mobileParty.Party;
		TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace);
		Hero effectiveScout = mobileParty.EffectiveScout;
		if ((int)faceTerrainType == 10)
		{
			float num = 0f;
			if (effectiveScout != null && effectiveScout.GetPerkValue(Scouting.ForestKin))
			{
				for (int i = 0; i < mobileParty.MemberRoster.Count; i++)
				{
					if (((object)((BasicCharacterObject)mobileParty.MemberRoster.GetCharacterAtIndex(i)).DefaultFormationClass/*cast due to constrained. prefix*/).Equals((object)(FormationClass)0))
					{
						num += (float)mobileParty.MemberRoster.GetElementNumber(i);
					}
				}
			}
			float num2 = ((num / (float)mobileParty.MemberRoster.Count > 0.75f) ? (-0.15f) : (-0.3f));
			((ExplainedNumber)(ref finalSpeed)).AddFactor(num2, _movingInForest);
			if (PartyBaseHelper.HasFeat(mobileParty.Party, DefaultCulturalFeats.BattanianForestSpeedFeat))
			{
				float num3 = DefaultCulturalFeats.BattanianForestSpeedFeat.EffectBonus * (0f - num2);
				((ExplainedNumber)(ref finalSpeed)).AddFactor(num3, _culture);
			}
		}
		else if ((int)faceTerrainType == 0 || (int)faceTerrainType == 9 || (int)faceTerrainType == 8 || (int)faceTerrainType == 11)
		{
			((ExplainedNumber)(ref finalSpeed)).AddFactor(-0.3f, _fordEffect);
		}
		else if ((int)faceTerrainType == 5 || (int)faceTerrainType == 7)
		{
			if (!PartyBaseHelper.HasFeat(mobileParty.Party, DefaultCulturalFeats.AseraiDesertFeat))
			{
				((ExplainedNumber)(ref finalSpeed)).AddFactor(-0.1f, _desert);
			}
			if (effectiveScout != null && effectiveScout.GetPerkValue(Scouting.DesertBorn))
			{
				((ExplainedNumber)(ref finalSpeed)).AddFactor(Scouting.DesertBorn.PrimaryBonus, ((PropertyObject)Scouting.DesertBorn).Name);
			}
		}
		else if (((int)faceTerrainType == 4 || (int)faceTerrainType == 3) && effectiveScout != null && effectiveScout.GetPerkValue(Scouting.Pathfinder))
		{
			((ExplainedNumber)(ref finalSpeed)).AddFactor(Scouting.Pathfinder.PrimaryBonus, ((PropertyObject)Scouting.Pathfinder).Name);
		}
		MapWeatherModel mapWeatherModel = Campaign.Current.Models.MapWeatherModel;
		Vec2 position2D = mobileParty.Position2D;
		if (mapWeatherModel.GetIsSnowTerrainInPos(((Vec2)(ref position2D)).ToVec3(0f)))
		{
			((ExplainedNumber)(ref finalSpeed)).AddFactor(-0.1f, _snow);
			if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomSturgianRecruitUpgradeFeat))
			{
				((ExplainedNumber)(ref finalSpeed)).AddFactor(0.05f, new TextObject("{=strCustomFeats021}Freezing Place", (Dictionary<string, object>)null));
			}
		}
		if (Campaign.Current.IsNight)
		{
			((ExplainedNumber)(ref finalSpeed)).AddFactor(-0.25f, _night);
			if (effectiveScout != null && effectiveScout.GetPerkValue(Scouting.NightRunner))
			{
				((ExplainedNumber)(ref finalSpeed)).AddFactor(Scouting.NightRunner.PrimaryBonus, ((PropertyObject)Scouting.NightRunner).Name);
			}
		}
		else if (effectiveScout != null && effectiveScout.GetPerkValue(Scouting.DayTraveler))
		{
			((ExplainedNumber)(ref finalSpeed)).AddFactor(Scouting.DayTraveler.PrimaryBonus, ((PropertyObject)Scouting.DayTraveler).Name);
		}
		if (party.LeaderHero != null)
		{
			PerkHelper.AddEpicPerkBonusForCharacter(Scouting.UncannyInsight, party.LeaderHero.CharacterObject, DefaultSkills.Scouting, true, ref finalSpeed, 200);
		}
		if (effectiveScout != null)
		{
			if (effectiveScout.GetPerkValue(Scouting.ForcedMarch) && mobileParty.Morale > 75f)
			{
				((ExplainedNumber)(ref finalSpeed)).AddFactor(Scouting.ForcedMarch.PrimaryBonus, ((PropertyObject)Scouting.ForcedMarch).Name);
			}
			if ((int)mobileParty.DefaultBehavior == 6)
			{
				MobileParty targetParty = mobileParty.TargetParty;
				if (targetParty != null && targetParty.MapFaction.IsAtWarWith(mobileParty.MapFaction) && effectiveScout.GetPerkValue(Scouting.Tracker))
				{
					((ExplainedNumber)(ref finalSpeed)).AddFactor(Scouting.Tracker.SecondaryBonus, ((PropertyObject)Scouting.Tracker).Name);
				}
			}
		}
		Army army = mobileParty.Army;
		if (((army != null) ? army.LeaderParty : null) != null && mobileParty.Army.LeaderParty != mobileParty && mobileParty.AttachedTo != mobileParty.Army.LeaderParty && mobileParty.Army.LeaderParty.HasPerk(Tactics.CallToArms, false))
		{
			((ExplainedNumber)(ref finalSpeed)).AddFactor(Tactics.CallToArms.PrimaryBonus, ((PropertyObject)Tactics.CallToArms).Name);
		}
		if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomBattanianPositiveFeatThree))
		{
			((ExplainedNumber)(ref finalSpeed)).Add(0.1f, new TextObject("{=strCustomFeats008}Iron Amry", (Dictionary<string, object>)null), (TextObject)null);
		}
		if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomKhuzaitAnimalProductionFeat))
		{
			((ExplainedNumber)(ref finalSpeed)).Add(0.15f, new TextObject("{=strCustomFeats017}Ride With Horse", (Dictionary<string, object>)null), (TextObject)null);
		}
		if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomLomocaPositiveFeatThree))
		{
			((ExplainedNumber)(ref finalSpeed)).Add(0.1f, new TextObject("{=strCustomFeats033}Genral and Samurai", (Dictionary<string, object>)null), (TextObject)null);
		}
		((ExplainedNumber)(ref finalSpeed)).LimitMin(2f);
		if (mobileParty != null && mobileParty.Party != null && ((MBObjectBase)mobileParty).StringId.Contains("Bandit_Militia"))
		{
			((ExplainedNumber)(ref finalSpeed)).LimitMin(3f);
		}
		if (mobileParty != null && mobileParty.Party != null && mobileParty.ActualClan != null && SpecialClanBehavior.isSpecialMinor(mobileParty.ActualClan))
		{
			((ExplainedNumber)(ref finalSpeed)).LimitMin(4f);
		}
		return finalSpeed;
	}
}
