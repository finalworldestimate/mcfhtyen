using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(SandBoxManager))]
internal class CustomSandBoxManager
{
	[HarmonyPostfix]
	[HarmonyPatch("Initialize")]
	public static void postInitialize(CampaignGameStarter gameStarter)
	{
	}
}
