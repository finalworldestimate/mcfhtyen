using System;
using System.Linq;
using HarmonyLib;
using SandBox.View.Map;
using StoryCamera.NewBanditSystem.NewBanditGlobals.GetDataInAdvance.Equipments;
using TaleWorlds.CampaignSystem.Settlements;

namespace StoryCamera.NewBanditSystem.NewBanditGlobals.GetDataInAdvance.Harmonys;

[HarmonyPatch(typeof(MapScreen), "OnInitialize")]
internal class HarmonyOnInitialize
{
	private static void Postfix()
	{
		EquipmentSettings.PrependGetEquipmentSettings();
		BanditSystemDatas._hideouts = Settlement.FindAll((Func<Settlement, bool>)((Settlement x) => x.IsHideout)).ToList();
	}
}
