using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.KeyJudgment;

public abstract class KeyJudgmentBase
{
	public abstract int Changelevel { get; set; }

	public abstract MBCharacterSkills Skills { get; set; }

	public abstract SkillObject SkillObject { get; set; }

	public abstract InputKey MyInputKey { get; set; }

	public abstract SkillsChangeRestrictionsBase SkillsChangeRestrictions { get; set; }

	public abstract MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public abstract bool DoFilter(MBCharacterSkills skills, MyWarbandUnitBase myWarbandUnitBase, SkillObject skillObjec, SkillsChangeRestrictionsBase skillsChangeRestrictions, bool CounterEffect = false);
}
