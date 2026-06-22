using System;
using System.Collections.Generic;
using StoryCamera.RandomEvents.Behaviors;
using StoryCamera.RandomEvents.RandomEventModule;
using StoryCamera.RandomEvents.RandomEventPoolModule;
using StoryCamera.RandomEvents.StatusModule;
using StoryCamera.RandomEvents.StatusPoolModule;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Resolvers;

namespace StoryCamera.RandomEvents.SaveSystem;

internal class SaveTypeDefiner : SaveableTypeDefiner
{
	public SaveTypeDefiner()
		: base(98989898)
	{
	}

	protected override void DefineClassTypes()
	{
		((SaveableTypeDefiner)this).DefineClassTypes();
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(StatusPoolBase), 1, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(StatusPool), 2, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(Status), 3, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(StatusBase), 4, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(RandomEventPool), 5, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(RandomEventPoolBase), 6, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(RandomEvent), 7, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(RandomEventBase), 8, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(RandomEventsBehaviors), 9, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(Action), 10, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(Action<List<RandomEventBase>>), 11, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(Action<bool>), 12, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(Action<RandomEventPoolBase>), 13, (IObjectResolver)null);
	}

	protected override void DefineContainerDefinitions()
	{
		((SaveableTypeDefiner)this).DefineGenericClassDefinitions();
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(List<RandomEventBase>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(List<StatusBase>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(List<Action>));
	}
}
