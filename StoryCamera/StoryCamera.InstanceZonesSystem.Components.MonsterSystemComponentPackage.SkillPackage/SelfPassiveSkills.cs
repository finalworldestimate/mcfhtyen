using System;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SkillPackage;

internal class SelfPassiveSkills : ISkill
{
	private MissionTimer missionTimer = new MissionTimer(0f);

	private MissionTimer missionTimer2 = new MissionTimer(0f);

	public SkillType SkillType { get; } = SkillType.SelfPassiveSkills;

	public float coolingTime { get; private set; } = 0f;

	public float duration { get; private set; } = 0f;

	private event Action<Agent> Effects;

	private event Func<Agent, Agent, bool> Triggers;

	public SelfPassiveSkills(Action<Agent> effect, Func<Agent, Agent, bool> trigger = null, float coolingTime = 0f, float duration = 0f)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		Effects += effect;
		Triggers += trigger;
		this.coolingTime = coolingTime;
		this.duration = duration;
		missionTimer = new MissionTimer(coolingTime);
		missionTimer2 = new MissionTimer(duration);
	}

	public SelfPassiveSkills SetCoolingTime(float coolingTime)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.coolingTime = coolingTime;
		missionTimer = new MissionTimer(coolingTime);
		return this;
	}

	public SelfPassiveSkills SetDuration(float duration)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.duration = duration;
		missionTimer2 = new MissionTimer(duration);
		return this;
	}

	public SelfPassiveSkills AddEffect(params Action<Agent>[] effects)
	{
		foreach (Action<Agent> value in effects)
		{
			Effects += value;
		}
		return this;
	}

	public void Run(Agent selfAgent, Agent EnemyAgent)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (this.Triggers != null && this.Effects != null)
		{
			if (this.Triggers(selfAgent, EnemyAgent) && missionTimer.Check(true))
			{
				this.Effects(selfAgent);
				missionTimer2 = new MissionTimer(duration);
			}
			if (!missionTimer2.Check(false))
			{
				this.Effects(selfAgent);
			}
		}
	}

	public SelfPassiveSkills AddTrigger(params Func<Agent, Agent, bool>[] triggers)
	{
		foreach (Func<Agent, Agent, bool> value in triggers)
		{
			Triggers += value;
		}
		return this;
	}
}
