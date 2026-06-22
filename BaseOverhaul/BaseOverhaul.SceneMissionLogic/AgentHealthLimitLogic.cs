using System;
using System.Collections.Generic;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BaseOverhaul.SceneMissionLogic;

internal class AgentHealthLimitLogic : MissionLogic
{
	private MissionAgentHandler _missionAgentHandler;

	private List<Agent> _playerSideAgents;

	private List<Agent> _opponentSideAgents;

	private GameEntity _weaponEntity;

	private ParticleSystem _mainHandParticle;

	private ParticleSystem _offHandParticle;

	public ParticleSystem _oneHitSwordParticle;

	public ParticleSystem[] particles;

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
	}

	public override void OnMissionTick(float dt)
	{
	}

	public void SetOneHitEffectEnable(Agent _agent)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected I4, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Invalid comparison between Unknown and I4
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Invalid comparison between Unknown and I4
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		if (_agent == null)
		{
			return;
		}
		Skeleton skeleton = _agent.AgentVisuals.GetSkeleton();
		MatrixFrame val = default(MatrixFrame);
		((MatrixFrame)(ref val))._002Ector(Mat3.Identity, new Vec3(0f, 0f, 0f, -1f));
		_mainHandParticle = ParticleSystem.CreateParticleSystemAttachedToBone("psys_game_blacksmith_flame", skeleton, Game.Current.DefaultMonster.MainHandItemBoneIndex, ref val);
		_offHandParticle = ParticleSystem.CreateParticleSystemAttachedToBone("psys_game_blacksmith_flame", skeleton, Game.Current.DefaultMonster.OffHandItemBoneIndex, ref val);
		EquipmentIndex wieldedItemIndex = _agent.GetWieldedItemIndex((HandIndex)0);
		if ((int)wieldedItemIndex == -1)
		{
			return;
		}
		GameEntity weaponEntityFromEquipmentSlot = _agent.GetWeaponEntityFromEquipmentSlot(wieldedItemIndex);
		MissionWeapon wieldedWeapon = _agent.WieldedWeapon;
		if (((MissionWeapon)(ref wieldedWeapon)).IsEmpty)
		{
			return;
		}
		MBAgentVisuals agentVisuals = _agent.AgentVisuals;
		if ((NativeObject)(object)agentVisuals == (NativeObject)null)
		{
			return;
		}
		int weaponLength = ((MissionWeapon)(ref wieldedWeapon)).GetWeaponStatsData()[0].WeaponLength;
		int num = (int)Math.Round((float)weaponLength / 10f);
		WeaponClass weaponClass = ((MissionWeapon)(ref wieldedWeapon)).CurrentUsageItem.WeaponClass;
		WeaponClass val2 = weaponClass;
		MatrixFrame val3;
		switch (val2 - 2)
		{
		default:
			return;
		case 0:
		case 1:
		case 4:
		case 6:
		{
			particles = (ParticleSystem[])(object)new ParticleSystem[num];
			for (int i = 1; i < num; i++)
			{
				val3 = new MatrixFrame(Mat3.Identity, new Vec3(0f, 0f, 0f, -1f));
				val = ((MatrixFrame)(ref val3)).Elevate((float)i * 0.1f);
				_oneHitSwordParticle = ParticleSystem.CreateParticleSystemAttachedToEntity("psys_game_blacksmith_flame", weaponEntityFromEquipmentSlot, ref val);
				skeleton.AddComponentToBone(Game.Current.DefaultMonster.MainHandItemBoneIndex, (GameEntityComponent)(object)_oneHitSwordParticle);
			}
			break;
		}
		case 2:
		case 3:
		case 7:
		case 8:
		case 9:
		{
			int num2 = ((num > 19) ? 9 : ((num > 15) ? 6 : ((num > 12) ? 5 : ((num > 10) ? 4 : 3))));
			particles = (ParticleSystem[])(object)new ParticleSystem[num2];
			int num3 = num - 1;
			while (num3 > 0 && num3 > num - num2)
			{
				val3 = new MatrixFrame(Mat3.Identity, new Vec3(0f, 0f, 0f, -1f));
				val = ((MatrixFrame)(ref val3)).Elevate((float)num3 * 0.1f);
				_oneHitSwordParticle = ParticleSystem.CreateParticleSystemAttachedToEntity("psys_game_blacksmith_flame", weaponEntityFromEquipmentSlot, ref val);
				skeleton.AddComponentToBone(Game.Current.DefaultMonster.MainHandItemBoneIndex, (GameEntityComponent)(object)_oneHitSwordParticle);
				num3--;
			}
			break;
		}
		case 5:
			return;
		}
		EquipmentIndex wieldedItemIndex2 = _agent.GetWieldedItemIndex((HandIndex)0);
		if ((int)wieldedItemIndex2 == -1)
		{
			wieldedItemIndex2 = (EquipmentIndex)(-1);
			wieldedItemIndex2 = _agent.GetWieldedItemIndex((HandIndex)1);
			if ((int)wieldedItemIndex2 == -1)
			{
				return;
			}
		}
		_agent.DropItem(wieldedItemIndex2, (WeaponClass)0);
		SpawnedItemEntity firstScriptOfType = weaponEntityFromEquipmentSlot.GetFirstScriptOfType<SpawnedItemEntity>();
		if (firstScriptOfType != null)
		{
			bool flag = default(bool);
			_agent.OnItemPickup(firstScriptOfType, (EquipmentIndex)(-1), ref flag);
		}
		_weaponEntity = weaponEntityFromEquipmentSlot;
	}
}
