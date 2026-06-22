using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TheLandOfSika.CustomGameModels;

internal class CustomPartyTroopUpgradeModel : DefaultPartyTroopUpgradeModel
{
	public override int GetXpCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
	{
		if (upgradeTarget != null && characterObject.UpgradeTargets.Contains(upgradeTarget))
		{
			int tier = upgradeTarget.Tier;
			int num = 0;
			for (int i = characterObject.Tier + 1; i <= tier; i++)
			{
				if (i <= 1)
				{
					num += 150;
					continue;
				}
				switch (i)
				{
				case 2:
					num += 400;
					break;
				case 3:
					num += 800;
					break;
				case 4:
					num += 1300;
					break;
				case 5:
					num += 2000;
					break;
				case 6:
					num += 2600;
					break;
				case 7:
					num += 3000;
					break;
				default:
				{
					int num2 = ((BasicCharacterObject)upgradeTarget).Level + 4;
					num += (int)(1.333f * (float)num2 * (float)num2);
					break;
				}
				}
			}
			return num;
		}
		return 100000000;
	}
}
