using System;
using System.Collections.Generic;
using System.Reflection;
using StoryCamera.Attributes;

namespace StoryCamera.ClearFields;

internal class ClearFieldsT
{
	public List<Type> Types { get; } = new List<Type>();

	public ClearFieldsT(params Type[] types)
	{
		foreach (Type item in types)
		{
			if (!Types.Contains(item))
			{
				Types.Add(item);
			}
		}
	}

	public void AutoClear()
	{
		foreach (Type type in Types)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				foreach (Clear customAttribute in fieldInfo.GetCustomAttributes<Clear>())
				{
					fieldInfo.SetValue(null, Activator.CreateInstance(fieldInfo.GetValue(null).GetType()));
				}
			}
			PropertyInfo[] array2 = properties;
			foreach (PropertyInfo propertyInfo in array2)
			{
				foreach (Clear customAttribute2 in propertyInfo.GetCustomAttributes<Clear>())
				{
					propertyInfo.SetValue(null, Activator.CreateInstance(propertyInfo.GetValue(null).GetType()));
				}
			}
		}
	}

	public void Add(params Type[] types)
	{
		foreach (Type item in types)
		{
			if (!Types.Contains(item))
			{
				Types.Add(item);
			}
		}
	}

	public void Remove(params Type[] types)
	{
		foreach (Type item in types)
		{
			Types.Remove(item);
		}
	}
}
