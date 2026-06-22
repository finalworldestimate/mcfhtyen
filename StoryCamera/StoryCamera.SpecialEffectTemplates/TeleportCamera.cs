using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

internal class TeleportCamera : AbstractSpecialEffectTemplate
{
	public override MatrixFrame targetMatrixFrame { get; set; } = default(MatrixFrame);

	public override Camera controlCamera { get; set; } = Camera.CreateCamera();

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public Vec3 targetVec3 { get; set; }

	public new Mat3 targetMat3 { get; set; }

	public List<Vec3> targetVec3s { get; set; } = new List<Vec3>();

	public List<Mat3> targetMat3s { get; set; } = new List<Mat3>();

	public override bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public bool trigger3 { get; set; } = false;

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
		this.controlCamera = controlCamera;
		this.targetVec3 = targetVec3;
		this.controlMission = controlMission;
		this.speed = speed;
	}

	private bool DifferenceJudgment<T>(T ob1, T ob2)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = 0.1f;
		float num3 = 0.001f;
		if (ob1.GetType() == typeof(Vec3) && ob1.GetType() == typeof(Vec3))
		{
			Vec3 val = (Vec3)(object)ob1;
			Vec3 val2 = (Vec3)(object)ob2;
			if (MathF.Abs(((Vec3)(ref val))[0] - ((Vec3)(ref val2))[0]) < num2)
			{
				num++;
			}
			if (MathF.Abs(((Vec3)(ref val))[1] - ((Vec3)(ref val2))[1]) < num2)
			{
				num++;
			}
			if (MathF.Abs(((Vec3)(ref val))[2] - ((Vec3)(ref val2))[2]) < num2)
			{
				num++;
			}
			if (num == 3)
			{
				return true;
			}
		}
		if (ob1.GetType() == typeof(Mat3) && ob1.GetType() == typeof(Mat3))
		{
			Mat3 val3 = (Mat3)(object)ob1;
			Mat3 val4 = (Mat3)(object)ob2;
			Vec3 val5 = ((Mat3)(ref val3))[0];
			float num4 = ((Vec3)(ref val5))[0];
			val5 = ((Mat3)(ref val4))[0];
			if (MathF.Abs(num4 - ((Vec3)(ref val5))[0]) < num3)
			{
				num++;
			}
			val5 = ((Mat3)(ref val3))[1];
			float num5 = ((Vec3)(ref val5))[1];
			val5 = ((Mat3)(ref val4))[1];
			if (MathF.Abs(num5 - ((Vec3)(ref val5))[1]) < num3)
			{
				num++;
			}
			val5 = ((Mat3)(ref val3))[2];
			float num6 = ((Vec3)(ref val5))[2];
			val5 = ((Mat3)(ref val4))[2];
			if (MathF.Abs(num6 - ((Vec3)(ref val5))[2]) < num3)
			{
				num++;
			}
			if (num == 3)
			{
				return true;
			}
		}
		return false;
	}

	public override void Targe(Vec3 targetVec3, Mat3 targetMat3)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		targetVec3s.Add(targetVec3);
		targetMat3s.Add(targetMat3);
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (trigger)
		{
			Camera val = Camera.CreateCamera();
			val = controlCamera;
			MatrixFrame frame = val.Frame;
			if (targetMat3s.Count != 0)
			{
				frame.rotation = targetMat3s[0];
				trigger2 = true;
			}
			if (targetVec3s.Count != 0)
			{
				frame.origin = targetVec3s[0];
				trigger3 = true;
			}
			val.Frame = frame;
			controlCamera = val;
		}
		if (trigger2)
		{
			trigger2 = TriggerMonitor(targetMat3s, controlCamera.Frame.rotation);
		}
		if (trigger3)
		{
			trigger3 = TriggerMonitor(targetVec3s, controlCamera.Frame.origin);
		}
		if (!trigger2 && !trigger3)
		{
			trigger = false;
		}
	}

	public bool TriggerMonitor<T>(List<T> obj1, T obj2)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (controlCamera.Frame == targetMatrixFrame || DifferenceJudgment(obj2, obj1[0]))
		{
			obj1.Remove(obj1[0]);
			if (obj1.Count == 0)
			{
				return false;
			}
		}
		return true;
	}
}
