using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using BaseOverhaul.GameData;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;

internal class BuildingMaterialDropSystemComponet : DropSystemComponent
{
	private static Random ran2 = new Random(GetRandomSeed());

	private int BuildingMaterialCount { get; set; }

	public BuildingMaterialDropSystemComponet(int count)
		: base(count)
	{
		BuildingMaterialCount = count;
	}

	private static int GetRandomSeed()
	{
		byte[] array = new byte[4];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		return BitConverter.ToInt32(array, 0);
	}

	public override DropSystemComponent Run(float victoryTimes)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		TextObject val = new TextObject("{=strMistyForest003}You get ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strMistyForest004}aggregated rock.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strMistyForest005}Ingredient.", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strMistyForest006}wood.", (Dictionary<string, object>)null);
		switch (ran2.Next(0, 3))
		{
		case 0:
			GameResourcesData.instance.PlayerRock += (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f));
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f)) + ((object)val2).ToString(), Colors.Green));
			break;
		case 1:
			GameResourcesData.instance.PlayerFood += (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f));
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f)) + ((object)val3).ToString(), Colors.Green));
			break;
		case 2:
			GameResourcesData.instance.PlayerTree += (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f));
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + (int)((float)BuildingMaterialCount * (1f + victoryTimes * 0.05f)) + ((object)val4).ToString(), Colors.Green));
			break;
		}
		return this;
	}
}
