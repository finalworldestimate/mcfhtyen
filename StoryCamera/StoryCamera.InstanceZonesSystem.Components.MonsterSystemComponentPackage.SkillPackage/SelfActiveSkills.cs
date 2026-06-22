using System;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SkillPackage;

internal class SelfActiveSkills : ISkill
{
	public SkillType SkillType { get; } = SkillType.SelfActiveSkills;

	private event Action<Agent> Effects;

	private event Func<Agent, Agent, bool> Triggers;

	public SelfActiveSkills(Action<Agent> effect, Func<Agent, Agent, bool> trigger = null)
	{
		Effects += effect;
		Triggers += trigger;
	}

	public ISkill AddEffect(params Action<Agent>[] effects)
	{
		foreach (Action<Agent> value in effects)
		{
			Effects += value;
		}
		return this;
	}

	public void Run(Agent selfAgent, Agent EnemyAgent)
	{
		if (this.Triggers != null && this.Effects != null && this.Triggers(selfAgent, EnemyAgent))
		{
			this.Effects(selfAgent);
		}
	}

	public ISkill AddTrigger(params Func<Agent, Agent, bool>[] triggers)
	{
		foreach (Func<Agent, Agent, bool> value in triggers)
		{
			Triggers += value;
		}
		return this;
	}
}
