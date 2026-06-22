using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Screens;

namespace StoryCamera.SpecialEffectTemplates;

internal class OriginalCamera : AbstractSpecialEffectTemplate
{
	public override MatrixFrame targetMatrixFrame { get; set; }

	public override Camera controlCamera { get; set; }

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public MissionScreen missionScreen { get; set; }

	public override bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		targetMatrixFrame = targetMatrixFrame;
		this.controlMission = controlMission;
		this.speed = speed;
		trigger = true;
	}

	public override void SpecialEffectOperation(ref Camera controlCamera, MissionScreen missionScreen, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		targetMatrixFrame = targetMatrixFrame;
		this.controlMission = controlMission;
		this.missionScreen = missionScreen;
		this.speed = speed;
		trigger = true;
	}

	public override void OnMissionScreenTick(float dt)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		((MissionView)this).OnMissionScreenTick(dt);
		if (trigger && (NativeObject)(object)missionScreen.CustomCamera != (NativeObject)null)
		{
			missionScreen.UpdateFreeCamera(missionScreen.CustomCamera.Frame);
			missionScreen.CustomCamera = null;
			controlCamera.ReleaseCamera();
			trigger2 = true;
		}
		if (trigger && (NativeObject)(object)missionScreen.CustomCamera == (NativeObject)null)
		{
			trigger2 = true;
		}
		if (trigger && trigger2)
		{
			trigger = false;
			trigger2 = false;
		}
	}
}
