using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(ChangeKingdomAction))]
internal class CustomChangeKingdomAction
{
	[HarmonyPrefix]
	[HarmonyPatch("ApplyInternal")]
	public static bool ApplyInternal_Prefix(Clan clan, Kingdom newKingdom, ChangeKingdomActionDetail detail, int awardMultiplier = 0, bool byRebellion = false, bool showNotification = true)
	{
		if (isNonMobilePartyClan(clan))
		{
			return false;
		}
		return true;
	}

	public static bool isNonMobilePartyClan(Clan clan)
	{
		if (clan != null)
		{
			bool flag = ((MBObjectBase)clan).StringId.Contains("slave_clan_mnr_01");
			bool flag2 = ((MBObjectBase)clan).StringId.Contains("dark_wave_knight");
			bool flag3 = ((MBObjectBase)clan).StringId.Contains("devour_demons_army");
			bool flag4 = ((MBObjectBase)clan).StringId.Contains("blood_lotus_revenge_legion");
			bool flag5 = ((MBObjectBase)clan).StringId.Contains("white_frost_temple_army");
			bool flag6 = ((MBObjectBase)clan).StringId.Contains("evil_flame_invader");
			bool flag7 = ((MBObjectBase)clan).StringId.Contains("obscure_soul_inquisition");
			if (flag || flag2 || flag3 || flag4 || flag5 || flag6 || flag7)
			{
				return true;
			}
		}
		return false;
	}
}
