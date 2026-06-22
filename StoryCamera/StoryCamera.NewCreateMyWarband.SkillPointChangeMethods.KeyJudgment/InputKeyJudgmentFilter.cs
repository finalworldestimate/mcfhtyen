using System.Collections.Generic;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.KeyJudgment;

public class InputKeyJudgmentFilter : KeyJudgmentBase
{
	private List<KeyJudgmentBase> KeyJudgmentFilters = new List<KeyJudgmentBase>();

	public override int Changelevel { get; set; }

	public override MBCharacterSkills Skills { get; set; }

	public override SkillObject SkillObject { get; set; }

	public override InputKey MyInputKey { get; set; }

	public override SkillsChangeRestrictionsBase SkillsChangeRestrictions { get; set; }

	public override MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public InputKeyJudgmentFilter add(KeyJudgmentBase keyJudgmentBase)
	{
		KeyJudgmentFilters.Add(keyJudgmentBase);
		return this;
	}

	public override bool DoFilter(MBCharacterSkills skills, MyWarbandUnitBase myWarbandUnitBase, SkillObject skillObject, SkillsChangeRestrictionsBase skillsChangeRestrictions, bool CounterEffect = false)
	{
		Skills = skills;
		SkillObject = skillObject;
		MyWarbandUnitBase = myWarbandUnitBase;
		SkillsChangeRestrictions = skillsChangeRestrictions;
		foreach (KeyJudgmentBase keyJudgmentFilter in KeyJudgmentFilters)
		{
			if (!keyJudgmentFilter.DoFilter(Skills, MyWarbandUnitBase, SkillObject, SkillsChangeRestrictions, CounterEffect))
			{
				return false;
			}
		}
		return true;
	}
}
