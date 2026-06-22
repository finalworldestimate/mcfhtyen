using StoryCamera.CameraControlSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

public class FollowTheCamera : AbstractSpecialEffectTemplate
{
	private MatrixFrame rotaryPositioning = MatrixFrame.Identity;

	public MatrixFrame mainAgentPosition;

	public float dt2 = 0f;

	private MissionTimer missionTimer;

	public override MatrixFrame targetMatrixFrame { get; set; }

	public override Camera controlCamera { get; set; }

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public Vec3 eyeGlobalPosition { get; set; }

	public override bool trigger { get; set; } = false;

	public float radianS { get; set; } = 0f;

	public float radianF { get; set; } = 0f;

	public float radianU { get; set; } = 0f;

	public Agent agent { get; set; }

	public float time { get; set; } = 0f;

	public float distance { get; set; }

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

	public override void SpecialEffectOperation(ref Camera controlCamera, Agent agent, float distance, float time, float radianS = 0f, float radianF = 0f, float radianU = 0f)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (this.time == 0f)
		{
			this.controlCamera = controlCamera;
			this.agent = agent;
			this.distance = distance;
			this.time = time;
			missionTimer = new MissionTimer(time);
			this.radianS = radianS;
			this.radianF = radianF;
			this.radianU = radianU;
			trigger = true;
		}
	}

	public override void OnMissionScreenTick(float dt)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		((MissionView)this).OnMissionScreenTick(dt);
		if (!trigger)
		{
			return;
		}
		float num = time;
		MissionTime startTime = missionTimer.GetStartTime();
		if (num - ((MissionTime)(ref startTime)).ElapsedSeconds <= 0.1f)
		{
			float num2 = time;
			startTime = missionTimer.GetStartTime();
			if (num2 - ((MissionTime)(ref startTime)).ElapsedSeconds >= 0f)
			{
				trigger = false;
				return;
			}
		}
		MatrixFrame cameraFrame = agent.Frame;
		RotationalMove.Move(ref cameraFrame, 1.5707963f, rotaryPositioning.rotation.s);
		RotationalMove.Move(ref cameraFrame, radianS, rotaryPositioning.rotation.s);
		RotationalMove.Move(ref cameraFrame, radianF, rotaryPositioning.rotation.f);
		RotationalMove.Move(ref cameraFrame, radianU, rotaryPositioning.rotation.u);
		cameraFrame.origin = agent.GetEyeGlobalPosition();
		HorizontalMove.Move(ref cameraFrame, distance);
		controlCamera.Frame = cameraFrame;
	}
}
