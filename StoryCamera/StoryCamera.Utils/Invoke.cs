using System;
using System.Reflection;

namespace StoryCamera.Utils;

public class Invoke
{
	public static object GetNotPublicPro(object instance, string varName)
	{
		Type type = instance.GetType();
		PropertyInfo property = type.GetProperty(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null)
		{
			property = type.BaseType.GetProperty(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		return property.GetValue(instance);
	}

	public static T GetNotPublicPro<T>(object instance, string varName)
	{
		Type type = instance.GetType();
		PropertyInfo property = type.GetProperty(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null)
		{
			property = type.BaseType.GetProperty(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		return (T)property.GetValue(instance);
	}

	public static object GetNotPublicPro(object instance, string varName, ref bool flag)
	{
		flag = true;
		if (instance != null)
		{
			Type type = instance.GetType();
			PropertyInfo property = type.GetProperty(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property == null)
			{
				property = type.BaseType.GetProperty(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (property == null)
			{
				flag = false;
			}
			return property.GetValue(instance);
		}
		flag = false;
		return null;
	}

	public static object SetNotPublicPro(object instance, string varName, object newVar)
	{
		Type type = instance.GetType();
		PropertyInfo property = type.GetProperty(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null || property.SetMethod == null)
		{
			property = type.BaseType.GetProperty(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		property.SetValue(instance, newVar);
		return property.GetValue(instance);
	}

	public static object SetFieldNotPublicPro(object instance, string varName, object newVar)
	{
		Type type = instance.GetType();
		FieldInfo field = type.GetField(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			field = type.BaseType.GetField(varName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		field.SetValue(instance, newVar);
		return field.GetValue(instance);
	}

	public static object GetFieldNotPublicPro(object instance, string varName)
	{
		if (instance == null)
		{
			return false;
		}
		Type type = instance.GetType();
		FieldInfo field = type.GetField(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			field = type.BaseType.GetField(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		if (field == null)
		{
			return false;
		}
		return field.GetValue(instance);
	}

	public static T GetFieldNotPublicPro<T>(object instance, string varName)
	{
		Type type = instance.GetType();
		FieldInfo field = type.GetField(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			field = type.BaseType.GetField(varName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		return (T)field.GetValue(instance);
	}

	public static PropertyInfo[] GetPublicAll(object instance)
	{
		Type type = instance.GetType();
		PropertyInfo[] properties = type.GetProperties();
		if (properties == null)
		{
			properties = type.BaseType.GetProperties();
		}
		return properties;
	}

	public static void InvokeNonPublicMethod(object instance, string methodName, params object[] param)
	{
		Type type = instance.GetType();
		MethodInfo method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
		if (method == null)
		{
			method = type.BaseType.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
		}
		method.Invoke(instance, param);
	}

	public static object InvokeNonPublicMethodWithReturn(object instance, string methodName, params object[] param)
	{
		Type type = instance.GetType();
		MethodInfo method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (method == null)
		{
			method = type.BaseType.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		try
		{
			return method.Invoke(instance, param);
		}
		catch (TargetInvocationException ex)
		{
			throw ex.InnerException;
		}
	}
}
