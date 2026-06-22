using System.Collections.Generic;
using StoryCamera.Attributes;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.SaveSystem;

namespace StoryCamera.NewCreateMyWarband.Globals;

internal static class GlobalsDatas
{
	[Clear]
	[SaveableField(1)]
	public static Dictionary<string, SaveCharacterObject> SaveCharacterObjects = new Dictionary<string, SaveCharacterObject>();

	[Clear]
	public static List<MyWarbandUnitBase> MyWarbandUnitBase { get; set; } = new List<MyWarbandUnitBase>();
}
