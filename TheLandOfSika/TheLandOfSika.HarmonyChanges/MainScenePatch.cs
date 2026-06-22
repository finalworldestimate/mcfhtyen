using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using SandBox;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(MapScene), "Load")]
public static class MainScenePatch
{
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		int truthOccurance = -1;
		bool truthFlag = false;
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.opcode == OpCodes.Ldstr && CodeInstructionExtensions.OperandIs(instruction, (object)"Main_map"))
			{
				if (SubModule.IsSika)
				{
					instruction.operand = SubModule.new_map_name;
				}
				else
				{
					instruction.operand = "Main_map";
				}
			}
			else if (instruction.opcode == OpCodes.Ldloca_S)
			{
				truthOccurance++;
				truthFlag = true;
			}
			else if (instruction.opcode == OpCodes.Stfld)
			{
				truthFlag = false;
			}
			else if (instruction.opcode == OpCodes.Ldc_I4_0 && truthFlag && (truthOccurance == 1 || truthOccurance == 3))
			{
				instruction.opcode = OpCodes.Ldc_I4_1;
			}
			yield return instruction;
		}
	}
}
