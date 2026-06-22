namespace StoryCamera.ComponentSystem.Base;

internal interface ComponentizationBase
{
	string ComponentizationId { get; set; }

	int AllowList { get; set; }

	T FindComponent<T>() where T : ComponentBase;

	ComponentizationBase RegistrationRelayComponentization(RelayDeviceBase relayDeviceBase);

	ComponentizationBase SetComponentizationId(string componentizationId);

	ComponentizationBase SetAllowList(int allowList);

	ComponentizationBase RegistrationComponent(ComponentBase componentBase);

	ComponentizationBase Clear();
}
