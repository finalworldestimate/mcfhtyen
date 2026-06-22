using System.IO;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.ModuleManager;
using TaleWorlds.ObjectSystem;
using TheLandOfSika.GameData;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(MBObjectManagerExtensions))]
public class CustomMBObjectManagerExtensions
{
	[HarmonyPrefix]
	[HarmonyPatch("LoadXML")]
	public static bool LoadXml_Postfix(MBObjectManager objectManager, string id, bool skipXmlFilterForEditor)
	{
		if (id == "SPCultures")
		{
			string text = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Origin_spcultures.xml");
			string text2 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_cultures.xml");
			string text3 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/SPCultures.xsd");
			MBObjectManager.Instance.LoadOneXmlFromFile(text, text3, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text2, text3, false);
			return false;
		}
		if (!SikaConfig.sikaConfig.isCharactersLoaded && id == "NPCCharacters")
		{
			SikaConfig.sikaConfig.isCharactersLoaded = true;
			string text4 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_bandit_troops.xml");
			string text5 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_NotableCharacters.xml");
			string text6 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_lomoca_troops.xml");
			string text7 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_LordsCharacters.xml");
			string text8 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_mercenary_troops.xml");
			string text9 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_MinorCharacters.xml");
			string text10 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_mogrian_troops.xml");
			string text11 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_nekenia_troops.xml");
			string text12 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_WandererCharacters.xml");
			string text13 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_prouen_troops.xml");
			string text14 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_rabblam_troops.xml");
			string text15 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_RandomCharacters.xml");
			string text16 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_serken_troops.xml");
			string text17 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_spcharacters.xml");
			string text18 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_SpecialCharacters.xml");
			string text19 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_StoryCharacters.xml");
			string text20 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_TroopsCharacters.xml");
			string text21 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Origin_spcharacters/Origin_NPCCharacters.xml");
			string text22 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_wulltes_troops.xml");
			string text23 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spcharacters/Sika_yarian_troops.xml");
			string text24 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/NPCCharacters.xsd");
			MBObjectManager.Instance.LoadOneXmlFromFile(text4, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text5, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text6, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text7, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text8, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text9, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text10, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text11, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text12, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text13, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text14, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text15, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text16, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text17, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text18, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text19, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text20, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text21, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text22, text24, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text23, text24, false);
			return false;
		}
		if (id == "EquipmentRosters")
		{
			string text25 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_equipmentTemplates.xml");
			string text26 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/EquipmentRosters.xsd");
			MBObjectManager.Instance.LoadOneXmlFromFile(text25, text26, false);
		}
		else
		{
			if (!SikaConfig.sikaConfig.isItemsLoaded && id == "Items")
			{
				SikaConfig.sikaConfig.isItemsLoaded = true;
				string text27 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_arm_armors.xml");
				string text28 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_body_armors.xml");
				string text29 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_head_armors.xml");
				string text30 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_horses.xml");
				string text31 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_horses_armors.xml");
				string text32 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_leg_armors.xml");
				string text33 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_melee_weapons.xml");
				string text34 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Oringin_horses_and_others.xml");
				string text35 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_ranged_weapons.xml");
				string text36 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_shields.xml");
				string text37 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_shoulder_armors.xml");
				string text38 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Sika_spitems.xml");
				string text39 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Oringin_tournament_weapons.xml");
				string text40 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Oringin_weapons.xml");
				string text41 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Oringin_all_armors.xml");
				string text42 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_spitems/Oringin_shields.xml");
				string text43 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/Items.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text27, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text28, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text29, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text30, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text31, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text32, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text33, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text34, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text35, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text36, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text37, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text38, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text39, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text40, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text41, text43, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text42, text43, false);
				return false;
			}
			switch (id)
			{
			case "CraftingTemplates":
			{
				string text62 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_craftingtemplates.xml");
				string text63 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/CraftingTemplates.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text62, text63, false);
				break;
			}
			case "CraftingPieces":
			{
				string text55 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_pieces/ChineseWeapon_pieces.xml");
				string text56 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_pieces/Origin_pieces.xml");
				string text57 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_pieces/Sika_onehanded_pieces.xml");
				string text58 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_pieces/Sika_polearm_pieces.xml");
				string text59 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_pieces/Sika_throwing_pieces.xml");
				string text60 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_pieces/Sika_twohanded_pieces.xml");
				string text61 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/CraftingPieces.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text55, text61, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text56, text61, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text57, text61, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text58, text61, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text59, text61, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text60, text61, false);
				return false;
			}
			case "LocationComplexTemplates":
			{
				string text53 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_Location.xml");
				string text54 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/LocationComplexTemplates.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text53, text54, false);
				break;
			}
			case "partyTemplates":
			{
				string text50 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_partyTemplates.xml");
				string text51 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Origin_partyTemplates.xml");
				string text52 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/partyTemplates.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text50, text52, false);
				MBObjectManager.Instance.LoadOneXmlFromFile(text51, text52, false);
				return false;
			}
			case "SkillSets":
			{
				string text48 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_skill_sets.xml");
				string text49 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/SkillSets.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text48, text49, false);
				break;
			}
			case "WeaponDescriptions":
			{
				string text46 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_new_weapon_descriptions.xml");
				string text47 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/WeaponDescriptions.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text46, text47, false);
				break;
			}
			case "BodyProperties":
			{
				string text44 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_bodyproperties.xml");
				string text45 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/BodyProperties.xsd");
				MBObjectManager.Instance.LoadOneXmlFromFile(text44, text45, false);
				break;
			}
			}
		}
		return true;
	}
}
