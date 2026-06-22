using System;
using HarmonyLib;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace StoryCamera.Utils;

[HarmonyPatch(typeof(MapScreen), "ComputeMapCamera")]
public class HarmonyComputeMapCamera
{
	public static Vec2 vec2 = default(Vec2);

	public static bool Prefix(ref MatrixFrame __result, MapScreen __instance, ref Vec3 cameraTarget, float cameraBearing, float cameraElevation, float cameraDistance, ref Vec2 lastUsedIdealCameraTarget)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		Vec2 asVec = ((Vec3)(ref cameraTarget)).AsVec2;
		MatrixFrame identity = MatrixFrame.Identity;
		identity = MatrixFrame.Identity;
		identity.origin = cameraTarget;
		((Mat3)(ref identity.rotation)).RotateAboutSide((float)Math.PI / 2f);
		((Mat3)(ref identity.rotation)).RotateAboutForward(0f - cameraBearing);
		((Mat3)(ref identity.rotation)).RotateAboutSide(0f - cameraElevation);
		ref Vec3 origin = ref identity.origin;
		origin += identity.rotation.u * (cameraDistance + 2f);
		MathF.Atan(MathF.Tan(0.34906584f) * Screen.AspectRatio);
		Vec2 val = (Campaign.MapMinimumPosition + Campaign.MapMaximumPosition) * 0.5f;
		float num = vec2.y - val.y;
		float num2 = vec2.x - val.x;
		asVec.x = MBMath.ClampFloat(asVec.x, val.x - num2, val.x + num2);
		asVec.y = MBMath.ClampFloat(asVec.y, val.y - num, val.y + num);
		lastUsedIdealCameraTarget.x = MBMath.ClampFloat(lastUsedIdealCameraTarget.x, val.x - num2, val.x + num2);
		lastUsedIdealCameraTarget.y = MBMath.ClampFloat(lastUsedIdealCameraTarget.y, val.y - num, val.y + num);
		identity.origin.x = identity.origin.x + (asVec.x - cameraTarget.x);
		identity.origin.y = identity.origin.y + (asVec.y - cameraTarget.y);
		__result = identity;
		return false;
	}
}
