using System.Collections.Generic;
using StoryCamera.CameraControlSystem;
using StoryCamera.Utils;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

internal class SmoothMovement : AbstractSpecialEffectTemplate
{
	private MatrixFrame rotaryPositioning = MatrixFrame.Identity;

	public override MatrixFrame targetMatrixFrame { get; set; } = default(MatrixFrame);

	public override Camera controlCamera { get; set; } = Camera.CreateCamera();

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public Vec3 targetVec3 { get; set; }

	public List<Vec3> targetVec3s { get; set; } = new List<Vec3>();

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

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission, float speed, Vec3 targetVec3, float dt = 0f)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		this.targetVec3 = targetVec3;
		this.controlMission = controlMission;
		this.speed = speed;
		targetVec3s.Add(this.targetVec3);
		trigger = true;
	}

	private bool RotationDifferenceJudgment(Vec3 m1, Vec3 m2)
	{
		int num = 0;
		float num2 = 0.1f;
		if (MathF.Abs(((Vec3)(ref m1))[0] - ((Vec3)(ref m2))[0]) < num2)
		{
			num++;
		}
		if (MathF.Abs(((Vec3)(ref m1))[1] - ((Vec3)(ref m2))[1]) < num2)
		{
			num++;
		}
		if (MathF.Abs(((Vec3)(ref m1))[2] - ((Vec3)(ref m2))[2]) < num2)
		{
			num++;
		}
		if (num == 3)
		{
			return true;
		}
		return false;
	}

	public override void Targe(ref MatrixFrame originalPosition, float movingDistance, int type)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case 1:
			HorizontalMove.Move(ref originalPosition, movingDistance, (CameraMoveEnum)type);
			break;
		case 2:
			HorizontalMove.Move(ref originalPosition, movingDistance, (CameraMoveEnum)type);
			break;
		case 3:
			HorizontalMove.Move(ref originalPosition, movingDistance, (CameraMoveEnum)type);
			break;
		}
		targetVec3s.Add(originalPosition.origin);
		trigger = true;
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
		if (trigger2 && (controlCamera.Frame == targetMatrixFrame || RotationDifferenceJudgment(controlCamera.Frame.origin, targetVec3s[0])))
		{
			targetVec3s.Remove(targetVec3s[0]);
			if (targetVec3s.Count == 0)
			{
				trigger = false;
				trigger2 = false;
			}
		}
		if (trigger)
		{
			Camera val = Camera.CreateCamera();
			val = controlCamera;
			PointToPointMove.Move(ref val, targetVec3s[0], speed);
			controlCamera = val;
			trigger2 = true;
		}
	}
}
