using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.CampaignSystem;

namespace StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;

internal static class Extends
{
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

	public static void Enable(this Func<Hero, Hero> Func, ref Hero _hero, Func<Hero, Hero> FuncDefault = null)
	{
		if (Func != null)
		{
			_hero = Func(_hero);
		}
		else if (FuncDefault != null)
		{
			_hero = FuncDefault(_hero);
		}
	}

	public static T2 ReflectionAttribute<T, T2>(this T obj, string varName, T2 newVar)
	{
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null || property.SetMethod == null)
		{
			property = type.BaseType.GetProperty(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		property.SetValue(obj, newVar);
		return (T2)property.GetValue(obj);
	}

	public static T2 ReflectionAttribute<T, T2>(this T obj, string varName)
	{
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null || property.SetMethod == null)
		{
			property = type.BaseType.GetProperty(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		return (T2)property.GetValue(obj);
	}
}
