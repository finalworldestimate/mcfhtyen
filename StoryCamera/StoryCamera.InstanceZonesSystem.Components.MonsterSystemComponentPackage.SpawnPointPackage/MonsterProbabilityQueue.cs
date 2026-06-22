using System.Collections.Generic;
using System.Linq;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage;

internal class MonsterProbabilityQueue
{
	private Dictionary<int, MonsterProbabilityList> monsterProbabilityQueue = new Dictionary<int, MonsterProbabilityList>();

	public MonsterProbabilityList Current { get; private set; } = null;

	public int monsterProbabilityQueueCount { get; private set; } = 0;

	public int currentCount { get; private set; } = 0;

	public MonsterProbabilityQueue()
	{
	}

	public MonsterProbabilityQueue(params MonsterProbabilityList[] monsterProbabilityLists)
	{
		foreach (MonsterProbabilityList value in monsterProbabilityLists)
		{
			monsterProbabilityQueue.Add(monsterProbabilityQueueCount, value);
			monsterProbabilityQueueCount++;
		}
		currentCount = monsterProbabilityQueue.First().Key;
		Current = monsterProbabilityQueue.First().Value;
	}

	public MonsterProbabilityQueue Add(params MonsterProbabilityList[] monsterProbabilityLists)
	{
		foreach (MonsterProbabilityList value in monsterProbabilityLists)
		{
			monsterProbabilityQueue.Add(monsterProbabilityQueueCount, value);
			monsterProbabilityQueueCount++;
		}
		if (Current == null)
		{
			currentCount = monsterProbabilityQueue.First().Key;
			Current = monsterProbabilityQueue.First().Value;
		}
		return this;
	}

	public MonsterProbabilityQueue Update((int, MonsterProbabilityList) monsterProbabilityList)
	{
		if (monsterProbabilityQueue.ContainsKey(monsterProbabilityList.Item1))
		{
			monsterProbabilityQueue[monsterProbabilityList.Item1] = monsterProbabilityList.Item2;
		}
		return this;
	}

	public MonsterProbabilityQueue Reset()
	{
		currentCount = monsterProbabilityQueue.First().Key;
		Current = monsterProbabilityQueue.First().Value;
		return this;
	}

	public bool Next()
	{
		if (currentCount < monsterProbabilityQueue.Count)
		{
			currentCount++;
			Current = monsterProbabilityQueue[currentCount];
			return true;
		}
		return false;
	}

	public MonsterProbabilityQueue Delete(int count)
	{
		if (monsterProbabilityQueue.ContainsKey(count))
		{
			monsterProbabilityQueue.Remove(count);
			int key = monsterProbabilityQueue.Last().Key;
			for (int i = count; i < key; i++)
			{
				monsterProbabilityQueue.Add(i, monsterProbabilityQueue[i + 1]);
				monsterProbabilityQueue.Remove(i + 1);
			}
			monsterProbabilityQueueCount = monsterProbabilityQueue.Last().Key;
			Current = monsterProbabilityQueue[currentCount];
		}
		return this;
	}

	public MonsterProbabilityQueue Delete()
	{
		monsterProbabilityQueue.Remove(0);
		int key = monsterProbabilityQueue.Last().Key;
		for (int i = 0; i < key; i++)
		{
			monsterProbabilityQueue.Add(i, monsterProbabilityQueue[i + 1]);
			monsterProbabilityQueue.Remove(i + 1);
		}
		monsterProbabilityQueueCount = monsterProbabilityQueue.Last().Key;
		Current = monsterProbabilityQueue[currentCount];
		return this;
	}
}
