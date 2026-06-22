using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;

public class SingleSkillPointMinimum : SkillsChangeRestrictionsBase
{
	public override int Changelevel { get; set; }

	public override MBCharacterSkills Skills { get; set; }

	public override SkillObject SkillObject { get; set; }

	public override int RestrictedNode { get; set; }

	public override MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public override bool DoFilter(MBCharacterSkills skills, SkillObject skillObject, int changelevel, bool CounterEffect = false, MyWarbandUnitBase myWarbandUnitBase = null)
	{
		Skills = skills;
		SkillObject = skillObject;
		Changelevel = changelevel;
		RestrictedNode = 0;
		if (CounterEffect && ((PropertyOwner<SkillObject>)(object)Skills.Skills).GetPropertyValue(skillObject) - Changelevel < RestrictedNode)
		{
			return false;
		}
		return true;
	}
}
