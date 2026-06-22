using System.Collections.Generic;
using StoryCamera.CameraControlSystem;
using StoryCamera.SpecialEffectTemplates;
using StoryCamera.Utils;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.ScenePresetMissionLogics;

public class FirstScenePresetCamera : MissionView
{
	private Camera controlCamera;

	public GameEntity gameEntity;

	private MatrixFrame objectWorldFrame;

	private Mat3 controlCameraFrameRotation;

	private float GetFovVertical;

	public Camera combatCamera
	{
		get
		{
			if ((NativeObject)(object)((MissionView)this).MissionScreen.CombatCamera != (NativeObject)null)
			{
				return ((MissionView)this).MissionScreen.CombatCamera;
			}
			return null;
		}
	}

	public FirstScenePresetCamera Initialization()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		controlCamera = Camera.CreateCamera();
		controlCamera.FillParametersFrom(combatCamera);
		gameEntity = combatCamera.Entity;
		objectWorldFrame = combatCamera.Frame;
		controlCamera.Frame = objectWorldFrame;
		controlCameraFrameRotation = controlCamera.Frame.rotation;
		GetFovVertical = controlCamera.GetFovVertical();
		((MissionBehavior)this).Mission.GetMissionBehavior<SpecialEffectController>().SpecialEffectOperation(ref controlCamera, ((MissionBehavior)this).Mission);
		return this;
	}

	public void drink()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		((MissionBehavior)this).Mission.GetMissionBehavior<SpecialEffectController>().SpecialEffectOperation(ref controlCamera, ((MissionBehavior)this).Mission);
		((MissionView)this).MissionScreen.CustomCamera = controlCamera;
		MatrixFrame cameraFrame = Agent.Main.Frame;
		RotationalMove.Move(ref cameraFrame, 1.5707963f, MatrixFrame.Identity.rotation.s);
		RotationalMove.Move(ref cameraFrame, 3.1415925f, MatrixFrame.Identity.rotation.f);
		cameraFrame.origin = Agent.Main.GetEyeGlobalPosition();
		HorizontalMove.Move(ref cameraFrame, 2f);
		RotationalMove.Move(ref cameraFrame, -0.31415924f, MatrixFrame.Identity.rotation.f);
		RotationalMove.Move(ref cameraFrame, 0.07853981f, MatrixFrame.Identity.rotation.s);
		controlCamera.Frame = cameraFrame;
	}

	public void FirstCamera()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		controlCamera.Frame = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_camera_000").GetFrame();
	}

	private void SetCameraFrame(Vec3 position, Vec3 direction, out MatrixFrame cameraFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		cameraFrame.origin = position;
		cameraFrame.rotation.s = Vec3.Side;
		cameraFrame.rotation.f = Vec3.Up;
		cameraFrame.rotation.u = -direction;
		((Mat3)(ref cameraFrame.rotation)).Orthonormalize();
	}

	public void SecondCamera()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		((MissionBehavior)this).Mission.GetMissionBehavior<SpecialEffectController>().SpecialEffectLinearControl(new AbstractSpecialEffectTemplateStruct(((MissionBehavior)this).Mission.GetMissionBehavior<AgentControllerSwitch>(), ((MissionBehavior)this).Mission.MainAgent, (ControllerType)1), new AbstractSpecialEffectTemplateStruct(((MissionBehavior)this).Mission.GetMissionBehavior<FollowTheCamera>(), FirstScenePreset.formation2.GetUnitWithIndex(FirstScenePreset.formation2.CountOfUnits - 1), 5f, 6.8f, 0f, 3.1415925f));
		FirstScenePreset.formation2.GetUnitWithIndex(FirstScenePreset.formation2.CountOfUnits - 1).GetTorch();
		int countOfUnits = FirstScenePreset.formation1.CountOfUnits;
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < countOfUnits; i++)
		{
			list.Add(FirstScenePreset.formation1.GetUnitWithIndex(i));
		}
		Blow val = new Blow
		{
			VictimBodyPart = (BoneBodyPartType)2,
			InflictedDamage = 1000,
			SelfInflictedDamage = 1,
			AbsorbedByArmor = 0f,
			DamageCalculated = true
		};
		for (int j = 0; j < countOfUnits; j++)
		{
			list[countOfUnits - 1].Die(val, (KillInfo)(-1));
		}
	}

	public void ThirdCamera()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		controlCamera.SetFovVertical(GetFovVertical, Screen.AspectRatio, 0.02f, 200f);
		controlCamera.Frame = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_camera_002").GetFrame();
		MatrixFrame cameraFrame = controlCamera.Frame;
		HorizontalMove.Move(ref cameraFrame, 60f);
		((MissionBehavior)this).Mission.GetMissionBehavior<SpecialEffectController>().SpecialEffectLinearControl(new AbstractSpecialEffectTemplateStruct(((MissionBehavior)this).Mission.GetMissionBehavior<PointToPointRotationAndMovement>(), 0.003f), new AbstractSpecialEffectTemplateStruct(((MissionBehavior)this).Mission.GetMissionBehavior<PointToPointRotationAndMovement>(), cameraFrame.origin, cameraFrame.rotation));
		int countOfUnits = FirstScenePreset.formation2.CountOfUnits;
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < countOfUnits; i++)
		{
			list.Add(FirstScenePreset.formation2.GetUnitWithIndex(i));
		}
		Blow val = new Blow
		{
			VictimBodyPart = (BoneBodyPartType)2,
			InflictedDamage = 1000,
			SelfInflictedDamage = 1,
			AbsorbedByArmor = 0f,
			DamageCalculated = true
		};
		for (int j = 0; j < countOfUnits; j++)
		{
			list[countOfUnits - 1].Die(val, (KillInfo)(-1));
		}
	}

	public void EndCamera()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((MissionView)this).MissionScreen.UpdateFreeCamera(((MissionView)this).MissionScreen.CustomCamera.Frame);
		((MissionView)this).MissionScreen.CustomCamera = null;
		controlCamera.ReleaseCamera();
		Agent.Main.Controller = (ControllerType)2;
	}

	public void BattleEnd()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		controlCamera.Frame = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_camera_002").GetFrame();
	}
}
