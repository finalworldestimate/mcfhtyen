using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using StoryCamera.CreateMyWarband.Datas;
using StoryCamera.CreateMyWarband.Uitls;
using StoryCamera.CreateMyWarband.ViewModels;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.CreateMyWarband.Behaviors;

public class CreateMyWarbandBaseBehaviors : CampaignBehaviorBase
{
	public static List<int> updateSlots;

	public static CreateMyWarbandBaseVM createMyWarbandBaseVM;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)InitializationCreateMyWarbandBaseDatas);
		CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener((object)this, (Action)sss);
	}

	public void sss()
	{
		CreateMywarbandBaseDataList.Add("CreateMyWarband", 1);
		CreateMyWarbandDatas.createMyWarbandCharacterObject1.ADD("CreateMyWarband", new CreateMyWarbandCharacterObject(CreateMywarbandBaseDataList.Select("CreateMyWarband").CharacterObjectValue));
	}

	public override void SyncData(IDataStore dataStore)
	{
		foreach (string key in CreateMywarbandBaseDataList._createMyWarbandBaseDataList.Keys)
		{
			CreateMyWarbandDatas.createMyWarbandCharacterObject1[key].getBasicCharacterObject(ref CreateMywarbandBaseDataList._createMyWarbandBaseDataList[key].CharacterObjectValue);
		}
	}

	public void InitializationCreateMyWarbandBaseDatas(CampaignGameStarter campaignGameSystemStarter)
	{
	}

	public static void UpgradeGear(EquipmentIndex equipmentType, CharacterObject characterObject1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		List<InquiryElement> list = new List<InquiryElement>();
		CharacterObject characterObject2 = characterObject1;
		List<Equipment> list2 = ((IEnumerable<Equipment>)((BasicCharacterObject)characterObject2).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			object obj = num;
			string text = (num + 1).ToString();
			EquipmentElement val = list2[num][equipmentType];
			object obj2;
			if (((EquipmentElement)(ref val)).Item != null)
			{
				val = list2[num][equipmentType];
				obj2 = ((object)((EquipmentElement)(ref val)).Item.Name).ToString();
			}
			else
			{
				obj2 = "空";
			}
			string text2 = text + " : " + (string)obj2;
			val = list2[num][equipmentType];
			ImageIdentifier val2;
			if (((EquipmentElement)(ref val)).Item != null)
			{
				val = list2[num][equipmentType];
				val2 = new ImageIdentifier(((EquipmentElement)(ref val)).Item, "");
			}
			else
			{
				val2 = new ImageIdentifier((ImageIdentifierType)0);
			}
			list.Add(new InquiryElement(obj, text2, val2));
		}
		Action action = null;
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("请选择需要改变的装备", "", list, true, list2.Count, "下一步", (string)null, (Action<List<InquiryElement>>)delegate(List<InquiryElement> args)
		{
			if (args == null || args.Any())
			{
				InformationManager.HideInquiry();
				updateSlots = new List<int>();
				foreach (InquiryElement arg in args)
				{
					updateSlots.Add((int)arg.Identifier);
				}
				SubModule.ExecuteActionOnNextTick(delegate
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					UpgradeGear2(equipmentType, characterObject2);
				});
			}
		}, (Action<List<InquiryElement>>)null, ""), false, false);
	}

	public static void UpgradeGear2(EquipmentIndex equipmentType, CharacterObject characterObject1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Expected O, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected O, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected O, but got Unknown
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected O, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Expected O, but got Unknown
		List<InquiryElement> list = new List<InquiryElement>();
		CharacterObject character = characterObject1;
		list.Add(new InquiryElement((object)null, "空", new ImageIdentifier((ImageIdentifierType)0)));
		foreach (ItemObject objectType in MBObjectManager.Instance.GetObjectTypeList<ItemObject>())
		{
			if (!getRequiredItemType(equipmentType).Contains(objectType.Type) || (int)objectType.Tier > character.Tier - 1 || objectType.NotMerchandise)
			{
				continue;
			}
			ItemTypeEnum itemType = objectType.ItemType;
			ItemTypeEnum val = itemType;
			EquipmentElement val2;
			if ((int)val != 1)
			{
				if ((int)val == 23)
				{
					val2 = character.FirstBattleEquipment[10];
					if (((EquipmentElement)(ref val2)).Item == null)
					{
						list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
						continue;
					}
					val2 = character.FirstBattleEquipment[10];
					if (((MBObjectBase)((EquipmentElement)(ref val2)).Item).StringId.Contains("camel"))
					{
						if (((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
						{
							list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
						}
						continue;
					}
					val2 = character.FirstBattleEquipment[10];
					if (!((MBObjectBase)((EquipmentElement)(ref val2)).Item).StringId.Contains("camel"))
					{
						if (!((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
						{
							list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
						}
					}
					else
					{
						list.Add(new InquiryElement((object)null, "空", new ImageIdentifier((ImageIdentifierType)0)));
					}
				}
				else
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				continue;
			}
			val2 = character.FirstBattleEquipment[11];
			if (((EquipmentElement)(ref val2)).Item == null)
			{
				list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				continue;
			}
			val2 = character.FirstBattleEquipment[11];
			if (((MBObjectBase)((EquipmentElement)(ref val2)).Item).StringId.Contains("camel"))
			{
				if (((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				continue;
			}
			val2 = character.FirstBattleEquipment[11];
			if (!((MBObjectBase)((EquipmentElement)(ref val2)).Item).StringId.Contains("camel"))
			{
				if (!((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
			}
			else
			{
				list.Add(new InquiryElement((object)null, "空", new ImageIdentifier((ImageIdentifierType)0)));
			}
		}
		List<InquiryElement> list2 = new List<InquiryElement>();
		list2 = list.Where((InquiryElement s) => s.Identifier == null).ToList();
		if (list2.Count() != list.Count())
		{
			list.Sort(Compare);
		}
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择新的装备", "", list, true, 1, "下一步", (string)null, (Action<List<InquiryElement>>)delegate(List<InquiryElement> args)
		{
			if (args == null || args.Any())
			{
				InformationManager.HideInquiry();
				ItemObject item2 = args.Select(delegate(InquiryElement element)
				{
					object identifier = element.Identifier;
					return (ItemObject)((identifier is ItemObject) ? identifier : null);
				}).First();
				SubModule.ExecuteActionOnNextTick(delegate
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					UpgradeGearFinalize(equipmentType, item2, character);
				});
			}
		}, (Action<List<InquiryElement>>)null, ""), false, false);
	}

	private static List<ItemTypeEnum> getRequiredItemType(EquipmentIndex equipmentIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Invalid comparison between Unknown and I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		List<ItemTypeEnum> list = new List<ItemTypeEnum>();
		if ((int)equipmentIndex == 0 || (int)equipmentIndex == 1 || (int)equipmentIndex == 2 || (int)equipmentIndex == 3)
		{
			list.Add((ItemTypeEnum)5);
			list.Add((ItemTypeEnum)6);
			list.Add((ItemTypeEnum)8);
			list.Add((ItemTypeEnum)18);
			list.Add((ItemTypeEnum)9);
			list.Add((ItemTypeEnum)17);
			list.Add((ItemTypeEnum)2);
			list.Add((ItemTypeEnum)16);
			list.Add((ItemTypeEnum)4);
			list.Add((ItemTypeEnum)7);
			list.Add((ItemTypeEnum)10);
			list.Add((ItemTypeEnum)3);
		}
		else if ((int)equipmentIndex == 5)
		{
			list.Add((ItemTypeEnum)12);
		}
		else if ((int)equipmentIndex == 9)
		{
			list.Add((ItemTypeEnum)22);
		}
		else if ((int)equipmentIndex == 6)
		{
			list.Add((ItemTypeEnum)13);
		}
		else if ((int)equipmentIndex == 8)
		{
			list.Add((ItemTypeEnum)15);
		}
		else if ((int)equipmentIndex == 7)
		{
			list.Add((ItemTypeEnum)14);
		}
		else if ((int)equipmentIndex == 10)
		{
			list.Add((ItemTypeEnum)1);
		}
		else if ((int)equipmentIndex == 11)
		{
			list.Add((ItemTypeEnum)23);
		}
		return list;
	}

	private static string GetHint(ItemObject item)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected I4, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected I4, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Invalid comparison between Unknown and I4
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Expected I4, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected I4, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Invalid comparison between Unknown and I4
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Invalid comparison between Unknown and I4
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Invalid comparison between Unknown and I4
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Invalid comparison between Unknown and I4
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Invalid comparison between Unknown and I4
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Invalid comparison between Unknown and I4
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Invalid comparison between Unknown and I4
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Invalid comparison between Unknown and I4
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Invalid comparison between Unknown and I4
		string text = "";
		text = text + ((object)item.Name).ToString() + "\n";
		string text2 = text;
		string text3 = "str_inventory_type_";
		text = text2 + ((object)GameTexts.FindText(text3 + (int)item.Type, (string)null)).ToString() + "\n";
		text = text + "{=4Dd2xgPm}重量: " + item.Weight + "\n";
		if (item.HasArmorComponent)
		{
			if (Campaign.Current != null)
			{
				text = text + "{=US7UmBbt}装甲等级 : " + (item.Tier + 1) + "\n";
			}
			if (item.ArmorComponent.HeadArmor != 0)
			{
				text = text + "{=O3dhjtOS}头盔 : " + item.ArmorComponent.HeadArmor + "\n";
			}
			if (item.ArmorComponent.BodyArmor != 0)
			{
				text = (((int)item.Type != 23) ? (text + "{=HkfY3Ds5}身甲 : " + item.ArmorComponent.BodyArmor + "\n") : (text + "{=kftE5nvv}马具 : " + item.ArmorComponent.BodyArmor + "\n"));
			}
			if (item.ArmorComponent.ArmArmor != 0)
			{
				text = text + "{=kx7q8ybD}肩甲 : " + item.ArmorComponent.ArmArmor + "\n";
			}
			if (item.ArmorComponent.LegArmor != 0)
			{
				text = text + "{=eIws123Z}腿甲: " + item.ArmorComponent.LegArmor + "\n";
			}
		}
		else if (item.WeaponComponent != null && item.Weapons.Count > 0)
		{
			WeaponComponentData val = item.Weapons[0];
			string text4 = text;
			string text5 = "{=sqdzHOPe}类型 : ";
			text = text4 + text5 + ((object)GameTexts.FindText("str_inventory_weapon", ((int)val.WeaponClass).ToString()))?.ToString() + "\n";
			text = text + "{=hn9TPqhK}武器等级 : " + (item.Tier + 1) + "\n";
			ItemTypeEnum itemTypeFromWeaponClass = WeaponComponentData.GetItemTypeFromWeaponClass(val.WeaponClass);
			if ((int)itemTypeFromWeaponClass == 2 || (int)itemTypeFromWeaponClass == 3 || (int)itemTypeFromWeaponClass == 4)
			{
				if ((int)val.SwingDamageType != -1)
				{
					text = text + "{=sVZaIPoQ}挥舞速度 : " + item.WeaponComponent.Weapons[0].SwingSpeed + "\n";
					text = text + "{=QeToaiLt}挥舞伤害 : " + item.WeaponComponent.Weapons[0].SwingDamage + "\n";
				}
				if ((int)val.ThrustDamageType != -1)
				{
					text = text + "{=4uMWNDoi}刺击速度 : " + item.WeaponComponent.Weapons[0].ThrustSpeed + "\n";
					text = text + "{=dO95yR9b}刺击伤害 : " + item.WeaponComponent.Weapons[0].ThrustDamage + "\n";
				}
			}
			if ((int)itemTypeFromWeaponClass == 10)
			{
				text = text + "{=ZcybPatO}武器长度 : " + item.WeaponComponent.Weapons[0].WeaponLength + "\n";
				text = text + "{=s31DnnAf}武器伤害 : " + item.WeaponComponent.Weapons[0].MissileDamage + "\n";
				text = text + "{=bAqDnkaT}飞行速度 : " + item.WeaponComponent.Weapons[0].MissileSpeed + "\n";
				text = text + "{=TAnabTdy}精确度 : " + item.WeaponComponent.Weapons[0].Accuracy + "\n";
				text = text + "{=twtbH1zv}携带量 : " + WeaponComponentDataExtensions.GetModifiedStackCount(item.WeaponComponent.Weapons[0], (ItemModifier)null) + "\n";
			}
			if ((int)itemTypeFromWeaponClass == 7)
			{
				text = text + "{=6GSXsdeX}速度 : " + item.WeaponComponent.Weapons[0].SwingSpeed + "\n";
				text = text + "{=oBbiVeKE}生命值: " + WeaponComponentDataExtensions.GetModifiedMaximumHitPoints(item.WeaponComponent.Weapons[0], (ItemModifier)null) + "\n";
			}
			if ((int)itemTypeFromWeaponClass == 8 || (int)itemTypeFromWeaponClass == 9)
			{
				text = text + "{=6GSXsdeX}速度 : " + item.WeaponComponent.Weapons[0].SwingSpeed + "\n";
				text = text + "{=s31DnnAf}武器伤害 : " + item.WeaponComponent.Weapons[0].ThrustDamage + "\n";
				text = text + "{=TAnabTdy}精确度 : " + item.WeaponComponent.Weapons[0].Accuracy + "\n";
				text = text + "{=bAqDnkaT}箭矢速度 : " + item.WeaponComponent.Weapons[0].MissileSpeed + "\n";
			}
			if (val.IsAmmo)
			{
				text = text + "{=TAnabTdy}精确度 : " + item.WeaponComponent.Weapons[0].Accuracy + "\n";
				text = text + "{=s31DnnAf}武器伤害 : " + item.WeaponComponent.Weapons[0].ThrustDamage + "\n";
				return text + "{=twtbH1zv}携带量 : " + WeaponComponentDataExtensions.GetModifiedStackCount(item.WeaponComponent.Weapons[0], (ItemModifier)null) + "\n";
			}
		}
		else if (item.HasHorseComponent && item.HorseComponent.IsMount)
		{
			text = text + "{=8BlMRMiR}马等级 : " + (item.Tier + 1) + "\n";
			text = text + "{=Mfbc4rQR}冲击伤害 : " + item.HorseComponent.ChargeDamage + "\n";
			text = text + "{=6GSXsdeX}速度 : " + item.HorseComponent.Speed + "\n";
			text = text + "{=rg7OuWS2}机动型 : " + item.HorseComponent.Maneuver + "\n";
			text = text + "{=oBbiVeKE}生命值: " + item.HorseComponent.HitPoints + "\n";
			return text + "{=ZUgoQ1Ws}马匹类型 : " + ((object)((MBObjectBase)item.ItemCategory).GetName()).ToString() + "\n";
		}
		return text;
	}

	private static int Compare(InquiryElement x, InquiryElement y)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (x == null || x.Identifier == null)
		{
			return -1;
		}
		if (y == null || y.Identifier == null)
		{
			return 1;
		}
		if ((((ItemObject)x.Identifier).IsCraftedByPlayer && ((ItemObject)y.Identifier).IsCraftedByPlayer) || (!((ItemObject)x.Identifier).IsCraftedByPlayer && !((ItemObject)y.Identifier).IsCraftedByPlayer))
		{
			return string.Compare(((object)((ItemObject)x.Identifier).Name).ToString(), ((object)((ItemObject)y.Identifier).Name).ToString());
		}
		if (((ItemObject)x.Identifier).IsCraftedByPlayer)
		{
			return 1;
		}
		if (((ItemObject)y.Identifier).IsCraftedByPlayer)
		{
			return -1;
		}
		return 0;
	}

	private static void UpgradeGearFinalize(EquipmentIndex equipmentIndex, ItemObject item, CharacterObject characterObject1)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		foreach (int updateSlot in updateSlots)
		{
			ChangeUnitEquipment((int)equipmentIndex, characterObject1, item, updateSlot);
		}
		update(characterObject1);
	}

	private static void ChangeUnitEquipment(int slot, CharacterObject character, ItemObject item, int set, bool isCivilian = false)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)character).AllEquipments).Where((Equipment x) => x.IsCivilian).ToList();
		List<Equipment> list2 = ((IEnumerable<Equipment>)((BasicCharacterObject)character).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
		EquipmentElement val = ((item == null) ? default(EquipmentElement) : new EquipmentElement(item, (ItemModifier)null, (ItemObject)null, false));
		if (isCivilian)
		{
			list[set][slot] = val;
		}
		else
		{
			list2[set][slot] = val;
		}
		list2.AddRange(list);
		UpdateSelectedUnitEquipment(character, list2);
	}

	private static void UpdateSelectedUnitEquipment(CharacterObject character, List<Equipment> equipments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		MBEquipmentRoster val = new MBEquipmentRoster();
		((FieldInfo)GetInstanceField<MBEquipmentRoster>(val, "_equipments")).SetValue(val, equipments);
		((FieldInfo)GetInstanceField<BasicCharacterObject>((BasicCharacterObject)(object)character, "_equipmentRoster")).SetValue(character, val);
		((BasicCharacterObject)character).InitializeEquipmentsOnLoad((BasicCharacterObject)(object)character);
	}

	internal static object GetInstanceField<T>(T instance, string fieldName)
	{
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		return typeof(T).GetField(fieldName, bindingAttr);
	}

	public static void update(CharacterObject characterObject1, bool refresh = true)
	{
		SetDefaultGroup(characterObject1);
		if (refresh)
		{
			createMyWarbandBaseVM.Updata();
		}
	}

	public static void SetDefaultGroup(CharacterObject characterObject1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		EquipmentElement val;
		if (isRanged(characterObject1))
		{
			val = ((BasicCharacterObject)characterObject1).Equipment[10];
			if (((EquipmentElement)(ref val)).Item != null)
			{
				typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)3, null);
				((BasicCharacterObject)characterObject1).DefaultFormationGroup = 3;
				Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", true);
				Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", true);
				return;
			}
		}
		val = ((BasicCharacterObject)characterObject1).Equipment[10];
		if (((EquipmentElement)(ref val)).Item != null)
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)2, null);
			((BasicCharacterObject)characterObject1).DefaultFormationGroup = 2;
			Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", true);
			Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", false);
		}
		else if (isRanged(characterObject1))
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)1, null);
			((BasicCharacterObject)characterObject1).DefaultFormationGroup = 1;
			Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", false);
			Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", true);
		}
		else
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)0, null);
			((BasicCharacterObject)characterObject1).DefaultFormationGroup = 0;
			Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", false);
			Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", false);
		}
	}

	private static bool isRanged(CharacterObject character)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		for (int i = 0; i < 4; i++)
		{
			EquipmentElement val = ((BasicCharacterObject)character).Equipment[i];
			ItemObject item = ((EquipmentElement)(ref val)).Item;
			if (item != null && ((int)item.ItemType == 8 || (int)item.ItemType == 9))
			{
				return true;
			}
		}
		return false;
	}
}
