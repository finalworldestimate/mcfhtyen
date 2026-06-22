using System.Collections.Generic;
using StoryCamera.CreateMyWarband.Uitls;
using TaleWorlds.SaveSystem;

namespace StoryCamera.CreateMyWarband.Datas;

public static class CreateMywarbandBaseDataList
{
	[SaveableField(0)]
	public static Dictionary<string, CreateMyWarbandBaseDatas> _createMyWarbandBaseDataList = new Dictionary<string, CreateMyWarbandBaseDatas>();

	public static void Add(string id, int Level)
	{
		if (!_createMyWarbandBaseDataList.ContainsKey(id))
		{
			CreateMyWarbandBaseDatas value = new CreateMyWarbandBaseDatas(id, Level);
			_createMyWarbandBaseDataList.Add(id, value);
		}
		else
		{
			CreateMyWarbandBaseDatas value2 = new CreateMyWarbandBaseDatas(id, Level);
			_createMyWarbandBaseDataList[id] = value2;
		}
	}

	public static void Remove(string id)
	{
		_createMyWarbandBaseDataList.Remove(id);
	}

	public static CreateMyWarbandBaseDatas Select(string id)
	{
		if (_createMyWarbandBaseDataList.ContainsKey(id))
		{
			return _createMyWarbandBaseDataList[id];
		}
		Add(id, 3);
		CreateMyWarbandDatas.createMyWarbandCharacterObject1.ADD(id, new CreateMyWarbandCharacterObject(Select(id).CharacterObjectValue));
		return _createMyWarbandBaseDataList[id];
	}
}
