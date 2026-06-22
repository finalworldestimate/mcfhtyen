using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Localization;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(MBTextManager), "GetLocalizedText", new Type[] { typeof(string) })]
public class EnglishLanguagePatch
{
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
			}
		}
		return list;
	}
}
