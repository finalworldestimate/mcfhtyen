using StoryCamera.NewRandomEvents.RandomEventSetting;
using StoryCamera.UISystem.Layer;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.UISystem.ViewModels;

public class ButtonEventView : ViewModel
{
	private string eventDescribe;

	private RandomEventBase MyRandomEventBase { get; set; }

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

	public ButtonEventView(RandomEventBase randomEventBase, string eventDescribe)
	{
		MyRandomEventBase = randomEventBase;
		EventDescribe = eventDescribe;
	}

	public void Run()
	{
		MyRandomEventBase.Run();
		BannerlordConfig.StopGameOnFocusLost = SikaEventManager.StopGameOnFocusLost;
		ScreenManager.RemoveGlobalLayer((GlobalLayer)(object)EventView.Current.GetEventManager());
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)EventView.Current.GetEventManager());
		((GlobalLayer)EventView.Current.GetEventManager()).Layer.InputRestrictions.ResetInputRestrictions();
		EventView.Current.GetEventManager().Islock = false;
	}
}
