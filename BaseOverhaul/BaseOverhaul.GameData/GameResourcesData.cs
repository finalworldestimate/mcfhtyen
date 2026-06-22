using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.SaveSystem;

namespace BaseOverhaul.GameData;

public class GameResourcesData
{
	public static GameResourcesData instance = new GameResourcesData();

	[SaveableField(1)]
	public int PlayerRock = 0;

	[SaveableField(2)]
	public int PlayerTree = 0;

	public Dictionary<GameEntity, int> EntityNumbers = new Dictionary<GameEntity, int>();

	[SaveableField(4)]
	public int PlayerFood = 0;

	[SaveableField(5)]
	public Dictionary<ItemObject, int> ItemNumbers = new Dictionary<ItemObject, int>();

	[SaveableField(6)]
	public int PlayerChaosStone = 0;
}
