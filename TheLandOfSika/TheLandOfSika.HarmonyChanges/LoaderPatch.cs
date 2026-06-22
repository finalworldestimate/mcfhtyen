using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Localization;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch]
public class LoaderPatch
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.FirstMethod(typeof(LocalizedTextManager), (Func<MethodInfo, bool>)((MethodInfo method) => method.Name.Contains("LoadLanguage") && method.IsPrivate));
	}

	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		int num = -1;
		for (int i = 0; i < list.Count - 1; i++)
		{
			if (list[i].opcode == OpCodes.Ldstr && (string)list[i].operand == "English")
			{
				num = i;
				list[i].operand = string.Empty;
				break;
			}
		}
		return list;
	}
}
