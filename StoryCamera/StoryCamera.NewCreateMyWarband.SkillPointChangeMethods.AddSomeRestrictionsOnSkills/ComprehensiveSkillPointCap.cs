using System.Collections.Generic;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;

public class ComprehensiveSkillPointCap : SkillsChangeRestrictionsBase
{
	private List<SkillObject> defaultSkills = new List<SkillObject>();

	public override int Changelevel { get; set; }

	public override MBCharacterSkills Skills { get; set; }

	public override SkillObject SkillObject { get; set; }

	public override MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public override int RestrictedNode { get; set; }

	public int ComprehensiveLevel { get; set; }

	public ComprehensiveSkillPointCap(int restrictedNode)
	{
		RestrictedNode = restrictedNode;
		defaultSkills.Add(DefaultSkills.Crossbow);
		defaultSkills.Add(DefaultSkills.Bow);
		defaultSkills.Add(DefaultSkills.Throwing);
		defaultSkills.Add(DefaultSkills.OneHanded);
		defaultSkills.Add(DefaultSkills.TwoHanded);
		defaultSkills.Add(DefaultSkills.Polearm);
		defaultSkills.Add(DefaultSkills.Riding);
		defaultSkills.Add(DefaultSkills.Athletics);
	}

	public override bool DoFilter(MBCharacterSkills skills, SkillObject skillObject, int changelevel, bool CounterEffect = false, MyWarbandUnitBase myWarbandUnitBase = null)
	{
		Skills = skills;
		SkillObject = skillObject;
		Changelevel = changelevel;
		MyWarbandUnitBase = myWarbandUnitBase;
		foreach (SkillObject defaultSkill in defaultSkills)
		{
			ComprehensiveLevel += ((PropertyOwner<SkillObject>)(object)Skills.Skills).GetPropertyValue(defaultSkill);
		}
		if (!CounterEffect)
		{
			if (ComprehensiveLevel < RestrictedNode && MyWarbandUnitBase != null)
			{
				MyWarbandUnitBase.SkillPoints = RestrictedNode - ComprehensiveLevel - changelevel;
			}
			if (ComprehensiveLevel >= RestrictedNode)
			{
				ComprehensiveLevel = 0;
				return false;
			}
		}
		else if (((PropertyOwner<SkillObject>)(object)Skills.Skills).GetPropertyValue(skillObject) > 0 && MyWarbandUnitBase != null)
		{
			MyWarbandUnitBase.SkillPoints = RestrictedNode - ComprehensiveLevel + changelevel;
		}
		ComprehensiveLevel = 0;
		return true;
	}
}
