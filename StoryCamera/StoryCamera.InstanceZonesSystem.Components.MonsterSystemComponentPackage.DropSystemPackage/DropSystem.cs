using System.Collections.Generic;
using System.Linq;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;

internal class DropSystem : IDropSystem
{
	private List<DropSystemComponent> Components { get; set; } = new List<DropSystemComponent>();

	public DropSystem AddDropSystemComponent<T>(T components) where T : DropSystemComponent
	{
		if (Components.Count == 0 || Components.All((DropSystemComponent d) => d.Name != components.Name))
		{
			Components.Add(components);
		}
		return this;
	}

	public T GetDropSystemComponent<T>() where T : DropSystemComponent
	{
		for (int i = 0; i < Components.Count; i++)
		{
			if (Components[i] is T)
			{
				return (T)Components[i];
			}
		}
		return null;
	}

	public void Run(float victoryTimes)
	{
		foreach (DropSystemComponent component in Components)
		{
			component.Run(victoryTimes);
		}
	}
}
