using StoryCamera.ComponentSystem.Base;

namespace StoryCamera.ComponentSystem.UnderlyingStructure;

internal abstract class Component : ComponentBase
{
	public virtual string ComponentId { get; set; }

	public virtual int AllowList { get; set; }

	protected virtual ComponentizationBase ComponentizationBase { get; set; }

	public Component()
	{
	}

	public Component(string componentId)
	{
		ComponentId = componentId;
	}

	public Component(string componentId, int allowList)
	{
		ComponentId = componentId;
		AllowList = allowList;
	}

	public Component(string componentId, int allowList, RelayDeviceBase relayDeviceBase)
	{
		ComponentId = componentId;
		AllowList = allowList;
		relayDeviceBase.RegistrationComponent(this);
	}

	public abstract ComponentBase Clear();

	public virtual ComponentBase SetBrain<T>(T componentizationBase) where T : ComponentizationBase
	{
		ComponentizationBase = componentizationBase;
		return this;
	}

	public virtual ComponentBase SetAllowList(int allowList)
	{
		AllowList = allowList;
		return this;
	}

	public virtual ComponentBase RegistrationRelayComponent(RelayDeviceBase relayDeviceBase)
	{
		relayDeviceBase.RegistrationComponent(this);
		return this;
	}

	public virtual ComponentBase SetComponentId(string componentId)
	{
		ComponentId = componentId;
		return this;
	}
}
