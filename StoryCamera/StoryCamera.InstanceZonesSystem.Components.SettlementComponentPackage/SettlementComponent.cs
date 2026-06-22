using System;
using System.Collections.Generic;
using StoryCamera.ComponentSystem.Base;
using StoryCamera.ComponentSystem.UnderlyingStructure;

namespace StoryCamera.InstanceZonesSystem.Components.SettlementComponentPackage;

internal class SettlementComponent : Component
{
	public Dictionary<string, object> ExtensibleVariables { get; set; } = new Dictionary<string, object>();

	public event Action GameSuccess;

	public SettlementComponent()
	{
		GameSuccess += SuccessOne;
	}

	public SettlementComponent(string componentId)
		: base(componentId)
	{
		GameSuccess += SuccessOne;
	}

	public SettlementComponent(string componentId, int allowList)
		: base(componentId, allowList)
	{
		GameSuccess += SuccessOne;
	}

	public SettlementComponent(string componentId, int allowList, RelayDeviceBase relayDeviceBase)
		: base(componentId, allowList, relayDeviceBase)
	{
		GameSuccess += SuccessOne;
	}

	public void SuccessOne()
	{
	}

	public override ComponentBase Clear()
	{
		ExtensibleVariables.Clear();
		return this;
	}
}
