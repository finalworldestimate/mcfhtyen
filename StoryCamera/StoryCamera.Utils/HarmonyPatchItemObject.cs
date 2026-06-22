using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;

namespace StoryCamera.Utils;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class HarmonyPatchItemObject
{
	public delegate void SkillsRequired(ref SkillObject __result, ItemObject __instance);

	public static List<SkillsRequired> skillsRequiredList = new List<SkillsRequired>();

	public static bool Prefix(ref SkillObject __result, ItemObject __instance, ref List<SkillsRequired> __state)
	{
		__result = null;
		if (__instance.PrimaryWeapon != null)
		{
			__result = __instance.PrimaryWeapon.RelevantSkill;
		}
		else if (__instance.HasHorseComponent)
		{
			__result = DefaultSkills.Riding;
		}
		__state = skillsRequiredList;
		return false;
	}

	public static void Postfix(ref SkillObject __result, ItemObject __instance, ref List<SkillsRequired> __state)
	{
		foreach (SkillsRequired item in __state)
		{
			item(ref __result, __instance);
		}
	}

	public static void AddskillsRequired(params SkillsRequired[] skillsRequireds)
	{
		foreach (SkillsRequired skillsRequired in skillsRequireds)
		{
			if (skillsRequired != null)
			{
				skillsRequiredList.Add(skillsRequired);
			}
		}
	}
}
