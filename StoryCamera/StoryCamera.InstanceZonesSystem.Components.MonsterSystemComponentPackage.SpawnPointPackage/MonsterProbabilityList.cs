using System;
using System.Collections.Generic;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage;

internal class MonsterProbabilityList
{
	public Func<SpawnPoint, bool> SwitchingConditions;

	public Action<MonsterProbabilityQueue, SpawnPoint> SwitchingEffect;

	public Dictionary<InstanceZonesMonster, double> MonsterProbabilityDictionary { get; private set; } = new Dictionary<InstanceZonesMonster, double>();

	public MonsterProbabilityList()
	{
	}

	public MonsterProbabilityList((InstanceZonesMonster, double) monsterProbabilitys, Func<SpawnPoint, bool> switchingConditions, Action<MonsterProbabilityQueue, SpawnPoint> switchingEffect)
	{
		MonsterProbabilityDictionary.Add(monsterProbabilitys.Item1, monsterProbabilitys.Item2);
		SwitchingConditions = (Func<SpawnPoint, bool>)Delegate.Combine(SwitchingConditions, switchingConditions);
		SwitchingEffect = (Action<MonsterProbabilityQueue, SpawnPoint>)Delegate.Combine(SwitchingEffect, switchingEffect);
	}

	public MonsterProbabilityList(params (InstanceZonesMonster, double)[] monsterProbabilitys)
	{
		for (int i = 0; i < monsterProbabilitys.Length; i++)
		{
			(InstanceZonesMonster, double) tuple = monsterProbabilitys[i];
			MonsterProbabilityDictionary.Add(tuple.Item1, tuple.Item2);
		}
	}

	public MonsterProbabilityList Add(params (InstanceZonesMonster, double)[] monsterProbabilitys)
	{
		for (int i = 0; i < monsterProbabilitys.Length; i++)
		{
			(InstanceZonesMonster, double) tuple = monsterProbabilitys[i];
			if (!MonsterProbabilityDictionary.ContainsKey(tuple.Item1))
			{
				MonsterProbabilityDictionary.Add(tuple.Item1, tuple.Item2);
			}
			else
			{
				MonsterProbabilityDictionary[tuple.Item1] = tuple.Item2;
			}
		}
		return this;
	}

	public MonsterProbabilityList AddSwitchingConditions(params Func<SpawnPoint, bool>[] switchingConditions)
	{
		foreach (Func<SpawnPoint, bool> b in switchingConditions)
		{
			SwitchingConditions = (Func<SpawnPoint, bool>)Delegate.Combine(SwitchingConditions, b);
		}
		return this;
	}

	public MonsterProbabilityList AddSwitchingEffect(params Action<MonsterProbabilityQueue, SpawnPoint>[] switchingEffects)
	{
		foreach (Action<MonsterProbabilityQueue, SpawnPoint> b in switchingEffects)
		{
			SwitchingEffect = (Action<MonsterProbabilityQueue, SpawnPoint>)Delegate.Combine(SwitchingEffect, b);
		}
		return this;
	}

	public MonsterProbabilityList Update(params (InstanceZonesMonster, double)[] monsterProbabilitys)
	{
		for (int i = 0; i < monsterProbabilitys.Length; i++)
		{
			(InstanceZonesMonster, double) tuple = monsterProbabilitys[i];
			if (MonsterProbabilityDictionary.ContainsKey(tuple.Item1))
			{
				MonsterProbabilityDictionary[tuple.Item1] = tuple.Item2;
			}
		}
		return this;
	}

	public MonsterProbabilityList Delete(params InstanceZonesMonster[] monsters)
	{
		foreach (InstanceZonesMonster key in monsters)
		{
			if (MonsterProbabilityDictionary.ContainsKey(key))
			{
				MonsterProbabilityDictionary.Remove(key);
			}
		}
		return this;
	}
}
