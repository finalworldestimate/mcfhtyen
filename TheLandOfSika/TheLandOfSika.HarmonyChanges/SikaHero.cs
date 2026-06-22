using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(Hero))]
public class SikaHero
{
	[HarmonyPostfix]
	[HarmonyPatch("CanDie")]
	public static void Postfix(KillCharacterActionDetail causeOfDeath, Hero __instance, ref bool __result)
	{
	}

	[HarmonyPostfix]
	[HarmonyPatch("CanBecomePrisoner")]
	public static void PostCanBecomePrisonerfix(Hero __instance, ref bool __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)__instance.Occupation == 31)
		{
			__result = false;
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch("CanBeGovernorOrHavePartyRole")]
	public static void PostCanBeGovernorOrHavePartyRolefix(Hero __instance, ref bool __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)__instance.Occupation == 31)
		{
			__result = false;
		}
	}
}
