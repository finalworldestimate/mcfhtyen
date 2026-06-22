using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace SettlementSelfBuild.Utils;

public static class ExtensionIsSelfSettlement
{
	public static bool IsSelfSettlement(this Settlement settlement)
	{
		if (((MBObjectBase)settlement).StringId.Contains("elf") || ((MBObjectBase)settlement).StringId.Contains("witch"))
		{
			return false;
		}
		return !settlement.IsVillage && !settlement.IsCastle && !settlement.IsTown && !settlement.IsHideout;
	}
}
