using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;

public class SingleSkillPointCap : SkillsChangeRestrictionsBase
{
	public override int Changelevel { get; set; }

	public override MBCharacterSkills Skills { get; set; }

	public override SkillObject SkillObject { get; set; }

	public override int RestrictedNode { get; set; }

	public override MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public SingleSkillPointCap(int restrictedNode)
	{
		RestrictedNode = restrictedNode;
	}

	public override bool DoFilter(MBCharacterSkills skills, SkillObject skillObject, int changelevel, bool CounterEffect = false, MyWarbandUnitBase myWarbandUnitBase = null)
	{
		Skills = skills;
		SkillObject = skillObject;
		Changelevel = changelevel;
		if (!CounterEffect)
		{
			int num = ((PropertyOwner<SkillObject>)(object)Skills.Skills).GetPropertyValue(skillObject) + Changelevel;
			if (num > RestrictedNode)
			{
				return false;
			}
		}
		return true;
	}
}
