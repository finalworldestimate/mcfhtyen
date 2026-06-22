using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.NewRandomEvents.Tool;
using TaleWorlds.Core;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage.MosterProBabitityHandlePackage;

internal class MonsterProBabilityHandle : IMonsterProBabilityHandle
{
	private static Random ran2 = new Random(GetRandomSeed());

	public InstanceZonesMonster Handle(MonsterProbabilityQueue monsterProbabilityQueue, SpawnPoint spawnPoint)
	{
		if (monsterProbabilityQueue != null)
		{
			if (monsterProbabilityQueue.Current.SwitchingConditions != null && monsterProbabilityQueue.Current.SwitchingConditions(spawnPoint))
			{
				if (monsterProbabilityQueue.Current.SwitchingEffect != null)
				{
					monsterProbabilityQueue.Current.SwitchingEffect(monsterProbabilityQueue, spawnPoint);
				}
				return Handle(monsterProbabilityQueue, spawnPoint);
			}
			(Dictionary<InstanceZonesMonster, double>, Dictionary<InstanceZonesMonster, InstanceZonesMonster>, double) tuple = Pretreatment(monsterProbabilityQueue.Current.MonsterProbabilityDictionary);
			return DataReturn(tuple);
		}
		(Dictionary<InstanceZonesMonster, double>, Dictionary<InstanceZonesMonster, InstanceZonesMonster>, double) tuple2 = Pretreatment(monsterProbabilityQueue.Current.MonsterProbabilityDictionary);
		return DataReturn(tuple2);
	}

	private static int GetRandomSeed()
	{
		byte[] array = new byte[4];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		return BitConverter.ToInt32(array, 0);
	}

	public (Dictionary<T, double>, Dictionary<T, T>, double) Pretreatment<T>(Dictionary<T, double> keyValuePairs2)
	{
		Dictionary<T, double> source = new Dictionary<T, double>(keyValuePairs2);
		source = source.OrderByDescending((KeyValuePair<T, double> p) => p.Value).ToDictionary((KeyValuePair<T, double> p) => p.Key, (KeyValuePair<T, double> o) => o.Value);
		List<T> list = new List<T>();
		foreach (KeyValuePair<T, double> item2 in source)
		{
			if (item2.Value <= 0.0)
			{
				list.Add(item2.Key);
			}
		}
		foreach (T item3 in list)
		{
			source.Remove(item3);
		}
		double num = 0.0;
		foreach (KeyValuePair<T, double> item4 in source)
		{
			num += item4.Value;
		}
		if (num != 1.0)
		{
			source.ADD(default(T), 1.0 - num);
		}
		double num2 = 0.0;
		foreach (KeyValuePair<T, double> item5 in source)
		{
			num2 += item5.Value;
		}
		num2 /= (double)source.Count;
		(Dictionary<T, double>, Dictionary<T, T>) tuple = MeanNormalization(num2, source);
		double item = num2 * 100.0 + 1.0;
		return (tuple.Item1, tuple.Item2, item);
	}

	public (Dictionary<T, double>, Dictionary<T, T>) MeanNormalization<T>(double Count3, Dictionary<T, double> newkeyValuePairs)
	{
		Dictionary<T, double> dictionary = new Dictionary<T, double>(newkeyValuePairs);
		Dictionary<T, double> dictionary2 = new Dictionary<T, double>(newkeyValuePairs);
		Dictionary<T, T> dictionary3 = new Dictionary<T, T>();
		Dictionary<T, double> dictionary4 = new Dictionary<T, double>(newkeyValuePairs);
		bool flag = false;
		do
		{
			foreach (KeyValuePair<T, double> item in dictionary)
			{
				if (!dictionary4[item.Key].Comparison(Count3) && dictionary4[item.Key] < Count3)
				{
					foreach (KeyValuePair<T, double> item2 in dictionary)
					{
						if (!dictionary4[item.Key].Comparison(Count3) && dictionary4[item2.Key] > Count3)
						{
							double num = Count3 - dictionary2[item.Key];
							dictionary4[item.Key] += num;
							dictionary4[item2.Key] -= num;
							dictionary2[item2.Key] -= num;
							dictionary3.ADD(item.Key, item2.Key);
							flag = true;
							break;
						}
					}
				}
				else
				{
					flag = false;
				}
				if (item.Key.Equals(dictionary.Last().Key))
				{
					break;
				}
			}
		}
		while (flag);
		return Supplement((dictionary2, dictionary3));
	}

	public (Dictionary<T, double>, Dictionary<T, T>) Supplement<T>((Dictionary<T, double>, Dictionary<T, T>) value)
	{
		Dictionary<T, double> dictionary = new Dictionary<T, double>(value.Item1);
		Dictionary<T, double> item = new Dictionary<T, double>(value.Item1);
		Dictionary<T, T> dictionary2 = new Dictionary<T, T>(value.Item2);
		foreach (KeyValuePair<T, double> item2 in dictionary)
		{
			if (!dictionary2.ContainsKey(item2.Key))
			{
				dictionary2.ADD(item2.Key, item2.Key);
			}
		}
		return (item, dictionary2);
	}

	public T DataReturn<T>((Dictionary<T, double>, Dictionary<T, T>, double) tuple)
	{
		int num = ran2.Next(0, (int)tuple.Item3);
		T randomElementInefficiently = Extensions.GetRandomElementInefficiently<T>((IEnumerable<T>)tuple.Item1.Keys);
		double num2 = (float)num / 100f;
		return (tuple.Item1[randomElementInefficiently] > num2) ? randomElementInefficiently : tuple.Item2[randomElementInefficiently];
	}
}
