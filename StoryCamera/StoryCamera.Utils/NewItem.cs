using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.Utils;

public class NewItem
{
	public static List<ItemObject> weapon = new List<ItemObject>();

	public static List<string> weaponId = new List<string>();

	public static void InitAllNewWeapon()
	{
		if (Game.Current == null)
		{
			return;
		}
		foreach (ItemObject objectType in Game.Current.ObjectManager.GetObjectTypeList<ItemObject>())
		{
			if (weaponId.Contains(((MBObjectBase)objectType).StringId) && !weapon.Contains(objectType))
			{
				weapon.Add(objectType);
			}
		}
	}

	public static ItemObject GetNewItem(string id)
	{
		ItemObject result = null;
		foreach (ItemObject item in weapon)
		{
			if (((MBObjectBase)item).StringId.Equals(id))
			{
				result = item;
				break;
			}
		}
		return result;
	}
}
