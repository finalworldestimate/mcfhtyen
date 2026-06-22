using HarmonyLib;
using TaleWorlds.DotNet;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch]
internal class CustomMissionChanges
{
	[HarmonyPostfix]
	[HarmonyPatch(typeof(MissionGauntletCrosshair), "GetShouldCrosshairBeVisible")]
	private static void GetShouldCrosshairBeVisible(MissionGauntletCrosshair __instance, ref bool __result)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (__result || !BannerlordConfig.DisplayTargetingReticule || (int)((MissionBehavior)__instance).Mission.Mode == 1 || (int)((MissionBehavior)__instance).Mission.Mode == 9 || ScreenManager.GetMouseVisibility())
		{
			return;
		}
		Agent mainAgent = ((MissionBehavior)__instance).Mission.MainAgent;
		if (mainAgent == null)
		{
			return;
		}
		MissionWeapon val = mainAgent.WieldedWeapon;
		if (((MissionWeapon)(ref val)).IsEmpty)
		{
			return;
		}
		val = ((MissionBehavior)__instance).Mission.MainAgent.WieldedWeapon;
		if (!((MissionWeapon)(ref val)).CurrentUsageItem.IsRangedWeapon || ((MissionView)__instance).MissionScreen.IsViewingCharacter() || (NativeObject)(object)((MissionView)__instance).MissionScreen.CustomCamera != (NativeObject)null)
		{
			return;
		}
		val = mainAgent.WieldedWeapon;
		if ((int)((MissionWeapon)(ref val)).CurrentUsageItem.WeaponClass == 16)
		{
			val = ((MissionBehavior)__instance).Mission.MainAgent.WieldedWeapon;
			val = ((MissionWeapon)(ref val)).AmmoWeapon;
			if (((MissionWeapon)(ref val)).Amount > 0)
			{
				__result = true;
			}
		}
	}
}
