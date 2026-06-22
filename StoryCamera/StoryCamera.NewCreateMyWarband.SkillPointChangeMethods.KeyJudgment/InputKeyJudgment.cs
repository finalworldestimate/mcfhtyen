using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.AddSomeRestrictionsOnSkills;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;

namespace StoryCamera.NewCreateMyWarband.SkillPointChangeMethods.KeyJudgment;

public class InputKeyJudgment : KeyJudgmentBase
{
	public override int Changelevel { get; set; }

	public override MBCharacterSkills Skills { get; set; }

	public override SkillObject SkillObject { get; set; }

	public override InputKey MyInputKey { get; set; }

	public override SkillsChangeRestrictionsBase SkillsChangeRestrictions { get; set; }

	public override MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	public InputKeyJudgment(int changelevel, InputKey inputKey)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Changelevel = changelevel;
		MyInputKey = inputKey;
	}

	public override bool DoFilter(MBCharacterSkills skills, MyWarbandUnitBase myWarbandUnitBase, SkillObject skillObject, SkillsChangeRestrictionsBase skillsChangeRestrictions, bool CounterEffect = false)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Skills = skills;
		SkillObject = skillObject;
		MyWarbandUnitBase = myWarbandUnitBase;
		SkillsChangeRestrictions = skillsChangeRestrictions;
		if ((Input.IsKeyReleased(MyInputKey) || Input.IsKeyDown(MyInputKey)) && SkillsChangeRestrictions.DoFilter(Skills, SkillObject, Changelevel, CounterEffect, myWarbandUnitBase))
		{
			if (CounterEffect)
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(skillObject) - Changelevel);
			}
			else
			{
				((PropertyOwner<SkillObject>)(object)skills.Skills).SetPropertyValue(skillObject, ((BasicCharacterObject)MyWarbandUnitBase.CharacterObject).GetSkillValue(skillObject) + Changelevel);
			}
			return false;
		}
		return true;
	}
}
