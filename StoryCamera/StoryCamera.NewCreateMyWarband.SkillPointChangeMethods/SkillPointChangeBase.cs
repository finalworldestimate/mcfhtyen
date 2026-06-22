using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.KeyJudgment;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods;

public abstract class SkillPointChangeBase
{
	public abstract SkillPointFilter MySkillPointFilter { get; set; }

	public abstract InputKeyJudgmentFilter MyInputKeyJudgmentFilter { get; set; }

	public abstract void StartUp(MyWarbandUnitBase myWarbandUnitBase, SkillObject skillObject, bool CounterEffect = false);
}
