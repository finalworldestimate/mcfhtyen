using System.Collections.Generic;
using StoryCamera.CameraControlSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

internal class RotateSwingCoordinateVersion : AbstractSpecialEffectTemplate
{
	private MatrixFrame rotaryPositioning = MatrixFrame.Identity;

	public override MatrixFrame targetMatrixFrame { get; set; } = default(MatrixFrame);

	public override Camera controlCamera { get; set; } = Camera.CreateCamera();

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public new Mat3 targetMat3 { get; set; }

	public List<Mat3> targetMat3s { get; set; } = new List<Mat3>();

	public override bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public override void OnMissionTick(float dt)
	{
		((MissionBehavior)this).OnMissionTick(dt);
	}

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		targetMatrixFrame = targetMatrixFrame;
		this.controlMission = controlMission;
		this.speed = speed;
	}

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission, float speed, Mat3 targetMat3, float dt = 0f)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		this.targetMat3 = targetMat3;
		this.controlMission = controlMission;
		this.speed = speed;
	}

	private bool RotationDifferenceJudgment(Mat3 m1, Mat3 m2)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = 0.001f;
		Vec3 val = ((Mat3)(ref m1))[0];
		float num3 = ((Vec3)(ref val))[0];
		val = ((Mat3)(ref m2))[0];
		if (MathF.Abs(num3 - ((Vec3)(ref val))[0]) < num2)
		{
			num++;
		}
		val = ((Mat3)(ref m1))[1];
		float num4 = ((Vec3)(ref val))[1];
		val = ((Mat3)(ref m2))[1];
		if (MathF.Abs(num4 - ((Vec3)(ref val))[1]) < num2)
		{
			num++;
		}
		val = ((Mat3)(ref m1))[2];
		float num5 = ((Vec3)(ref val))[2];
		val = ((Mat3)(ref m2))[2];
		if (MathF.Abs(num5 - ((Vec3)(ref val))[2]) < num2)
		{
			num++;
		}
		if (num == 3)
		{
			return true;
		}
		return false;
	}

	public override void Targe(Vec3 Position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Vec3 val = Position - controlCamera.Frame.origin;
		Vec3 direction = ((Vec3)(ref val)).NormalizedCopy();
		SetCameraFrame(controlCamera.Frame.origin, direction, out rotaryPositioning);
		targetMat3s.Add(rotaryPositioning.rotation);
		trigger = true;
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

	public override void OnMissionScreenTick(float dt)
	{
		((MissionView)this).OnMissionScreenTick(dt);
		if (((MissionBehavior)this).Mission != null && ((MissionView)this).MissionScreen.IsMissionTickable)
		{
			UpdateFadeState(dt);
		}
	}

	protected void UpdateFadeState(float dt)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (trigger2 && (controlCamera.Frame == targetMatrixFrame || RotationDifferenceJudgment(controlCamera.Frame.rotation, targetMat3s[0])))
		{
			targetMat3s.Remove(targetMat3s[0]);
			if (targetMat3s.Count == 0)
			{
				trigger = false;
				trigger2 = false;
			}
		}
		if (trigger)
		{
			Camera val = Camera.CreateCamera();
			val = controlCamera;
			PointToPointMove.Move(ref val, targetMat3s[0], speed);
			controlCamera = val;
			trigger2 = true;
		}
	}
}
