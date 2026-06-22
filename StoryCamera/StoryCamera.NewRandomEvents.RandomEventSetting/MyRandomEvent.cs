using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.NewRandomEvents.Globals;
using StoryCamera.NewRandomEvents.SaveSystem;
using StoryCamera.NewRandomEvents.Tool;
using TaleWorlds.Core;

namespace StoryCamera.NewRandomEvents.RandomEventSetting;

public class MyRandomEvent : RandomEventBase
{
	private static Random ran2 = new Random(GetRandomSeed());

	public override string Id { get; set; } = "";

	public override bool IsPermittedOperation { get; set; } = false;

	public override List<RandomEventBase> RandomEvent { get; } = new List<RandomEventBase>();

	public override int Count { get; set; } = 0;

	public override bool IsPermanent { get; set; } = false;

	public override float Weight { get; set; } = 0f;

	public override Action OperationEvent { get; set; } = null;

	public override Action NotSatisfiedEvent { get; set; } = null;

	public override bool IsNoRandom { get; }

	public override int IntervalTime { get; set; } = 0;

	public override int IntervalTimeCount { get; set; } = 0;

	private SaveFunction RandomEventSaveFunction { get; set; }

	public override int Count2 { get; set; } = 0;

	public override Func<bool> ConditionalJudgment { get; set; } = null;

	public override (int minimum, int maximum) IntervalRange { get; set; } = (minimum: 0, maximum: 0);

	public override float FluctuationValue { get; set; } = 0f;

	public override void Extract()
	{
		if (RandomEvent.Count <= 0)
		{
			return;
		}
		foreach (RandomEventBase item in RandomEvent)
		{
			item.Run();
		}
		RandomEventBase randomEventBase = null;
		Dictionary<RandomEventBase, double> dictionary = new Dictionary<RandomEventBase, double>();
		for (int i = 0; i < RandomEvent.Count; i++)
		{
			if ((!RandomEvent[i].IsNoRandom && RandomEvent[i].ConditionalJudgment == null) || (RandomEvent[i].ConditionalJudgment() && RandomEvent[i].IntervalTime == RandomEvent[i].IntervalTimeCount))
			{
				dictionary.Add(RandomEvent[i], RandomEvent[i].Weight);
				RandomEvent[i].IntervalTime = 0;
				RandomEvent[i].IntervalTimeCount = 0;
			}
		}
		if (dictionary.Count != 0)
		{
			(Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>, double) tuple = Pretreatment(dictionary);
			randomEventBase = DataReturn(tuple);
			if (randomEventBase != null && randomEventBase.OperationEvent != null)
			{
				randomEventBase.OperationEvent();
				randomEventBase.Weight += randomEventBase.FluctuationValue;
				randomEventBase.Count++;
				Count++;
				if (OperationEvent != null)
				{
					OperationEvent();
					Weight += FluctuationValue;
				}
			}
		}
		RandomEventSaveFunction.Save(this);
	}

	public override RandomEventBase Add(params RandomEventBase[] randomEvent)
	{
		RandomEvent.AddRange(randomEvent.ToList());
		return this;
	}

	public override void Run()
	{
		(int, int) intervalRange = IntervalRange;
		if ((intervalRange.Item1 != 0 || intervalRange.Item2 != 0) && IntervalTime == 0)
		{
			IntervalTime = ran2.Next(IntervalRange.minimum, IntervalRange.maximum + 1);
		}
		if (IntervalTime == IntervalTimeCount)
		{
			bool flag = (IsPermittedOperation && ConditionalJudgment == null) || (ConditionalJudgment() && (Count < Count2 || IsPermanent));
			if (ConditionalJudgment != null && !ConditionalJudgment())
			{
				if (NotSatisfiedEvent != null)
				{
					NotSatisfiedEvent();
				}
				return;
			}
			if (!IsNoRandom && flag)
			{
				Extract();
			}
			else if (flag && OperationEvent != null)
			{
				OperationEvent();
				Weight += FluctuationValue;
				Count++;
			}
		}
		else
		{
			IntervalTimeCount++;
		}
		RandomEventSaveFunction.Save(this);
	}

	private static int GetRandomSeed()
	{
		byte[] array = new byte[4];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		return BitConverter.ToInt32(array, 0);
	}

	public MyRandomEvent(string id, bool isPermittedOperation, int count, bool isPermanent, float weight, Func<bool> conditionalJudgment, Action operationEvent, bool isNoRandom = false, Action notSatisfiedEvent = null, (int, int) intervalRange = default((int, int)), float fluctuationValue = 0f)
	{
		Id = id;
		OperationEvent = operationEvent;
		ConditionalJudgment = conditionalJudgment;
		NotSatisfiedEvent = notSatisfiedEvent;
		Count2 = count;
		IsPermanent = isPermanent;
		IsPermittedOperation = isPermittedOperation;
		Weight = weight;
		IsNoRandom = isNoRandom;
		RandomEventSaveFunction = new SaveFunction(this);
		if (intervalRange.CompareTo(default((int, int))) != 0)
		{
			IntervalRange = intervalRange;
		}
		else
		{
			IntervalRange = (minimum: 0, maximum: 0);
		}
		FluctuationValue = fluctuationValue;
		SaveGlobals.MyRandomEventBase.Add(this);
	}

	public (Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>, double) Pretreatment(Dictionary<RandomEventBase, double> keyValuePairs2)
	{
		Dictionary<RandomEventBase, double> source = new Dictionary<RandomEventBase, double>(keyValuePairs2);
		source = source.OrderByDescending((KeyValuePair<RandomEventBase, double> p) => p.Value).ToDictionary((KeyValuePair<RandomEventBase, double> p) => p.Key, (KeyValuePair<RandomEventBase, double> o) => o.Value);
		List<RandomEventBase> list = new List<RandomEventBase>();
		foreach (KeyValuePair<RandomEventBase, double> item2 in source)
		{
			if (item2.Value <= 0.0)
			{
				list.Add(item2.Key);
			}
		}
		foreach (RandomEventBase item3 in list)
		{
			source.Remove(item3);
		}
		double num = 0.0;
		foreach (KeyValuePair<RandomEventBase, double> item4 in source)
		{
			num += item4.Value;
		}
		if (num != 1.0)
		{
			source.ADD(new MyRandomEvent("zw", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null), 1.0 - num);
		}
		double num2 = 0.0;
		foreach (KeyValuePair<RandomEventBase, double> item5 in source)
		{
			num2 += item5.Value;
		}
		num2 /= (double)source.Count;
		(Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>) tuple = MeanNormalization(num2, source);
		double item = num2 * 100.0 + 1.0;
		return (tuple.Item1, tuple.Item2, item);
	}

	public (Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>) MeanNormalization(double Count3, Dictionary<RandomEventBase, double> newkeyValuePairs)
	{
		Dictionary<RandomEventBase, double> dictionary = new Dictionary<RandomEventBase, double>(newkeyValuePairs);
		Dictionary<RandomEventBase, double> dictionary2 = new Dictionary<RandomEventBase, double>(newkeyValuePairs);
		Dictionary<RandomEventBase, RandomEventBase> dictionary3 = new Dictionary<RandomEventBase, RandomEventBase>();
		Dictionary<RandomEventBase, double> dictionary4 = new Dictionary<RandomEventBase, double>(newkeyValuePairs);
		bool flag = false;
		do
		{
			foreach (KeyValuePair<RandomEventBase, double> item in dictionary)
			{
				if (!dictionary4[item.Key].Comparison(Count3) && dictionary4[item.Key] < Count3)
				{
					foreach (KeyValuePair<RandomEventBase, double> item2 in dictionary)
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
				if (item.Key == dictionary.Last().Key)
				{
					break;
				}
			}
		}
		while (flag);
		return Supplement((dictionary2, dictionary3));
	}

	public (Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>) Supplement((Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>) value)
	{
		Dictionary<RandomEventBase, double> dictionary = new Dictionary<RandomEventBase, double>(value.Item1);
		Dictionary<RandomEventBase, double> item = new Dictionary<RandomEventBase, double>(value.Item1);
		Dictionary<RandomEventBase, RandomEventBase> dictionary2 = new Dictionary<RandomEventBase, RandomEventBase>(value.Item2);
		foreach (KeyValuePair<RandomEventBase, double> item2 in dictionary)
		{
			if (!dictionary2.ContainsKey(item2.Key))
			{
				dictionary2.ADD(item2.Key, item2.Key);
			}
		}
		return (item, dictionary2);
	}

	public RandomEventBase DataReturn((Dictionary<RandomEventBase, double>, Dictionary<RandomEventBase, RandomEventBase>, double) tuple)
	{
		int num = ran2.Next(0, (int)tuple.Item3);
		RandomEventBase randomElementInefficiently = Extensions.GetRandomElementInefficiently<RandomEventBase>((IEnumerable<RandomEventBase>)tuple.Item1.Keys);
		double num2 = (float)num / 100f;
		return (tuple.Item1[randomElementInefficiently] > num2) ? randomElementInefficiently : tuple.Item2[randomElementInefficiently];
	}
}
