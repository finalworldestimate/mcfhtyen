using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace StoryCamera.DialogBox.Core;

public class DialogBoxEvent
{
	public static event Action<string, int, BasicCharacterObject, string, Action<bool>> FiringDialogBox;

	public static void AddDialogBox(TextObject message, int priorty = 0, BasicCharacterObject announcerCharacter = null, string soundEventPath = "", Action<bool> action = null)
	{
		DialogBoxEvent.FiringDialogBox?.Invoke(((object)message).ToString(), priorty, announcerCharacter, soundEventPath, action);
		Debug.Print(((object)message).ToString(), 0, (DebugColor)12, 1125899906842624uL);
	}
}
