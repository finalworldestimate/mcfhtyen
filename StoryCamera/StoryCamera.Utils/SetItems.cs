using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Localization;

namespace StoryCamera.Utils;

[HarmonyPatch(typeof(ItemMenuVM), "SetItem")]
public class SetItems
{
	public static void Postfix(ItemMenuVM __instance, ref SPItemVM item, ItemVM comparedItem = null, BasicCharacterObject character = null, int alternativeUsageIndex = 0)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		ItemVM val = (ItemVM)Invoke.GetFieldNotPublicPro(__instance, "_comparedItem");
		EquipmentElement equipmentElement;
		if (val == null)
		{
			object obj = null;
		}
		else
		{
			equipmentElement = ((ItemRosterElement)(ref val.ItemRosterElement)).EquipmentElement;
			object obj = ((EquipmentElement)(ref equipmentElement)).Item;
		}
		equipmentElement = ((ItemRosterElement)(ref ((ItemVM)item).ItemRosterElement)).EquipmentElement;
		SetHasArmorComponentTooltip(comparedWeapon: (EquipmentElement)((val == null) ? default(EquipmentElement) : ((ItemRosterElement)(ref val.ItemRosterElement)).EquipmentElement), __instance: __instance, targetWeapon: equipmentElement, targetWeaponUsageIndex: alternativeUsageIndex, comparedWeaponUsageIndex: -1, isInit: true);
	}

	public static void SetHasArmorComponentTooltip(ItemMenuVM __instance, EquipmentElement targetWeapon, int targetWeaponUsageIndex, EquipmentElement comparedWeapon, int comparedWeaponUsageIndex, bool isInit)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		ItemTypeEnum itemType = ((EquipmentElement)(ref targetWeapon)).Item.ItemType;
		if ((int)itemType == 23)
		{
			TextObject val = new TextObject("{=strStoryCameraOthersText1002}Charge Damage: ", (Dictionary<string, object>)null);
			Invoke.InvokeNonPublicMethod(__instance, "AddIntProperty", val, ((EquipmentElement)(ref targetWeapon)).Item.ArmorComponent.ChargeBonus, ((EquipmentElement)(ref comparedWeapon)).IsEmpty ? ((int?)null) : new int?(((EquipmentElement)(ref comparedWeapon)).Item.ArmorComponent.ChargeBonus));
			TextObject val2 = new TextObject("{=strStoryCameraOthersText1003}Speed: ", (Dictionary<string, object>)null);
			Invoke.InvokeNonPublicMethod(__instance, "AddIntProperty", val2, ((EquipmentElement)(ref targetWeapon)).Item.ArmorComponent.SpeedBonus, ((EquipmentElement)(ref comparedWeapon)).IsEmpty ? ((int?)null) : new int?(((EquipmentElement)(ref comparedWeapon)).Item.ArmorComponent.SpeedBonus));
			TextObject val3 = new TextObject("{=strStoryCameraOthersText1004}Control: ", (Dictionary<string, object>)null);
			Invoke.InvokeNonPublicMethod(__instance, "AddIntProperty", val3, ((EquipmentElement)(ref targetWeapon)).Item.ArmorComponent.ManeuverBonus, ((EquipmentElement)(ref comparedWeapon)).IsEmpty ? ((int?)null) : new int?(((EquipmentElement)(ref comparedWeapon)).Item.ArmorComponent.ManeuverBonus));
		}
	}
}
