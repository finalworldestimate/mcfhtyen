using StoryCamera.CameraControlSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

public class EyePerspective : AbstractSpecialEffectTemplate
{
	public MatrixFrame mainAgentPosition;

	public override MatrixFrame targetMatrixFrame { get; set; }

	public override Camera controlCamera { get; set; }

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public Vec3 eyeGlobalPosition { get; set; }

	public override bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		targetMatrixFrame = targetMatrixFrame;
		this.controlMission = controlMission;
		eyeGlobalPosition = this.controlMission.MainAgent.GetEyeGlobalPosition();
		mainAgentPosition = controlCamera.Frame;
		mainAgentPosition.origin = eyeGlobalPosition;
		this.speed = speed;
		trigger = true;
	}

	public override void OnMissionScreenTick(float dt)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((MissionView)this).OnMissionScreenTick(dt);
		if (trigger)
		{
			if (trigger2)
			{
				trigger = false;
				trigger2 = false;
			}
			HorizontalMove.Move(ref mainAgentPosition, -0.3f);
			controlCamera.Frame = mainAgentPosition;
			trigger2 = true;
		}
	}
}
