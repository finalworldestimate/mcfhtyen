using System;
using StoryCamera.DialogBox.ViewModelS;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.DialogBox.GlobalLayerS;

public class DialogBoxManager : GlobalLayer
{
	private static DialogBoxVM _dataSource;

	private static GauntletLayer _layer;

	private static IGauntletMovie _movie;

	public static DialogBoxManager Current { get; private set; }

	public static event Action<float, bool> sss;

	private DialogBoxManager()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		_dataSource = new DialogBoxVM();
		_dataSource.ReceiveNewNotification += OnReceiveNewNotification;
		_layer = new GauntletLayer(4007, "GauntletLayer", false);
		LoadMovie(forMultiplayer: false);
		((GlobalLayer)this).Layer = (ScreenLayer)(object)_layer;
		((ScreenLayer)_layer).InputRestrictions.SetInputRestrictions(false, (InputUsageMask)3);
	}

	private void OnReceiveNewNotification(DialogBoxItemVM notification)
	{
		if (!string.IsNullOrEmpty(notification.NotificationSoundId))
		{
			SoundEvent.PlaySound2D(notification.NotificationSoundId);
		}
	}

	public static void OnInitialize()
	{
		if (Current == null)
		{
			Current = new DialogBoxManager();
			ScreenManager.AddGlobalLayer((GlobalLayer)(object)Current, false);
			sss += _dataSource.Tick;
		}
	}

	public static void OnFinalize()
	{
		_dataSource?.ClearDialogBox();
	}

	public void LoadMovie(bool forMultiplayer)
	{
		if (_movie != null)
		{
			_layer.ReleaseMovie(_movie);
		}
		if (forMultiplayer)
		{
			_movie = _layer.LoadMovie("DialogBox", (ViewModel)(object)_dataSource);
		}
		else
		{
			_movie = _layer.LoadMovie("DialogBox", (ViewModel)(object)_dataSource);
		}
	}

	protected override void OnTick(float dt)
	{
		((GlobalLayer)this).OnTick(dt);
		DialogBoxManager.sss(dt, LoadingWindow.IsLoadingWindowActive);
	}
}
