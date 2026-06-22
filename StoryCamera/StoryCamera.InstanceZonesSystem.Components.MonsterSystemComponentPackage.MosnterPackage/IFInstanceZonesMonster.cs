using System.Collections.Generic;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SkillPackage;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

internal interface IFInstanceZonesMonster
{
	OnAgentHealthChangedDelegate OnAgentHealthChanged { get; set; }

	OnMountHealthChangedDelegate OnMountHealthChanged { get; set; }

	Agent SelfAgent { get; set; }

	Agent EnemyAgent { get; set; }

	string CharacterObjectId { get; }

	List<ISkill> Skills { get; set; }

	bool IsDiscoverEnemy { get; set; }

	void Die(Agent agent, float oldHealth, float newHealth);
}
