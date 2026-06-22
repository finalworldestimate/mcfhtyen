using System.Collections.Generic;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;

public class SkillPointFilter : SkillsChangeRestrictionsBase
{
	private List<SkillsChangeRestrictionsBase> skillPointFilters = new List<SkillsChangeRestrictionsBase>();

	public override int Changelevel { get; set; }

	public override MBCharacterSkills Skills { get; set; }

	public override SkillObject SkillObject { get; set; }

	public override MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public override int RestrictedNode { get; set; }

	public SkillPointFilter add(SkillsChangeRestrictionsBase skillsChangeRestrictionsBase)
	{
		skillPointFilters.Add(skillsChangeRestrictionsBase);
		return this;
	}

	public override bool DoFilter(MBCharacterSkills skills, SkillObject skillObject, int changelevel, bool CounterEffect = false, MyWarbandUnitBase myWarbandUnitBase = null)
	{
		Skills = skills;
		SkillObject = skillObject;
		Changelevel = changelevel;
		MyWarbandUnitBase = myWarbandUnitBase;
		foreach (SkillsChangeRestrictionsBase skillPointFilter in skillPointFilters)
		{
			if (!skillPointFilter.DoFilter(Skills, SkillObject, Changelevel, CounterEffect, MyWarbandUnitBase))
			{
				return false;
			}
		}
		return true;
	}
}
