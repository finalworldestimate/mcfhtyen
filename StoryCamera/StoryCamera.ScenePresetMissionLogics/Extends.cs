using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.Utils;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.ScenePresetMissionLogics;

public static class Extends
{
	public static int count;

	private static float dt3;

	public static Formation TransformationFormation(this List<Agent> agents, Vec2 LookDirection = default(Vec2))
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Formation val = new Formation(agents.First().Team, 2);
		val.ArrangementOrder = ArrangementOrder.ArrangementOrderColumn;
		if (LookDirection == default(Vec2))
		{
			Vec3 lookDirection = agents.First().LookDirection;
			LookDirection = ((Vec3)(ref lookDirection)).AsVec2;
		}
		Invoke.SetFieldNotPublicPro(val, "_direction", LookDirection);
		Invoke.SetFieldNotPublicPro(val.ArrangementOrder, "_runRestriction", 0f);
		IFormationArrangement arrangement = val.Arrangement;
		foreach (Agent agent in agents)
		{
			agent.Formation = val;
		}
		val.AI.OnActiveBehaviorChanged += (Action<Formation>)Invoke.GetFieldNotPublicPro(agents.First().Team, "OnFormationAIActiveBehaviorChanged");
		return val;
	}

	public static Formation TransformationFormation(this Agent agent, Vec2 LookDirection = default(Vec2))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Formation val = new Formation(agent.Team, 2);
		val.ArrangementOrder = ArrangementOrder.ArrangementOrderColumn;
		if (LookDirection == default(Vec2))
		{
			Vec3 lookDirection = agent.LookDirection;
			LookDirection = ((Vec3)(ref lookDirection)).AsVec2;
		}
		Invoke.SetFieldNotPublicPro(val, "_direction", LookDirection);
		Invoke.SetFieldNotPublicPro(val.ArrangementOrder, "_runRestriction", 0f);
		agent.Formation = val;
		val.AI.OnActiveBehaviorChanged += (Action<Formation>)Invoke.GetFieldNotPublicPro(agent.Team, "OnFormationAIActiveBehaviorChanged");
		return val;
	}

	public static Agent NewUseGameObject<T>(this Agent agent, string tag, bool IsChildren = false) where T : ScriptComponentBehavior
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		GameEntity val = null;
		List<GameEntity> source = Mission.Current.Scene.FindEntitiesWithTag(tag).ToList();
		if (!IsChildren)
		{
			val = source.Where((GameEntity x) => x.GlobalPosition.Contrast(agent.Position)).First();
			agent.UseGameObject((UsableMissionObject)(object)val.GetFirstScriptOfType<T>().ReflectionAttribute<T, List<StandingPoint>>("StandingPoints").First(), -1);
			return agent;
		}
		val = source.Where((GameEntity x) => x.GlobalPosition.Contrast(agent.Position)).First().GetChildren()
			.First();
		agent.UseGameObject((UsableMissionObject)(object)val.GetFirstScriptOfType<T>(), -1);
		return agent;
	}

	public static List<Agent> ALLAgent(this Dictionary<int, List<Agent>> agents)
	{
		List<Agent> list = new List<Agent>();
		foreach (List<Agent> value in agents.Values)
		{
			list.AddRange(value);
		}
		return list;
	}

	public static List<Agent> ALLSetHealth(this List<Agent> agents, float Health)
	{
		foreach (Agent agent in agents)
		{
			agent.Health = Health;
		}
		return agents;
	}

	public static Dictionary<int, List<Agent>> GoToPosition(this Dictionary<int, List<Agent>> agents, Vec3 vec3, Vec3 vec32)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		List<Agent> list = new List<Agent>();
		foreach (List<Agent> value in agents.Values)
		{
			list.AddRange(value);
		}
		Vec3 position;
		if (list.First().MountAgent != null)
		{
			position = list.First().MountAgent.Position;
			if (((Vec3)(ref position)).AsVec2.Contrast(((Vec3)(ref vec3)).AsVec2))
			{
				Vec2 asVec = ((Vec3)(ref vec32)).AsVec2;
				list.First().MountAgent.SetTargetPositionSynched(ref asVec);
				list.First().SetTargetPositionSynched(ref asVec);
			}
		}
		else
		{
			position = list.First().Position;
			if (((Vec3)(ref position)).AsVec2.Contrast(((Vec3)(ref vec3)).AsVec2))
			{
				Vec2 asVec2 = ((Vec3)(ref vec32)).AsVec2;
				list.First().SetTargetPositionSynched(ref asVec2);
			}
		}
		return agents;
	}

	public static List<Agent> GetTorch2(this List<Agent> agents)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = default(MissionWeapon);
		foreach (Agent agent in agents)
		{
			((MissionWeapon)(ref val))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_torch_2"), (ItemModifier)null, (Banner)null);
			agent.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val);
			Light val2 = Light.CreatePointLight(20f);
			val2.Intensity = 50f;
			val2.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
			agent.GetWeaponEntityFromEquipmentSlot((EquipmentIndex)4).AddLight(val2);
		}
		return agents;
	}

	public static List<Agent> GetTorch3(this List<Agent> agents)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = default(MissionWeapon);
		for (int i = 0; i < agents.Count; i++)
		{
			if (i % 5 == 0)
			{
				((MissionWeapon)(ref val))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_torch_2"), (ItemModifier)null, (Banner)null);
				agents[i].EquipWeaponWithNewEntity((EquipmentIndex)4, ref val);
				Light val2 = Light.CreatePointLight(20f);
				val2.Intensity = 50f;
				val2.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
				agents[i].GetWeaponEntityFromEquipmentSlot((EquipmentIndex)4).AddLight(val2);
			}
		}
		return agents;
	}

	public static List<Agent> GetTorch(this List<Agent> agents)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = default(MissionWeapon);
		foreach (Agent agent in agents)
		{
			((MissionWeapon)(ref val))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_torch_1"), (ItemModifier)null, (Banner)null);
			agent.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val);
			MatrixFrame val2 = new MatrixFrame(Mat3.Identity, new Vec3(0f, 0.02f, 0f, -1f));
			MatrixFrame val3 = ((MatrixFrame)(ref val2)).Elevate(0.3f);
			ParticleSystem.CreateParticleSystemAttachedToBone("small_torch_flame", agent.AgentVisuals.GetSkeleton(), agent.Monster.OffHandItemBoneIndex, ref val3);
			Light val4 = Light.CreatePointLight(50f);
			val4.Intensity = 100f;
			val4.Frame = new MatrixFrame(Mat3.Identity, new Vec3(0f, 3f, 4f, -1f));
			val4.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
			agent.GetWeaponEntityFromEquipmentSlot((EquipmentIndex)4).AddLight(val4);
			agent.TryToWieldWeaponInSlot((EquipmentIndex)4, (WeaponWieldActionType)0, true);
		}
		return agents;
	}

	public static Agent GetTorch(this Agent agent)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = default(MissionWeapon);
		((MissionWeapon)(ref val))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_torch_1"), (ItemModifier)null, (Banner)null);
		agent.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val);
		MatrixFrame val2 = new MatrixFrame(Mat3.Identity, new Vec3(0f, 0.02f, 0f, -1f));
		MatrixFrame val3 = ((MatrixFrame)(ref val2)).Elevate(0.3f);
		ParticleSystem.CreateParticleSystemAttachedToBone("small_torch_flame", agent.AgentVisuals.GetSkeleton(), agent.Monster.OffHandItemBoneIndex, ref val3);
		Light val4 = Light.CreatePointLight(50f);
		val4.Intensity = 100f;
		val4.Frame = new MatrixFrame(Mat3.Identity, new Vec3(0f, 3f, 4f, -1f));
		val4.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
		agent.GetWeaponEntityFromEquipmentSlot((EquipmentIndex)4).AddLight(val4);
		agent.TryToWieldWeaponInSlot((EquipmentIndex)4, (WeaponWieldActionType)0, true);
		return agent;
	}

	public static List<Agent> GetTorch4(this List<Agent> agents)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		MissionWeapon val = default(MissionWeapon);
		for (int i = 0; i < agents.Count; i++)
		{
			if (i % 5 == 0)
			{
				((MissionWeapon)(ref val))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_torch_1"), (ItemModifier)null, (Banner)null);
				agents[i].EquipWeaponWithNewEntity((EquipmentIndex)4, ref val);
				MatrixFrame val2 = new MatrixFrame(Mat3.Identity, new Vec3(0f, 0.02f, 0f, -1f));
				MatrixFrame val3 = ((MatrixFrame)(ref val2)).Elevate(0.3f);
				ParticleSystem.CreateParticleSystemAttachedToBone("small_torch_flame", agents[i].AgentVisuals.GetSkeleton(), agents[i].Monster.OffHandItemBoneIndex, ref val3);
				Light val4 = Light.CreatePointLight(50f);
				val4.Intensity = 100f;
				val4.Frame = new MatrixFrame(Mat3.Identity, new Vec3(0f, 3f, 4f, -1f));
				val4.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
				agents[i].GetWeaponEntityFromEquipmentSlot((EquipmentIndex)4).AddLight(val4);
				agents[i].TryToWieldWeaponInSlot((EquipmentIndex)4, (WeaponWieldActionType)0, true);
			}
		}
		return agents;
	}

	public static Agent GoToPosition(this Agent agent, Vec3 vec3, Vec3 vec32)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vec3 position;
		if (agent.MountAgent != null)
		{
			position = agent.MountAgent.Position;
			if (((Vec3)(ref position)).AsVec2.Contrast(((Vec3)(ref vec3)).AsVec2))
			{
				Vec2 asVec = ((Vec3)(ref vec32)).AsVec2;
				agent.MountAgent.SetTargetPositionSynched(ref asVec);
				agent.SetTargetPositionSynched(ref asVec);
			}
		}
		else
		{
			position = agent.Position;
			if (((Vec3)(ref position)).AsVec2.Contrast(((Vec3)(ref vec3)).AsVec2))
			{
				Vec2 asVec2 = ((Vec3)(ref vec32)).AsVec2;
				agent.SetTargetPositionSynched(ref asVec2);
			}
		}
		return agent;
	}

	public static List<Agent> AllSetColumnwiseFollowAgent(this List<Agent> agents)
	{
		Vec2 val = default(Vec2);
		((Vec2)(ref val))._002Ector(0f, 3f);
		for (int i = 0; i < agents.Count; i++)
		{
			if (i - 1 >= 0)
			{
				agents[i].SetColumnwiseFollowAgent(agents[i - 1], ref val);
			}
		}
		return agents;
	}

	public static Dictionary<int, List<Agent>> AllSetColumnwiseFollowAgent(this Dictionary<int, List<Agent>> agents)
	{
		List<Agent> list = new List<Agent>();
		foreach (List<Agent> value in agents.Values)
		{
			list.AddRange(value);
		}
		Vec2 val = default(Vec2);
		((Vec2)(ref val))._002Ector(0f, 3f);
		for (int i = 0; i < list.Count; i++)
		{
			if (i - 1 >= 0)
			{
				list[i].SetColumnwiseFollowAgent(list[i - 1], ref val);
			}
		}
		return agents;
	}

	public static bool Contrast(this Vec2 x, Vec2 x2)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = 0.1f;
		Vec2 val = x;
		Vec2 val2 = x2;
		if (MathF.Abs(((Vec2)(ref val))[0] - ((Vec2)(ref val2))[0]) < num2)
		{
			num++;
		}
		if (MathF.Abs(((Vec2)(ref val))[1] - ((Vec2)(ref val2))[1]) < num2)
		{
			num++;
		}
		if (num >= 2)
		{
			return true;
		}
		return false;
	}

	public static bool Contrast(this Vec3 x, Vec3 x2)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = 0.1f;
		Vec3 val = x;
		Vec3 val2 = x2;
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
		if (num >= 2)
		{
			return true;
		}
		return false;
	}

	public static bool Contrast2(this Vec3 x, Vec3 x2)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		float num2 = 10f;
		Vec3 val = x;
		Vec3 val2 = x2;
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
		if (num >= 3)
		{
			return true;
		}
		return false;
	}

	public static Formation ContainJudgementSetMovementOrder(this Formation formation, Vec3 vec3, ref bool flag, ref bool flag2, ref bool flag3, Action action = null, MissionTimer missionTimer = null, float dt2 = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (flag)
		{
			flag = false;
			formation.SetMovementOrder(MovementOrder.MovementOrderMove(new WorldPosition(Mission.Current.Scene, vec3)));
		}
		if (flag3)
		{
			MissionTime startTime = missionTimer.GetStartTime();
			if (dt2 - ((MissionTime)(ref startTime)).ElapsedSeconds <= 0.26f)
			{
				startTime = missionTimer.GetStartTime();
				if (dt2 - ((MissionTime)(ref startTime)).ElapsedSeconds >= 0f)
				{
					action();
					flag2 = true;
					flag3 = false;
				}
			}
		}
		return formation;
	}
}
