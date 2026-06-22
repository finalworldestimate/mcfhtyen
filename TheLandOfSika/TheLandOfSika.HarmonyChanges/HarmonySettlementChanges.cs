using HarmonyLib;
using SettlementSelfBuild.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class HarmonySettlementChanges
{
	public static void Postfix(ref Clan __result, Settlement __instance)
	{
		if (((MBObjectBase)__instance).StringId.Contains("elf") || ((MBObjectBase)__instance).StringId.Contains("witch"))
		{
			__result = CampaignData.NeutralFaction;
		}
		else if (__instance.IsSelfSettlement())
		{
			__result = Hero.MainHero.Clan;
		}
	}
}
