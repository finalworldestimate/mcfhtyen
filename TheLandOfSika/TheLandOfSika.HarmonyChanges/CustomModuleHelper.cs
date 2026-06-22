using HarmonyLib;
using TaleWorlds.ModuleManager;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(ModuleHelper))]
internal class CustomModuleHelper
{
	[HarmonyPrefix]
	[HarmonyPatch("GetXmlPath")]
	public static bool LoadGetMergedXmlForManaged(string moduleId, string xmlName, ref string __result)
	{
		if (moduleId == "Native" && xmlName == "module_strings")
		{
			__result = ModuleHelper.GetModuleFullPath("TheLandOfSika") + "ModuleData/Sika_new_strings.xml";
			return false;
		}
		if (moduleId == "Sandbox" && xmlName == "module_strings")
		{
			__result = ModuleHelper.GetModuleFullPath("TheLandOfSika") + "ModuleData/Origin_native_strings.xml";
			return false;
		}
		return true;
	}
}
