using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace StoryCamera.Utils;

[HarmonyPatch(typeof(ItemMenuVM), "SetWeaponComponentTooltip")]
public class SetWeaponComponentTooltips
{
	public static void Postfix(ItemMenuVM __instance, ref EquipmentElement targetWeapon, ref int targetWeaponUsageIndex, ref EquipmentElement comparedWeapon, ref int comparedWeaponUsageIndex, ref bool isInit)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		EquipmentElement val = targetWeapon;
		WeaponComponentData weaponWithUsageIndex = ((EquipmentElement)(ref val)).Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex);
		ItemTypeEnum itemTypeFromWeaponClass = WeaponComponentData.GetItemTypeFromWeaponClass(weaponWithUsageIndex.WeaponClass);
		ItemTypeEnum val2 = (ItemTypeEnum)((!((EquipmentElement)(ref comparedWeapon)).IsEmpty) ? ((int)WeaponComponentData.GetItemTypeFromWeaponClass(weaponWithUsageIndex.WeaponClass)) : 0);
		if ((int)itemTypeFromWeaponClass == 7 || (int)val2 == 7)
		{
			TextObject val3 = new TextObject("{=strStoryCameraOthersText1001}Resistance: ", (Dictionary<string, object>)null);
			Invoke.InvokeNonPublicMethod(__instance, "AddIntProperty", val3, ((EquipmentElement)(ref targetWeapon)).Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex).BodyArmor, ((EquipmentElement)(ref comparedWeapon)).IsEmpty ? ((int?)null) : new int?(((EquipmentElement)(ref comparedWeapon)).Item.GetWeaponWithUsageIndex(comparedWeaponUsageIndex).BodyArmor));
		}
	}
}
