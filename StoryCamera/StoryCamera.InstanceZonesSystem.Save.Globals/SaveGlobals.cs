using System.Collections.Generic;
using StoryCamera.Attributes;
using StoryCamera.InstanceZonesSystem.Realization;
using TaleWorlds.SaveSystem;

namespace StoryCamera.InstanceZonesSystem.Save.Globals;

internal static class SaveGlobals
{
	[SaveableField(1)]
	[Clear]
	public static Dictionary<string, SaveFunction> saveFunctions = new Dictionary<string, SaveFunction>();

	[Clear]
	public static List<InstanceZones> SaveDatas { get; set; } = new List<InstanceZones>();
}
