using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;

public abstract class SkillsChangeRestrictionsBase
{
	public abstract int Changelevel { get; set; }

	public abstract MBCharacterSkills Skills { get; set; }

	public abstract SkillObject SkillObject { get; set; }

	public abstract MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public abstract int RestrictedNode { get; set; }

	public abstract bool DoFilter(MBCharacterSkills skills, SkillObject skillObject, int changelevel, bool CounterEffect = false, MyWarbandUnitBase myWarbandUnitBase = null);
}
