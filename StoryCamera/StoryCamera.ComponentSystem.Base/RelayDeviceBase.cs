namespace StoryCamera.ComponentSystem.Base;

internal interface RelayDeviceBase
{
	RelayDeviceBase RegistrationComponent(params ComponentBase[] componentBases);

	RelayDeviceBase RegistrationComponentizationFunction(params ComponentizationBase[] componentizationBases);

	RelayDeviceBase RegisterList(params (ComponentizationBase componentBase, ComponentBase[] componentizationBases)[] registerList);
}
