using System.Collections.Generic;
using NetworkMessages.FromServer;
using StoryCamera.CameraControlSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace StoryCamera.CameraMission;

public class CreateMissionObjectFromPrefab : MissionLogic
{
	public MatrixFrame frame3;

	public GameEntity gameEntity { get; set; }

	public Mission mission { get; set; }

	public MatrixFrame frame { get; set; }

	public MatrixFrame frame2 { get; set; }

	public string prefab { get; set; }

	public bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public float speed { get; set; }

	public Agent agent { get; set; }

	public GameEntity CreatePrefab(Mission mission, string prefab, MatrixFrame frame, MatrixFrame frame2, float speed, Agent agent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		this.mission = mission;
		this.frame = frame;
		this.prefab = prefab;
		this.frame2 = frame2;
		frame3 = this.frame;
		this.speed = speed;
		this.agent = agent;
		MatrixFrame val = this.frame2;
		val.rotation.u = -this.frame2.rotation.u;
		this.frame2 = val;
		if (!GameNetwork.IsClientOrReplay)
		{
			gameEntity = GameEntity.Instantiate(mission.Scene, prefab, frame);
			MissionObject firstScriptOfType = gameEntity.GetFirstScriptOfType<MissionObject>();
			List<MissionObjectId> list = new List<MissionObjectId>();
			foreach (GameEntity child in gameEntity.GetChildren())
			{
				MissionObject firstScriptOfType2;
				if ((firstScriptOfType2 = child.GetFirstScriptOfType<MissionObject>()) != null)
				{
					list.Add(firstScriptOfType2.Id);
				}
			}
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage((GameNetworkMessage)new CreateMissionObject(firstScriptOfType.Id, prefab, frame, list));
				GameNetwork.EndBroadcastModuleEvent((EventBroadcastFlags)16, (NetworkCommunicator)null);
				mission.AddDynamicallySpawnedMissionObjectInfo(new DynamicallyCreatedEntity(prefab, firstScriptOfType.Id, frame, ref list));
			}
			trigger = true;
			return gameEntity;
		}
		return null;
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
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = 0.1f;
		float num3 = 0.01f;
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
			float num4 = MathF.Abs(((Vec3)(ref val5))[0]);
			val5 = ((Mat3)(ref val4))[0];
			if (MathF.Abs(num4 - MathF.Abs(((Vec3)(ref val5))[0])) < num3)
			{
				num++;
			}
			val5 = ((Mat3)(ref val3))[1];
			float num5 = MathF.Abs(((Vec3)(ref val5))[1]);
			val5 = ((Mat3)(ref val4))[1];
			if (MathF.Abs(num5 - MathF.Abs(((Vec3)(ref val5))[1])) < num3)
			{
				num++;
			}
			val5 = ((Mat3)(ref val3))[2];
			float num6 = MathF.Abs(((Vec3)(ref val5))[2]);
			val5 = ((Mat3)(ref val4))[2];
			if (MathF.Abs(num6 - MathF.Abs(((Vec3)(ref val5))[2])) < num3)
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

	public override void OnMissionTick(float dt)
	{
		((MissionBehavior)this).OnMissionTick(dt);
		MovePrefab();
	}

	public void MovePrefab()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (trigger)
		{
			if (trigger2 && DifferenceJudgment<Vec3>(frame3.origin, frame2.origin) && DifferenceJudgment<Mat3>(frame3.rotation, frame2.rotation))
			{
				trigger = false;
				trigger2 = false;
				Blow val = new Blow
				{
					VictimBodyPart = (BoneBodyPartType)2,
					InflictedDamage = 9,
					SelfInflictedDamage = 1,
					AbsorbedByArmor = 0f,
					DamageCalculated = true
				};
				AttackCollisionData attackCollisionDataForDebugPurpose = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(false, false, false, false, false, true, false, true, true, true, false, false, (CombatCollisionResult)1, 1, 1, 1, val.BoneIndex, val.VictimBodyPart, val.BoneIndex, (UsageDirection)(-1), 1, (CombatHitResultFlags)0, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, Vec3.Invalid, Vec3.Invalid, Vec3.Invalid, Vec3.Invalid, Vec3.Invalid, Vec3.Invalid, Vec3.Invalid);
				agent.RegisterBlow(val, ref attackCollisionDataForDebugPurpose);
				gameEntity.ClearComponents();
				gameEntity.AddParticleSystemComponent("psys_game_blood_1");
			}
			PointToPointMove.Move(ref frame3, frame2.rotation, speed * 10f);
			PointToPointMove.Move(ref frame3, frame2.origin, speed);
			gameEntity.SetFrame(ref frame3);
			trigger2 = true;
		}
	}
}
