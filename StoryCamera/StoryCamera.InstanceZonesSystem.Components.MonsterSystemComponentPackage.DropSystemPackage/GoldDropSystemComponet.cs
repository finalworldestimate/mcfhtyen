using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;

internal class GoldDropSystemComponet : DropSystemComponent
{
	private int Gold { get; set; }

	public GoldDropSystemComponet(int count)
		: base(count)
	{
		Gold = count;
	}

	public override DropSystemComponent Run(float victoryTimes)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		TextObject val = new TextObject("{=strMistyForest003}You get ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM063} denar.", (Dictionary<string, object>)null);
		Hero mainHero = Hero.MainHero;
		mainHero.Gold += (int)((float)Gold * (1f + victoryTimes * 0.05f));
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + (int)((float)Gold * (1f + victoryTimes * 0.05f)) + ((object)val2).ToString(), Colors.Green));
		return this;
	}
}
