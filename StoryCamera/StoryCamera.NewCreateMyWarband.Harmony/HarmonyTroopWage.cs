using System.Collections.Generic;
using System.Linq;
using BaseOverhaul.GameData;
using HarmonyLib;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewCreateMyWarband.Harmony;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
internal static class HarmonyTroopWage
{
	public static bool Prefix(ref int __result, CharacterObject __instance)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (((MBObjectBase)__instance).StringId.Contains("player_build_troops"))
		{
			int num = 0;
			int num2 = 0;
			List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)__instance).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
			foreach (Equipment item in list)
			{
				num2++;
				EquipmentElement[] array = (EquipmentElement[])Invoke.GetFieldNotPublicPro(item, "_itemSlots");
				EquipmentElement[] array2 = array;
				for (int num3 = 0; num3 < array2.Length; num3++)
				{
					EquipmentElement val = array2[num3];
					if (!((EquipmentElement)(ref val)).IsEmpty)
					{
						num += ((EquipmentElement)(ref val)).Item.Value;
					}
				}
			}
			if (num != 0)
			{
				if (num >= 0)
				{
					if (num <= 100)
					{
						__result = 2.SettlementArmyCalculate();
					}
					else if (num <= 500)
					{
						__result = 4.SettlementArmyCalculate();
					}
					else if (num <= 2000)
					{
						__result = 6.SettlementArmyCalculate();
					}
					else if (num <= 5000)
					{
						__result = 9.SettlementArmyCalculate();
					}
					else if (num <= 20000)
					{
						__result = 12.SettlementArmyCalculate();
					}
					else if (num <= 50000)
					{
						__result = 16.SettlementArmyCalculate();
					}
					else if (num <= 100000)
					{
						__result = 21.SettlementArmyCalculate();
					}
					else if (num <= 150000)
					{
						__result = 27.SettlementArmyCalculate();
					}
					else if (num <= 300000)
					{
						__result = 34.SettlementArmyCalculate();
					}
					else if (num > 300000)
					{
						__result = 40.SettlementArmyCalculate();
					}
				}
			}
			else
			{
				__result = Campaign.Current.Models.PartyWageModel.GetCharacterWage(__instance);
			}
		}
		else if (((BasicCharacterObject)__instance).IsHero)
		{
			__result = 2 + ((BasicCharacterObject)__instance).Level * 2;
		}
		else
		{
			__result = Campaign.Current.Models.PartyWageModel.GetCharacterWage(__instance);
		}
		return false;
	}

	public static int SettlementArmyCalculate(this int count)
	{
		return (int)((double)count * (1.0 - (double)GameSelfSettlementData.instance.PlayerSettlementArmyLevel * 0.02));
	}
}
