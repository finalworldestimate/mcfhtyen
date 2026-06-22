namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;

internal abstract class DropSystemComponent
{
	public string Name => GetType().Name;

	public DropSystemComponent(int count)
	{
	}

	public virtual DropSystemComponent Run(float victoryTimes)
	{
		return this;
	}
}
