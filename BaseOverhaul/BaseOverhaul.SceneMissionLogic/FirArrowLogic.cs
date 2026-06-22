using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BaseOverhaul.SceneMissionLogic;

internal class FirArrowLogic : MissionLogic
{
	private List<Missile> tempList = new List<Missile>();

	public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((MissionBehavior)this).Mission.Mode != 2)
		{
			return;
		}
		foreach (Missile missile in Mission.Current.Missiles)
		{
			if (missile.ShooterAgent == shooterAgent && !tempList.Contains(missile))
			{
				missile.Entity.AddParticleSystemComponent("psys_game_burning_agent");
				Light val = Light.CreatePointLight(4f);
				val.Intensity = 3f;
				val.LightColor = new Vec3(0.85f, 0.4f, 0f, -1f);
				missile.Entity.AddLight(val);
				tempList.Add(missile);
			}
		}
	}

	public override void OnMissileCollisionReaction(MissileCollisionReaction collisionReaction, Agent attackerAgent, Agent attachedAgent, sbyte attachedBoneIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)((MissionBehavior)this).Mission.Mode != 2)
		{
			return;
		}
		List<Missile> list = new List<Missile>();
		foreach (Missile temp in tempList)
		{
			if (Mission.Current.Missiles.Contains(temp) && attackerAgent == temp.ShooterAgent)
			{
				temp.Entity.RemoveAllParticleSystems();
				if ((NativeObject)(object)temp.Entity.GetLight() != (NativeObject)null)
				{
					temp.Entity.RemoveComponent((GameEntityComponent)(object)temp.Entity.GetLight());
				}
				list.Add(temp);
			}
		}
		list.ForEach(delegate(Missile missile)
		{
			tempList.Remove(missile);
		});
	}
}
