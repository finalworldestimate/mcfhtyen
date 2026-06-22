using System;
using System.IO;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using SandBox.ViewModelCollection.Nameplate;
using TaleWorlds.CampaignSystem;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate;

namespace TheLandOfSika.HarmonyChanges;

public class HarmonySettlementNameplate
{
	[HarmonyPatch(typeof(GauntletMovie), "Load")]
	internal class Patch_GauntletMovie
	{
		public static void Prefix(string movieName, ref bool doNotUseGeneratedPrefabs)
		{
			if (movieName == "PartyNameplate")
			{
				doNotUseGeneratedPrefabs = true;
			}
			if (movieName == "SettlementNameplate")
			{
				doNotUseGeneratedPrefabs = true;
			}
		}
	}

	[HarmonyPatch(typeof(SettlementNameplateWidget))]
	[HarmonyPatch("SetNameplateRelationType")]
	internal class PatchSettlementFix
	{
		public static void Postfix(int type, ref SettlementNameplateItemWidget ____currentNameplate)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			switch (type)
			{
			case 0:
				((BrushWidget)((Widget)____currentNameplate).GetChild(0)).Brush.Color = Color.ConvertStringToColor("#00000011");
				____currentNameplate.SettlementNameplateCapsuleWidget.Color = Color.ConvertStringToColor("#00000011");
				((Widget)____currentNameplate).Color = Color.ConvertStringToColor("#00000011");
				break;
			case 1:
				((BrushWidget)((Widget)____currentNameplate).GetChild(0)).Brush.Color = Color.ConvertStringToColor("#5BCB1FFF");
				____currentNameplate.SettlementNameplateCapsuleWidget.Color = Color.ConvertStringToColor("#5BCB1FFF");
				((Widget)____currentNameplate).Color = Color.ConvertStringToColor("#5BCB1FFF");
				break;
			case 2:
				((BrushWidget)((Widget)____currentNameplate).GetChild(0)).Brush.Color = Color.ConvertStringToColor("#FE1A1AFF");
				____currentNameplate.SettlementNameplateCapsuleWidget.Color = Color.ConvertStringToColor("#FE1A1AFF");
				((Widget)____currentNameplate).Color = Color.ConvertStringToColor("#FE1A1AFF");
				break;
			default:
				((BrushWidget)((Widget)____currentNameplate).GetChild(0)).Brush.Color = Color.ConvertStringToColor("#00000011");
				____currentNameplate.SettlementNameplateCapsuleWidget.Color = Color.ConvertStringToColor("#00000011");
				((Widget)____currentNameplate).Color = Color.ConvertStringToColor("#00000011");
				break;
			}
		}
	}

	[HarmonyPatch(typeof(SettlementNameplateVM))]
	[HarmonyPatch("RefreshDynamicProperties")]
	internal class PatchSettlementNameplateVMFix
	{
		public static void Postfix(bool forceUpdate, ref SettlementNameplateVM __instance, ref string ____bindFactionColor)
		{
			try
			{
				if (forceUpdate)
				{
					string text = "";
					JObject val = JObject.Parse(File.ReadAllText(SubModule.ConfigFilePath));
					IFaction mapFaction = __instance.Settlement.MapFaction;
					if (mapFaction != null && val["FactionColors"] != null && mapFaction.StringId != null && val["FactionColors"][(object)mapFaction.StringId.ToString()] != null)
					{
						text = ((object)val["FactionColors"][(object)mapFaction.StringId.ToString()]).ToString();
					}
					if (text != null)
					{
						((NameplateVM)__instance).FactionColor = text;
						____bindFactionColor = text;
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[HarmonyPatch(/*Could not decode attribute arguments.*/)]
	internal class PatchSettlementNameplateVMConstructor
	{
		public static void Postfix(ref SettlementNameplateVM __instance, ref string ____bindFactionColor)
		{
			try
			{
				string text = "";
				JObject val = JObject.Parse(File.ReadAllText(SubModule.ConfigFilePath));
				IFaction mapFaction = __instance.Settlement.MapFaction;
				text = ((mapFaction == null || val["FactionColors"] == null || mapFaction.StringId == null || val["FactionColors"][(object)mapFaction.StringId.ToString()] == null) ? null : ((object)val["FactionColors"][(object)mapFaction.StringId.ToString()]).ToString());
				if (text != null)
				{
					((NameplateVM)__instance).FactionColor = text;
					____bindFactionColor = text;
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
