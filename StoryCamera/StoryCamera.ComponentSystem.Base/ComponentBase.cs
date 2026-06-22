namespace StoryCamera.ComponentSystem.Base;

internal interface ComponentBase
{
	string ComponentId { get; set; }

	int AllowList { get; set; }

	ComponentBase RegistrationRelayComponent(RelayDeviceBase relayDeviceBase);

	ComponentBase SetComponentId(string componentId);

	ComponentBase SetAllowList(int allowList);

	ComponentBase SetBrain<T>(T componentizationBase) where T : ComponentizationBase;

	ComponentBase Clear();
}
