using System;
using System.Collections.Generic;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SkillPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

internal class InstanceZonesMonster : IFInstanceZonesMonster
{
	public OnAgentHealthChangedDelegate OnAgentHealthChanged { get; set; }

	public OnMountHealthChangedDelegate OnMountHealthChanged { get; set; }

	public Agent SelfAgent { get; set; }

	public Agent EnemyAgent { get; set; }

	public string CharacterObjectId { get; private set; }

	public SpawnPoint SpawnPointCurrent { get; private set; }

	public float[] StatValues { get; private set; } = new float[87];

	public List<ISkill> Skills { get; set; }

	public bool IsDiscoverEnemy { get; set; } = false;

	private DropSystem MonsterDropSystems { get; set; } = new DropSystem();

	public float Range { get; private set; } = 1f;

	private InstanceZonesMonster()
	{
	}

	public InstanceZonesMonster(string characterObjectId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		CharacterObjectId = characterObjectId;
		OnAgentHealthChangedDelegate[] array = new OnAgentHealthChangedDelegate[1];
		array[0] = Die;
		AddOnAgentHealthChanged((OnAgentHealthChangedDelegate[])(object)array);
	}

	public InstanceZonesMonster(string characterObjectId, SpawnPoint spawnPointCurrent, float[] StatValues, params ISkill[] skills)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		CharacterObjectId = characterObjectId;
		SpawnPointCurrent = spawnPointCurrent;
		this.StatValues = StatValues;
		foreach (ISkill item in skills)
		{
			Skills.Add(item);
		}
		OnAgentHealthChangedDelegate[] array = new OnAgentHealthChangedDelegate[1];
		array[0] = Die;
		AddOnAgentHealthChanged((OnAgentHealthChangedDelegate[])(object)array);
	}

	public InstanceZonesMonster AddMonsterDropSystems(params DropSystemComponent[] dropSystemComponents)
	{
		foreach (DropSystemComponent components in dropSystemComponents)
		{
			MonsterDropSystems.AddDropSystemComponent(components);
		}
		return this;
	}

	public InstanceZonesMonster SetSpawnPointCurrent(SpawnPoint spawnPointCurrent)
	{
		SpawnPointCurrent = spawnPointCurrent;
		return this;
	}

	public InstanceZonesMonster SetStatValues(float[] StatValues)
	{
		this.StatValues = StatValues;
		return this;
	}

	public InstanceZonesMonster AddSkills(params ISkill[] skills)
	{
		foreach (ISkill item in skills)
		{
			Skills.Add(item);
		}
		return this;
	}

	public InstanceZonesMonster AddOnAgentHealthChanged(params OnAgentHealthChangedDelegate[] onAgentHealthChangeds)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		foreach (OnAgentHealthChangedDelegate b in onAgentHealthChangeds)
		{
			OnAgentHealthChanged = (OnAgentHealthChangedDelegate)Delegate.Combine((Delegate)(object)OnAgentHealthChanged, (Delegate)(object)b);
		}
		return this;
	}

	public InstanceZonesMonster AddOnMountHealthChanged(params OnMountHealthChangedDelegate[] onMountHealthChangeds)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		foreach (OnMountHealthChangedDelegate b in onMountHealthChangeds)
		{
			OnMountHealthChanged = (OnMountHealthChangedDelegate)Delegate.Combine((Delegate)(object)OnMountHealthChanged, (Delegate)(object)b);
		}
		return this;
	}

	public InstanceZonesMonster SetRange(float range)
	{
		Range = range;
		return this;
	}

	public void Die(Agent agent, float oldHealth, float newHealth)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (agent.Health < 1f)
		{
			if (agent.GetComponent<BossMonsterComponent>() == null)
			{
				SpawnPointCurrent.MonsterDie();
			}
			TextObject val = new TextObject("{=strMistyForest015}You Killed ", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + agent.Name, Colors.Green));
			MonsterDropSystems.Run(SpawnPointCurrent.VictoryTimes);
			MonsterComponent component = agent.GetComponent<MonsterComponent>();
			if (component != null)
			{
				component.InstanceZonesMonster.IsDiscoverEnemy = false;
			}
		}
	}

	public void GetEnemyAgent(Agent agent)
	{
		if (EnemyAgent == null || EnemyAgent != agent)
		{
			EnemyAgent = agent;
		}
	}
}
