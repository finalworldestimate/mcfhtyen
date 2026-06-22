using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace StoryCamera.DialogBox.ViewModelS;

public class DialogBoxItemVM : ViewModel
{
	private string _gameNotificationText;

	private string _characterNameText;

	private string _notificationSoundId;

	private ImageIdentifierVM _announcer;

	private int _extraTimeInMs;

	private Action<bool> _action;

	[DataSourceProperty]
	public Action<bool> Action
	{
		get
		{
			return _action;
		}
		set
		{
			if (value != _action)
			{
				_action = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Action");
			}
		}
	}

	[DataSourceProperty]
	public ImageIdentifierVM Announcer
	{
		get
		{
			return _announcer;
		}
		set
		{
			if (value != _announcer)
			{
				_announcer = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Announcer");
			}
		}
	}

	[DataSourceProperty]
	public int ExtraTimeInMs
	{
		get
		{
			return _extraTimeInMs;
		}
		set
		{
			if (value != _extraTimeInMs)
			{
				_extraTimeInMs = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ExtraTimeInMs");
			}
		}
	}

	[DataSourceProperty]
	public string GameNotificationText
	{
		get
		{
			return _gameNotificationText;
		}
		set
		{
			if (value != _gameNotificationText)
			{
				_gameNotificationText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "GameNotificationText");
			}
		}
	}

	[DataSourceProperty]
	public string CharacterNameText
	{
		get
		{
			return _characterNameText;
		}
		set
		{
			if (value != _characterNameText)
			{
				_characterNameText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CharacterNameText");
			}
		}
	}

	[DataSourceProperty]
	public string NotificationSoundId
	{
		get
		{
			return _notificationSoundId;
		}
		set
		{
			if (value != _notificationSoundId)
			{
				_notificationSoundId = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "NotificationSoundId");
			}
		}
	}

	public DialogBoxItemVM(string notificationText, int extraTimeInMs, BasicCharacterObject announcerCharacter, string soundId, Action<bool> action)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		GameNotificationText = notificationText;
		NotificationSoundId = soundId;
		Announcer = ((announcerCharacter != null) ? new ImageIdentifierVM(CharacterCode.CreateFrom(announcerCharacter)) : new ImageIdentifierVM((ImageIdentifierType)0));
		CharacterNameText = ((announcerCharacter != null) ? ((object)announcerCharacter.Name).ToString() : "");
		ExtraTimeInMs = extraTimeInMs;
		Action = action;
	}
}
