using System;
using System.Collections.Generic;
using StoryCamera.ComponentSystem.Base;
using StoryCamera.ComponentSystem.UnderlyingStructure;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage;

internal class MonsterSystemComponent : Component
{
	public List<SpawnPoint> SpawnPoints { get; private set; } = new List<SpawnPoint>();

	public event Action GameSuccess;

	public event Action GameOver;

	public MonsterSystemComponent()
	{
	}

	public MonsterSystemComponent(string componentId)
		: base(componentId)
	{
	}

	public MonsterSystemComponent(string componentId, int allowList)
		: base(componentId, allowList)
	{
	}

	public MonsterSystemComponent(string componentId, int allowList, RelayDeviceBase relayDeviceBase)
		: base(componentId, allowList, relayDeviceBase)
	{
	}

	public MonsterSystemComponent AddSpawnPoint(params SpawnPoint[] spawnPoints)
	{
		foreach (SpawnPoint item in spawnPoints)
		{
			SpawnPoints.Add(item);
		}
		return this;
	}

	public MonsterSystemComponent CreateSpawnPoint(int victoryTimes)
	{
		foreach (SpawnPoint spawnPoint in SpawnPoints)
		{
			spawnPoint.Spawn(victoryTimes);
		}
		return this;
	}

	public override ComponentBase Clear()
	{
		foreach (SpawnPoint spawnPoint in SpawnPoints)
		{
			spawnPoint.Reset();
		}
		return this;
	}
}
