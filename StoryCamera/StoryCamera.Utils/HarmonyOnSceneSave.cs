using HarmonyLib;
using SandBox;
using TaleWorlds.ModuleManager;

namespace StoryCamera.Utils;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class HarmonyOnSceneSave
{
	public static bool Prefix(ref string __result, SettlementPositionScript __instance)
	{
		__result = ModuleHelper.GetModuleFullPath("TheLandOfSika") + "ModuleData/settlements_distance_cache.bin";
		return false;
	}
}
