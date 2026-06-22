using System;
using System.Collections.Generic;
using System.Linq;
using StoryCamera.DialogBox.Core;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.DialogBox.ViewModelS;

public class DialogBoxVM : ViewModel
{
	private readonly List<DialogBoxItemVM> _items;

	private bool _gotNotification;

	private const float MinimumDisplayTimeInSeconds = 1f;

	private const float ExtraDisplayTimeInSeconds = 1f;

	private float _timer;

	private int _notificationId;

	private DialogBoxItemVM _currentNotification;

	private float _totalTime;

	private float CurrentNotificationOnScreenTime
	{
		get
		{
			float num = 10f;
			return num + (float)CurrentNotification.ExtraTimeInMs;
		}
	}

	public DialogBoxItemVM CurrentNotification
	{
		get
		{
			return _currentNotification;
		}
		set
		{
			if (_currentNotification != value)
			{
				_currentNotification = value;
				NotificationId++;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CurrentNotification");
				if (value != null)
				{
					this.ReceiveNewNotification?.Invoke(CurrentNotification);
				}
			}
		}
	}

	[DataSourceProperty]
	public bool GotNotification
	{
		get
		{
			return _gotNotification;
		}
		set
		{
			if (value != _gotNotification)
			{
				_gotNotification = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "GotNotification");
			}
		}
	}

	[DataSourceProperty]
	public int NotificationId
	{
		get
		{
			return _notificationId;
		}
		set
		{
			if (value != _notificationId)
			{
				_notificationId = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "NotificationId");
			}
		}
	}

	[DataSourceProperty]
	public float TotalTime
	{
		get
		{
			return _totalTime;
		}
		set
		{
			if (value != _totalTime)
			{
				_totalTime = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "TotalTime");
			}
		}
	}

	public event Action<DialogBoxItemVM> ReceiveNewNotification;

	public DialogBoxVM()
	{
		DialogBoxEvent.FiringDialogBox += AddDialogBox;
		_items = new List<DialogBoxItemVM>();
		CurrentNotification = new DialogBoxItemVM("NULL", 0, null, "NULL", null);
		GotNotification = false;
	}

	public void ClearDialogBox()
	{
		_items.Clear();
		GotNotification = false;
		_timer = CurrentNotificationOnScreenTime * 2f;
	}

	public void Tick(float dt, bool isLoadingActive)
	{
		bool flag = true;
		if (ScreenManager.FirstHitLayer == null)
		{
			return;
		}
		if (!isLoadingActive)
		{
			_timer += dt;
		}
		if ((!GotNotification || !(_timer >= CurrentNotificationOnScreenTime)) && (!GotNotification || !Input.IsKeyPressed((InputKey)224)))
		{
			return;
		}
		_timer = 0f;
		if (_items.Count > 0)
		{
			if (CurrentNotification.Action != null)
			{
				CurrentNotification.Action(_timer == 0f);
			}
			CurrentNotification = _items[0];
			_items.RemoveAt(0);
		}
		else
		{
			if (CurrentNotification.Action != null)
			{
				CurrentNotification.Action(_timer == 0f);
			}
			GotNotification = false;
		}
	}

	public void AddDialogBox(string notificationText, int extraTimeInMs, BasicCharacterObject announcerCharacter, string soundId, Action<bool> action = null)
	{
		DialogBoxItemVM dialogBoxItemVM = new DialogBoxItemVM(notificationText, extraTimeInMs, announcerCharacter, soundId, action);
		if (!_items.Any((DialogBoxItemVM i) => i.GameNotificationText == notificationText) && (!GotNotification || CurrentNotification.GameNotificationText != notificationText))
		{
			if (GotNotification)
			{
				_items.Add(dialogBoxItemVM);
				return;
			}
			CurrentNotification = dialogBoxItemVM;
			TotalTime = CurrentNotificationOnScreenTime;
			GotNotification = true;
			_timer = 0f;
		}
	}

	private int GetNumberOfWords(string text)
	{
		string text2 = text.Trim();
		int num = 0;
		int i = 0;
		while (i < text2.Length)
		{
			for (; i < text2.Length && !char.IsWhiteSpace(text2[i]); i++)
			{
			}
			num++;
			for (; i < text2.Length && char.IsWhiteSpace(text2[i]); i++)
			{
			}
		}
		return num;
	}
}
