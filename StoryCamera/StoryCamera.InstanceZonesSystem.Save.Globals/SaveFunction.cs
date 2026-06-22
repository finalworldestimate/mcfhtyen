using StoryCamera.InstanceZonesSystem.Realization;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using TaleWorlds.SaveSystem;

namespace StoryCamera.InstanceZonesSystem.Save.Globals;

internal class SaveFunction
{
	[SaveableProperty(1)]
	public int victoryTimes { get; set; } = 1;

	[SaveableProperty(2)]
	public string Id { get; set; } = "";

	public InstanceZones InstanceZones { get; set; } = null;

	public SaveFunction(InstanceZones instanceZones)
	{
		victoryTimes = instanceZones.victoryTimes;
		Id = instanceZones.ComponentizationId;
		InstanceZones = instanceZones;
	}

	public void Save(InstanceZones instanceZones)
	{
		victoryTimes = instanceZones.victoryTimes;
		Id = instanceZones.ComponentizationId;
		InstanceZones = instanceZones;
		SaveGlobals.saveFunctions.ADD(Id, this);
	}

	public void Save()
	{
		victoryTimes = InstanceZones.victoryTimes;
		Id = InstanceZones.ComponentizationId;
		SaveGlobals.saveFunctions.ADD(Id, this);
	}

	public void Extract(InstanceZones instanceZones)
	{
		instanceZones.SetVictoryTimes(victoryTimes);
		SaveGlobals.saveFunctions.ADD(instanceZones.ComponentizationId, this);
	}
}
