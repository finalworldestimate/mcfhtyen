namespace StoryCamera.InstanceZonesSystem.Interfaces;

internal interface IFInstanceZones
{
	IFInstanceZones SceneEnvironment(string sceneId);

	IFInstanceZones Over();

	IFInstanceZones Success();
}
