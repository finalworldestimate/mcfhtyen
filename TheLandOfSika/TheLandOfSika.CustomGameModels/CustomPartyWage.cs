using System.Collections.Generic;
using BaseOverhaul.Utils;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace TheLandOfSika.CustomGameModels;

internal class CustomPartyWage : DefaultPartyWageModel
{
	public override ExplainedNumber GetTotalWage(MobileParty mobileParty, bool includeDescriptions = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		ExplainedNumber totalWage = ((DefaultPartyWageModel)this).GetTotalWage(mobileParty, includeDescriptions);
		if (mobileParty.LeaderHero == Hero.MainHero && PetsData.PlayerPet != null && PetsData.PlayerPet.Level > 1)
		{
			int num = PetsData.PlayerPet.Level - 1;
			((ExplainedNumber)(ref totalWage)).AddFactor((float)(-num) * 0.01f, new TextObject("{=strSikaPetState005}Pet Perfect Training", (Dictionary<string, object>)null));
		}
		if (mobileParty != null && mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomEmpirePositiveFeatThree))
		{
			((ExplainedNumber)(ref totalWage)).AddFactor(-0.049999997f, new TextObject("{=strCustomFeats013}Protection Wish", (Dictionary<string, object>)null));
		}
		if (mobileParty != null && mobileParty.LeaderHero != null && mobileParty.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomSturgianNegativeFeatTwo))
		{
			((ExplainedNumber)(ref totalWage)).Add(0.049999997f, new TextObject("{=strCustomFeats025}Enrich Desire", (Dictionary<string, object>)null), (TextObject)null);
		}
		return totalWage;
	}
}
