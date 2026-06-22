using BaseOverhaul.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Library;

namespace TheLandOfSika.CustomGameModels;

public class CustomRansomValueCalculationModel : DefaultRansomValueCalculationModel
{
	public override int PrisonerRansomValue(CharacterObject prisoner, Hero sellerHero = null)
	{
		int num = ((DefaultRansomValueCalculationModel)this).PrisonerRansomValue(prisoner, sellerHero);
		if (sellerHero != null && sellerHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomAseraiTraderFeat))
		{
			num = MathF.Round((double)(float)num + (double)(float)num * 0.1);
		}
		return num;
	}
}
