using TaleWorlds.SaveSystem;

namespace BaseOverhaul.GameData;

public class CustomGameSetting
{
	public static CustomGameSetting customGameSetting = new CustomGameSetting();

	[SaveableField(1)]
	public bool IsTorch = true;

	[SaveableField(2)]
	public bool IsFlag = true;

	[SaveableField(3)]
	public bool IsFireArrow = true;

	[SaveableField(4)]
	public bool IsAbleBanishLand = false;

	public bool IsDialogue = true;
}
