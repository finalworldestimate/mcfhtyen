using System.IO;
using HarmonyLib;
using SettlementSelfBuild.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ModuleManager;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(SandBoxManager))]
public class CustomDataPatchs
{
	[HarmonyPrefix]
	[HarmonyPatch("InitializeSandboxXMLs")]
	public static bool LoadXml_Postfix(bool isSavedCampaign)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "NPCCharacters", false);
		if (!isSavedCampaign)
		{
			string text = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_Heroes.xml");
			string text2 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Origin_heroes.xml");
			string text3 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/Heroes.xsd");
			MBObjectManager.Instance.LoadOneXmlFromFile(text, text3, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text2, text3, false);
		}
		if ((int)Campaign.Current.GameMode == 2)
		{
			MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "MPCharacters", false);
		}
		if (!isSavedCampaign)
		{
			string text4 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_kingdoms.xml");
			string text5 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/Kingdoms.xsd");
			MBObjectManager.Instance.LoadOneXmlFromFile(text4, text5, false);
			string text6 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Origin_spclans.xml");
			string text7 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_Factions.xml");
			string text8 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/Factions.xsd");
			MBObjectManager.Instance.LoadOneXmlFromFile(text6, text8, false);
			MBObjectManager.Instance.LoadOneXmlFromFile(text7, text8, false);
		}
		MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "WorkshopTypes", false);
		MBObjectManagerExtensions.LoadXML(MBObjectManager.Instance, "LocationComplexTemplates", false);
		string text9 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_Settlements.xml");
		string text10 = Path.Combine(ModuleHelper.GetModuleFullPath("TheLandOfSika"), "ModuleData/Sika_xsd/Settlements.xsd");
		MBObjectManager.Instance.LoadOneXmlFromFile(text9, text10, false);
		if (Campaign.Current != null && Campaign.Current.CampaignBehaviorManager != null)
		{
			SikaSettlementBehavior sikaSettlementBehavior = new SikaSettlementBehavior();
			sikaSettlementBehavior.EarlyLoad();
			if (sikaSettlementBehavior != null && sikaSettlementBehavior.NewSettlementsData != null && sikaSettlementBehavior.NewSettlementsData.SettlementSpecs != null)
			{
				foreach (string settlementSpec in sikaSettlementBehavior.NewSettlementsData.SettlementSpecs)
				{
					SikaSettlementBehavior.LoadSettlementSpec(settlementSpec);
				}
			}
		}
		return false;
	}
}
