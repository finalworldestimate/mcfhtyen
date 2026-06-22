using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(ChangeGovernorAction))]
internal class CustomChangeGovernorAction
{
	[HarmonyPrefix]
	[HarmonyPatch("ApplyGiveUpInternal")]
	public static bool ApplyGiveUpInternal_Prefix(Hero governor)
	{
		if (governor != null && governor.GovernorOf != null && governor.GovernorOf.Governor != null)
		{
			return true;
		}
		return false;
	}
}
