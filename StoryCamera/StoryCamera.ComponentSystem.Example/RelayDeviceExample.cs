using System;
using StoryCamera.ComponentSystem.Base;
using StoryCamera.ComponentSystem.UnderlyingStructure;

namespace StoryCamera.ComponentSystem.Example;

internal class RelayDeviceExample : RelayDevice
{
	private static readonly Lazy<RelayDeviceExample> relayDevice = new Lazy<RelayDeviceExample>(() => new RelayDeviceExample());

	private static RelayDeviceExample relayDeviceExample;

	public static RelayDeviceExample Instance => relayDevice.Value;

	private RelayDeviceExample()
	{
	}

	private RelayDeviceExample(params ComponentBase[] componentBases)
	{
		RegistrationComponent(componentBases);
	}

	private RelayDeviceExample(params ComponentizationBase[] componentizationBases)
	{
		RegistrationComponentizationFunction(componentizationBases);
	}

	private RelayDeviceExample(params (ComponentizationBase componentBase, ComponentBase[] componentizationBases)[] registerList)
	{
		RegisterList(registerList);
	}
}
