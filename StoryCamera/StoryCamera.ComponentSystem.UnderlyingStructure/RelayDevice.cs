using System;
using System.Collections.Generic;
using System.Reflection;
using StoryCamera.ComponentSystem.Base;

namespace StoryCamera.ComponentSystem.UnderlyingStructure;

internal abstract class RelayDevice : RelayDeviceBase
{
	protected Dictionary<int, ComponentizationBase> ComponentizationFunctions { get; set; } = new Dictionary<int, ComponentizationBase>();

	protected Dictionary<int, List<ComponentBase>> Components { get; set; } = new Dictionary<int, List<ComponentBase>>();

	public RelayDevice()
	{
	}

	public RelayDevice(params ComponentBase[] componentBases)
	{
		RegistrationComponent(componentBases);
	}

	public RelayDevice(params ComponentizationBase[] componentizationBases)
	{
		RegistrationComponentizationFunction(componentizationBases);
	}

	public RelayDevice(params (ComponentizationBase componentBase, ComponentBase[] componentizationBases)[] registerList)
	{
		RegisterList(registerList);
	}

	protected virtual RelayDeviceBase Distribution(ComponentBase component)
	{
		ComponentizationBase componentizationBase = null;
		componentizationBase = ComponentizationFunctions[component.AllowList];
		Type type = component.GetType();
		EventInfo[] events = type.GetEvents(BindingFlags.Instance | BindingFlags.Public);
		EventInfo[] array = events;
		foreach (EventInfo eventInfo in array)
		{
			FieldInfo field = type.GetField(eventInfo.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				Type type2 = componentizationBase.GetType();
				EventInfo eventInfo2 = type2.GetEvent(eventInfo.Name, BindingFlags.Instance | BindingFlags.Public);
				eventInfo2.AddEventHandler(componentizationBase, field.GetValue(component) as Delegate);
			}
		}
		componentizationBase.RegistrationComponent(component);
		component.SetBrain(componentizationBase);
		return this;
	}

	public virtual RelayDeviceBase RegistrationComponent(params ComponentBase[] componentBases)
	{
		foreach (ComponentBase componentBase in componentBases)
		{
			if (ComponentizationFunctions.ContainsKey(componentBase.AllowList))
			{
				Distribution(componentBase);
				continue;
			}
			List<ComponentBase> list = new List<ComponentBase>();
			if (Components.ContainsKey(componentBase.AllowList))
			{
				list = Components[componentBase.AllowList];
				list.Add(componentBase);
				Components[componentBase.AllowList] = list;
			}
			else
			{
				list.Add(componentBase);
				Components.Add(componentBase.AllowList, list);
			}
		}
		return this;
	}

	public virtual RelayDeviceBase RegistrationComponentizationFunction(params ComponentizationBase[] componentizationBases)
	{
		foreach (ComponentizationBase componentizationBase in componentizationBases)
		{
			if (ComponentizationFunctions.ContainsKey(componentizationBase.AllowList))
			{
				ComponentizationFunctions[componentizationBase.AllowList] = componentizationBase;
			}
			else
			{
				ComponentizationFunctions.Add(componentizationBase.AllowList, componentizationBase);
			}
			if (!Components.ContainsKey(componentizationBase.AllowList))
			{
				continue;
			}
			foreach (ComponentBase item in Components[componentizationBase.AllowList])
			{
				Distribution(item);
			}
			Components.Remove(componentizationBase.AllowList);
		}
		return this;
	}

	public virtual RelayDeviceBase RegisterList(params (ComponentizationBase componentBase, ComponentBase[] componentizationBases)[] registerList)
	{
		for (int i = 0; i < registerList.Length; i++)
		{
			(ComponentizationBase, ComponentBase[]) tuple = registerList[i];
			RegistrationComponentizationFunction(tuple.Item1);
			RegistrationComponent(tuple.Item2);
		}
		return this;
	}

	public virtual RelayDeviceBase Clear()
	{
		ComponentizationFunctions.Clear();
		Components.Clear();
		return this;
	}
}
