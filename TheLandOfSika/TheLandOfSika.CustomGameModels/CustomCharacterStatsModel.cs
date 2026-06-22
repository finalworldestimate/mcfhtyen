using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TheLandOfSika.CustomGameModels;

internal class CustomCharacterStatsModel : DefaultCharacterStatsModel
{
	public override ExplainedNumber MaxHitpoints(CharacterObject character, bool includeDescriptions = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		ExplainedNumber result = ((DefaultCharacterStatsModel)this).MaxHitpoints(character, false);
		if (character.HeroObject != null)
		{
			float num = ((BasicCharacterObject)character).Level * 7;
			((ExplainedNumber)(ref result)).Add(num, new TextObject("{=strTheLandOfSikaOhtersText1001}Hero Healthy", (Dictionary<string, object>)null), (TextObject)null);
		}
		return result;
	}
}
