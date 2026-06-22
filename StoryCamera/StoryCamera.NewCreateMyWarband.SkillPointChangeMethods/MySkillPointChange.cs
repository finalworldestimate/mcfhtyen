using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.KeyJudgment;
using StoryCamera.Utils;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods;

public class MySkillPointChange : SkillPointChangeBase
{
	public override SkillPointFilter MySkillPointFilter { get; set; }

	public override InputKeyJudgmentFilter MyInputKeyJudgmentFilter { get; set; }

	public MySkillPointChange(SkillPointFilter skillPointFilter, InputKeyJudgmentFilter inputKeyJudgmentFilter)
	{
		MySkillPointFilter = skillPointFilter;
		MyInputKeyJudgmentFilter = inputKeyJudgmentFilter;
	}

	public override void StartUp(MyWarbandUnitBase myWarbandUnitBase, SkillObject skillObject, bool CounterEffect = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		MBCharacterSkills skills = (MBCharacterSkills)Invoke.GetFieldNotPublicPro(myWarbandUnitBase.CharacterObject, "CharacterSkills");
		MyInputKeyJudgmentFilter.DoFilter(skills, myWarbandUnitBase, skillObject, MySkillPointFilter, CounterEffect);
	}
}
