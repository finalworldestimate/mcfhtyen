using System.Reflection;

namespace BaseOverhaul;

public class ReflectUtils
{
	public static BindingFlags GetBindingFlags()
	{
		return BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
	}

	public static T ReflectField<T>(string key, object instance)
	{
		T result = default(T);
		FieldInfo field = instance.GetType().GetField(key, GetBindingFlags());
		if (null != field && field.GetValue(instance) != null)
		{
			return (T)field.GetValue(instance);
		}
		return result;
	}

	public static void ReflectFieldAndSetValue<T>(string key, object instance, T value)
	{
		FieldInfo field = instance.GetType().GetField(key, GetBindingFlags());
		if (null != field && field.GetValue(instance) != null)
		{
			field.SetValue(instance, value);
		}
	}

	public static object ReflectPropertyAndSetValue(string key, object value, object instance)
	{
		object result = null;
		PropertyInfo property = instance.GetType().GetProperty(key, GetBindingFlags());
		if (null != property)
		{
			property.SetValue(instance, value);
		}
		return result;
	}

	public static T ReflectProperty<T>(string key, object instance)
	{
		T result = default(T);
		PropertyInfo property = instance.GetType().GetProperty(key, GetBindingFlags());
		if (null != property)
		{
			return (T)property.GetValue(instance);
		}
		return result;
	}

	public static void ReflectMethodAndInvoke(string mothodName, object instance, object[] paramObjects)
	{
		MethodInfo method = instance.GetType().GetMethod(mothodName, GetBindingFlags());
		if (null != method)
		{
			method.Invoke(instance, paramObjects);
		}
	}

	public static object ReflectMethodAndInvokeGetResult(string mothodName, object instance, object[] paramObjects)
	{
		MethodInfo method = instance.GetType().GetMethod(mothodName, GetBindingFlags());
		if (null != method)
		{
			return method.Invoke(instance, paramObjects);
		}
		return null;
	}
}
