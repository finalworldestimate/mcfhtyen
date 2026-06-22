using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewBanditSystem.NewBanditGlobals.GetDataInAdvance.Equipments;

internal class EquipmentSettings
{
	internal static void PrependGetEquipmentSettings()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		BanditSystemDatas._banditEquipment.Clear();
		List<ItemObject> source = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => !x.NotMerchandise).ToList();
		foreach (ItemTypeEnum item in Enum.GetValues(typeof(ItemTypeEnum)))
		{
			ItemTypeEnum val = item;
			ItemTypeEnum val2 = val;
			BanditSystemDatas._itemTypes.ADD(item, source.Where((ItemObject x) => x.ItemType == item).ToList());
		}
		List<ItemObject> list = source.Where((ItemObject x) => x.HasWeaponComponent).ToList();
		List<ItemObject> list2 = source.Where((ItemObject x) => x.HasArmorComponent).ToList();
		List<ItemObject> list3 = source.Where((ItemObject x) => x.HasHorseComponent).ToList();
		List<ItemObject> list4 = source.Where((ItemObject x) => x.HasSaddleComponent).ToList();
		foreach (ItemObject item2 in list)
		{
			BanditSystemDatas._equipmentItems.Add(new EquipmentElement(item2, (ItemModifier)null, (ItemObject)null, false));
		}
		SetupEquipment((ItemTypeEnum)2, (ItemTypeEnum)4, (ItemTypeEnum)7, (ItemTypeEnum)7);
		SetupEquipment((ItemTypeEnum)3, (ItemTypeEnum)4, (ItemTypeEnum)7, (ItemTypeEnum)7);
		SetupEquipment((ItemTypeEnum)2, (ItemTypeEnum)8, (ItemTypeEnum)5, (ItemTypeEnum)7);
		SetupEquipment((ItemTypeEnum)2, (ItemTypeEnum)9, (ItemTypeEnum)6, (ItemTypeEnum)7);
		SetupEquipment((ItemTypeEnum)4, (ItemTypeEnum)2, (ItemTypeEnum)7, (ItemTypeEnum)7, IsCavalry: true);
		SetupEquipment((ItemTypeEnum)4, (ItemTypeEnum)3, (ItemTypeEnum)7, (ItemTypeEnum)7, IsCavalry: true);
		SetupEquipment((ItemTypeEnum)2, (ItemTypeEnum)8, (ItemTypeEnum)5, (ItemTypeEnum)5, IsCavalry: true);
		SetupEquipment((ItemTypeEnum)2, (ItemTypeEnum)9, (ItemTypeEnum)6, (ItemTypeEnum)6, IsCavalry: true);
	}

	public static void SetupEquipment(ItemTypeEnum WeaponItem1, ItemTypeEnum WeaponItem2, ItemTypeEnum WeaponItem3, ItemTypeEnum WeaponItem4, bool IsCavalry = false)
	{
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		if (IsCavalry)
		{
			for (int i = 0; i < 100; i++)
			{
				Equipment val = new Equipment();
				val[0] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem1].Where(delegate(ItemObject x)
				{
					foreach (WeaponComponentData weapon in x.Weapons)
					{
						if (!NoCanMountWeaponUsage(weapon))
						{
							return true;
						}
					}
					return false;
				}).ToList()), (ItemModifier)null, (ItemObject)null, false);
				val[1] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem2].Where(delegate(ItemObject x)
				{
					foreach (WeaponComponentData weapon2 in x.Weapons)
					{
						if (!NoCanMountWeaponUsage(weapon2))
						{
							return true;
						}
					}
					return false;
				}).ToList()), (ItemModifier)null, (ItemObject)null, false);
				val[2] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem3].Where(delegate(ItemObject x)
				{
					foreach (WeaponComponentData weapon3 in x.Weapons)
					{
						if (!NoCanMountWeaponUsage(weapon3))
						{
							return true;
						}
					}
					return false;
				}).ToList()), (ItemModifier)null, (ItemObject)null, false);
				val[3] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem4].Where(delegate(ItemObject x)
				{
					foreach (WeaponComponentData weapon4 in x.Weapons)
					{
						if (!NoCanMountWeaponUsage(weapon4))
						{
							return true;
						}
					}
					return false;
				}).ToList()), (ItemModifier)null, (ItemObject)null, false);
				val[5] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)12]), (ItemModifier)null, (ItemObject)null, false);
				val[6] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)13]), (ItemModifier)null, (ItemObject)null, false);
				val[7] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)14]), (ItemModifier)null, (ItemObject)null, false);
				val[8] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)15]), (ItemModifier)null, (ItemObject)null, false);
				val[9] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)22]), (ItemModifier)null, (ItemObject)null, false);
				val[10] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)1].Where((ItemObject x) => !((MBObjectBase)x).StringId.Contains("camel")).ToList()), (ItemModifier)null, (ItemObject)null, false);
				val[11] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)23].Where((ItemObject x) => !((MBObjectBase)x).StringId.Contains("camel")).ToList()), (ItemModifier)null, (ItemObject)null, false);
				BanditSystemDatas._banditEquipment.Add(val);
			}
		}
		else
		{
			for (int num = 0; num < 100; num++)
			{
				Equipment val2 = new Equipment();
				val2[0] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem1]), (ItemModifier)null, (ItemObject)null, false);
				val2[1] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem2]), (ItemModifier)null, (ItemObject)null, false);
				val2[2] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem3]), (ItemModifier)null, (ItemObject)null, false);
				val2[3] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[WeaponItem4]), (ItemModifier)null, (ItemObject)null, false);
				val2[5] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)12]), (ItemModifier)null, (ItemObject)null, false);
				val2[6] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)13]), (ItemModifier)null, (ItemObject)null, false);
				val2[7] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)14]), (ItemModifier)null, (ItemObject)null, false);
				val2[8] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)15]), (ItemModifier)null, (ItemObject)null, false);
				val2[9] = new EquipmentElement(Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)BanditSystemDatas._itemTypes[(ItemTypeEnum)22]), (ItemModifier)null, (ItemObject)null, false);
				BanditSystemDatas._banditEquipment.Add(val2);
			}
		}
	}

	public static bool NoCanMountWeaponUsage(WeaponComponentData weaponComponentData)
	{
		return weaponComponentData.ItemUsage.Contains("pike") && weaponComponentData.ItemUsage.Contains("bracing") && weaponComponentData.ItemUsage.Contains("long_bow");
	}
}
