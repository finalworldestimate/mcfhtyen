using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SkillPackage;

internal interface ISkill
{
	SkillType SkillType { get; }

	void Run(Agent selfAgent, Agent EnemyAgent);
}
