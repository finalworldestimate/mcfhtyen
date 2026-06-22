namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;

internal interface IDropSystem
{
	T GetDropSystemComponent<T>() where T : DropSystemComponent;

	void Run(float victoryTimes);
}
