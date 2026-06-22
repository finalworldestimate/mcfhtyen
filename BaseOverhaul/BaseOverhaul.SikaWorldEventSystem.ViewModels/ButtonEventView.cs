using System;
using BaseOverhaul.SikaWorldEventSystem.Layer;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace BaseOverhaul.SikaWorldEventSystem.ViewModels;

public class ButtonEventView : ViewModel
{
	private string eventDescribe;

	private Action<bool> worldEventAction { get; set; }

	[DataSourceProperty]
	public string EventDescribe
	{
		get
		{
			return eventDescribe;
		}
		set
		{
			if (value != eventDescribe)
			{
				eventDescribe = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "EventDescribe");
			}
		}
	}

	public ButtonEventView(Action<bool> action, string eventDescribe)
	{
		worldEventAction = action;
		EventDescribe = eventDescribe;
	}

	public void Run()
	{
		worldEventAction(obj: true);
		BannerlordConfig.StopGameOnFocusLost = SikaWorldEventLayer.StopGameOnFocusLost;
		ScreenManager.RemoveGlobalLayer((GlobalLayer)(object)SikaWorldEventView.Current.GetEventManager());
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)SikaWorldEventView.Current.GetEventManager());
		((GlobalLayer)SikaWorldEventView.Current.GetEventManager()).Layer.InputRestrictions.ResetInputRestrictions();
		SikaWorldEventView.Current.GetEventManager().Islock = false;
	}
}
