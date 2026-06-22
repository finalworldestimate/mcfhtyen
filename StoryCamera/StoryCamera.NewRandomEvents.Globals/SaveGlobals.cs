using System.Collections.Generic;
using StoryCamera.Attributes;
using StoryCamera.NewRandomEvents.RandomEventSetting;
using StoryCamera.NewRandomEvents.SaveSystem;
using TaleWorlds.SaveSystem;

namespace StoryCamera.NewRandomEvents.Globals;

internal static class SaveGlobals
{
	[SaveableField(1)]
	[Clear]
	public static Dictionary<string, SaveFunction> saveFunctions = new Dictionary<string, SaveFunction>();

	[Clear]
	public static List<RandomEventBase> MyRandomEventBase { get; set; } = new List<RandomEventBase>();
}
