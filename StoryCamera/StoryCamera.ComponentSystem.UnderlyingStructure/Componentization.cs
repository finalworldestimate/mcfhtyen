using System;
using System.Collections.Generic;
using StoryCamera.ComponentSystem.Base;

namespace StoryCamera.ComponentSystem.UnderlyingStructure;

internal abstract class Componentization : ComponentizationBase
{
	public virtual string ComponentizationId { get; set; }

	public virtual int AllowList { get; set; }

	protected virtual Dictionary<string, ComponentBase> Components { get; set; } = new Dictionary<string, ComponentBase>();

	public Componentization()
	{
	}

	public Componentization(string componentizationId)
	{
		ComponentizationId = componentizationId;
	}

	public Componentization(string componentizationId, int allowList)
	{
		ComponentizationId = componentizationId;
		AllowList = allowList;
	}

	public Componentization(string componentizationId, int allowList, RelayDeviceBase relayDeviceBase)
	{
		ComponentizationId = componentizationId;
		AllowList = allowList;
		relayDeviceBase.RegistrationComponentizationFunction(this);
	}

	public virtual ComponentizationBase Clear()
	{
		foreach (ComponentBase value in Components.Values)
		{
			value.Clear();
		}
		return this;
	}

	public virtual T FindComponent<T>() where T : ComponentBase
	{
		return (T)Components[typeof(T).Name];
	}

	public virtual ComponentizationBase RegistrationComponent(ComponentBase componentBase)
	{
		Type type = componentBase.GetType();
		if (!Components.ContainsKey(type.Name))
		{
			Components.Add(type.Name, componentBase);
		}
		return this;
	}

	public virtual ComponentizationBase RegistrationRelayComponentization(RelayDeviceBase relayDeviceBase)
	{
		relayDeviceBase.RegistrationComponentizationFunction(this);
		return this;
	}

	public virtual ComponentizationBase SetAllowList(int allowList)
	{
		AllowList = allowList;
		return this;
	}

	public virtual ComponentizationBase SetComponentizationId(string componentizationId)
	{
		ComponentizationId = componentizationId;
		return this;
	}
}
