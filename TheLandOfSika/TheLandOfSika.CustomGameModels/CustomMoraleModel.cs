using System.Collections.Generic;
using BaseOverhaul.Utils;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace TheLandOfSika.CustomGameModels;

internal class CustomMoraleModel : DefaultPartyMoraleModel
{
	public override ExplainedNumber GetEffectivePartyMorale(MobileParty mobileParty, bool includeDescription = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		ExplainedNumber effectivePartyMorale = ((DefaultPartyMoraleModel)this).GetEffectivePartyMorale(mobileParty, includeDescription);
		if (mobileParty == MobileParty.MainParty && PetsData.PlayerPet != null)
		{
			if (PetsData.PlayerPet.PetBaseGrade == 4)
			{
				((ExplainedNumber)(ref effectivePartyMorale)).Add(6f, new TextObject("{=strTheLandOfSikaOhtersText1101}Pet Perfect state", (Dictionary<string, object>)null), (TextObject)null);
			}
			else if (PetsData.PlayerPet.PetBaseGrade == 3)
			{
				((ExplainedNumber)(ref effectivePartyMorale)).Add(3f, new TextObject("{=strTheLandOfSikaOhtersText1102}Pet Satisfied state", (Dictionary<string, object>)null), (TextObject)null);
			}
			else if (PetsData.PlayerPet.PetBaseGrade == 2)
			{
				((ExplainedNumber)(ref effectivePartyMorale)).Add(1f, new TextObject("{=strTheLandOfSikaOhtersText1103}Pet Basic state", (Dictionary<string, object>)null), (TextObject)null);
			}
			else if (PetsData.PlayerPet.PetBaseGrade == 1)
			{
				((ExplainedNumber)(ref effectivePartyMorale)).Add(-1f, new TextObject("{=strTheLandOfSikaOhtersText1104}Pet Low state", (Dictionary<string, object>)null), (TextObject)null);
			}
			else
			{
				((ExplainedNumber)(ref effectivePartyMorale)).Add(-3f, new TextObject("{=strTheLandOfSikaOhtersText1105}Pet Dying state", (Dictionary<string, object>)null), (TextObject)null);
			}
		}
		if (mobileParty != null && mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomAseraiNegativeWageFeat))
		{
			((ExplainedNumber)(ref effectivePartyMorale)).Add(-2f, new TextObject("{=strCustomFeats004}Yearn Of Freedom", (Dictionary<string, object>)null), (TextObject)null);
		}
		if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomBattanianPositiveFeatThree))
		{
			((ExplainedNumber)(ref effectivePartyMorale)).Add(3f, new TextObject("{=strCustomFeats008}Iron Amry", (Dictionary<string, object>)null), (TextObject)null);
		}
		return effectivePartyMorale;
	}
}
