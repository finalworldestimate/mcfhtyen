using System.Collections.Generic;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Resolvers;

namespace StoryCamera.NewRandomEvents.SaveSystem;

internal class SaveTypeDefiner : SaveableTypeDefiner
{
	public SaveTypeDefiner()
		: base(2022030116)
	{
	}

	protected override void DefineClassTypes()
	{
		((SaveableTypeDefiner)this).DefineClassTypes();
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SaveFunction), 1, (IObjectResolver)null);
	}

	protected override void DefineContainerDefinitions()
	{
		((SaveableTypeDefiner)this).DefineGenericClassDefinitions();
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<string, SaveFunction>));
	}
}
