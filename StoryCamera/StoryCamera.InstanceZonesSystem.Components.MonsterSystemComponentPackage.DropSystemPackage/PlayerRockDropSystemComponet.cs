using System.Collections.Generic;
using BaseOverhaul.GameData;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;

internal class PlayerRockDropSystemComponet : DropSystemComponent
{
	private int BuildingMaterialCount { get; set; }

	public PlayerRockDropSystemComponet(int count)
		: base(count)
	{
		BuildingMaterialCount = count;
	}

	public override DropSystemComponent Run(float victoryTimes)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		TextObject val = new TextObject("{=strMistyForest003}You get ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strMistyForest004}aggregated rock.", (Dictionary<string, object>)null);
		GameResourcesData.instance.PlayerRock += (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f));
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f)) + ((object)val2).ToString(), Colors.Green));
		return this;
	}
}
