using System;
using HarmonyLib;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SkillPackage;

[HarmonyPatch(typeof(Agent))]
internal class DamageReductionSkills : ISkill
{
	private MissionTimer missionTimer = new MissionTimer(0f);

	private MissionTimer missionTimer2 = new MissionTimer(0f);

	public bool isBlowChange = false;

	private static Blow blow2;

	public string Name { get; }

	public SkillType SkillType { get; } = SkillType.DamageReductionSkills;

	public float coolingTime { get; private set; } = 0f;

	public float duration { get; private set; } = 0f;

	private event Action<Agent, Blow> Effects;

	private event Func<Agent, Blow, bool> Triggers;

	private DamageReductionSkills()
	{
	}//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	//IL_002d: Expected O, but got Unknown
	//IL_0033: Unknown result type (might be due to invalid IL or missing references)
	//IL_003d: Expected O, but got Unknown


	public DamageReductionSkills(string name, Action<Agent, Blow> effect, Func<Agent, Blow, bool> trigger = null, float coolingTime = 0f, float duration = 0f)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		Name = name;
		Effects += effect;
		Triggers += trigger;
		this.coolingTime = coolingTime;
		missionTimer = new MissionTimer(coolingTime);
		missionTimer2 = new MissionTimer(duration);
	}

	public DamageReductionSkills AddEffect(params Action<Agent, Blow>[] effects)
	{
		foreach (Action<Agent, Blow> value in effects)
		{
			Effects += value;
		}
		return this;
	}

	public DamageReductionSkills SetCoolingTime(float coolingTime)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.coolingTime = coolingTime;
		missionTimer = new MissionTimer(coolingTime);
		return this;
	}

	public DamageReductionSkills SetDuration(float duration)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.duration = duration;
		missionTimer2 = new MissionTimer(duration);
		return this;
	}

	public void Run(Agent selfAgent, Agent EnemyAgent)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (isBlowChange && this.Triggers != null && this.Effects != null)
		{
			if (this.Triggers(selfAgent, blow2) && missionTimer.Check(true))
			{
				this.Effects(selfAgent, blow2);
				missionTimer2 = new MissionTimer(duration);
				isBlowChange = false;
			}
			if (!missionTimer2.Check(false))
			{
				this.Effects(selfAgent, blow2);
				isBlowChange = false;
			}
		}
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(Agent), "RegisterBlow")]
	public static bool Prefix(Agent __instance, ref Blow blow)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		MonsterComponent component = __instance.GetComponent<MonsterComponent>();
		if (component != null && component.InstanceZonesMonster.Skills != null)
		{
			foreach (ISkill skill in component.InstanceZonesMonster.Skills)
			{
				if (skill.SkillType == SkillType.DamageReductionSkills)
				{
					blow2 = blow;
					((DamageReductionSkills)skill).isBlowChange = true;
					((DamageReductionSkills)skill).Run(__instance, null);
				}
			}
		}
		return true;
	}

	public DamageReductionSkills AddTrigger(params Func<Agent, Blow, bool>[] triggers)
	{
		foreach (Func<Agent, Blow, bool> value in triggers)
		{
			Triggers += value;
		}
		return this;
	}
}
