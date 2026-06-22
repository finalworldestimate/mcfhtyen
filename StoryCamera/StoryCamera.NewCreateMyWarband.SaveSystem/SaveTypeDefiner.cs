using System.Collections.Generic;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Resolvers;

namespace StoryCamera.NewCreateMyWarband.SaveSystem;

public class SaveTypeDefiner : SaveableTypeDefiner
{
	public SaveTypeDefiner()
		: base(2022218)
	{
	}

	protected override void DefineClassTypes()
	{
		((SaveableTypeDefiner)this).DefineClassTypes();
		((SaveableTypeDefiner)this).AddStructDefinition(typeof(ExplainedNumber), 2, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(MBCharacterSkills), 3, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(MBBodyProperty), 4, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(MBEquipmentRoster), 5, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(ItemTypeEnum), 6, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SaveCharacterObject), 9, (IObjectResolver)null);
	}

	protected override void DefineContainerDefinitions()
	{
		((SaveableTypeDefiner)this).DefineGenericClassDefinitions();
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<string, SaveCharacterObject>));
	}
}
