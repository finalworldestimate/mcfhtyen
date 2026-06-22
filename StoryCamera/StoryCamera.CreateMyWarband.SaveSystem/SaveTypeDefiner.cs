using System.Collections.Generic;
using StoryCamera.CreateMyWarband.Behaviors;
using StoryCamera.CreateMyWarband.Datas;
using StoryCamera.CreateMyWarband.Uitls;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Resolvers;

namespace StoryCamera.CreateMyWarband.SaveSystem;

public class SaveTypeDefiner : SaveableTypeDefiner
{
	public SaveTypeDefiner()
		: base(99988888)
	{
	}

	protected override void DefineClassTypes()
	{
		((SaveableTypeDefiner)this).DefineClassTypes();
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(CreateMyWarbandBaseDatas), 2, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(CreateMyWarbandDatas), 3, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(CreateMyWarbandBaseBehaviors), 4, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(CreateMyWarbandCharacterObject), 8, (IObjectResolver)null);
	}

	protected override void DefineContainerDefinitions()
	{
		((SaveableTypeDefiner)this).DefineGenericClassDefinitions();
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<ItemRosterElement, ItemTypeEnum>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<string, CreateMyWarbandBaseDatas>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<string, CreateMyWarbandCharacterObject>));
	}
}
