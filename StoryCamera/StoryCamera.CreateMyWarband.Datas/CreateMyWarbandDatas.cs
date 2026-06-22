using System.Collections.Generic;
using StoryCamera.CreateMyWarband.Uitls;
using TaleWorlds.SaveSystem;

namespace StoryCamera.CreateMyWarband.Datas;

public static class CreateMyWarbandDatas
{
	[SaveableField(111)]
	public static Dictionary<string, CreateMyWarbandCharacterObject> createMyWarbandCharacterObject1 = new Dictionary<string, CreateMyWarbandCharacterObject>();

	public static void ADD<TKey, TValue>(this Dictionary<TKey, TValue> keyValuePairs, TKey key, TValue value)
	{
		if (!keyValuePairs.ContainsKey(key))
		{
			keyValuePairs.Add(key, value);
		}
		else
		{
			keyValuePairs[key] = value;
		}
	}
}
