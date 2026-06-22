using StoryCamera.InstanceZonesSystem.Realization;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

internal class BossMonsterComponent : AgentComponent
{
	public BossMonsterComponent(Agent agent)
		: base(agent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		agent.OnAgentHealthChanged += new OnAgentHealthChangedDelegate(BossMonsterDie);
		base.Agent.SetWatchState((WatchState)2);
		Light val = Light.CreatePointLight(20f);
		val.Intensity = 50f;
		val.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
		base.Agent.AgentVisuals.GetEntity().AddLight(val);
	}

	public void BossMonsterDie(Agent agent, float oldHealth, float newHealth)
	{
		if (agent.Health < 1f)
		{
			InstanceZones.Current.Success();
		}
	}
}
