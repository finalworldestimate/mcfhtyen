using System.Collections.ObjectModel;
using StoryCamera.NewRandomEvents.RandomEventSetting;
using StoryCamera.UISystem.Layer;
using TaleWorlds.Library;

namespace StoryCamera.UISystem.ViewModels;

public class EventView : ViewModel
{
	private MBBindingList<ButtonEventView> buttonEventView = new MBBindingList<ButtonEventView>();

	private string title;

	private string eventTitle;

	private string eventDescribe;

	private string venue;

	private int criticality;

	private MBBindingList<int> criticalityQuantity = new MBBindingList<int>();

	private string criticalityText;

	private SikaEventManager eventManager;

	private string eventBackground;

	public static EventView Current { get; set; }

	[DataSourceProperty]
	public MBBindingList<ButtonEventView> ButtonEventView
	{
		get
		{
			return buttonEventView;
		}
		set
		{
			if (value != buttonEventView)
			{
				buttonEventView = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "ButtonEventView");
			}
		}
	}

	[DataSourceProperty]
	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			if (value != title)
			{
				title = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Title");
			}
		}
	}

	[DataSourceProperty]
	public string EventBackground
	{
		get
		{
			if (eventBackground == null)
			{
				return "ui_fdsw_img_chc_001";
			}
			return eventBackground;
		}
		set
		{
			if (value != eventBackground)
			{
				eventBackground = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "EventBackground");
			}
		}
	}

	[DataSourceProperty]
	public string EventTitle
	{
		get
		{
			return eventTitle;
		}
		set
		{
			if (value != eventTitle)
			{
				eventTitle = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "EventTitle");
			}
		}
	}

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

	[DataSourceProperty]
	public string Venue
	{
		get
		{
			return venue;
		}
		set
		{
			if (value != venue)
			{
				venue = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Venue");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<int> CriticalityQuantity
	{
		get
		{
			return criticalityQuantity;
		}
		set
		{
			if (value != criticalityQuantity)
			{
				criticalityQuantity = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CriticalityQuantity");
			}
		}
	}

	[DataSourceProperty]
	public string CriticalityText
	{
		get
		{
			return criticalityText;
		}
		set
		{
			if (value != criticalityText)
			{
				criticalityText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CriticalityText");
			}
		}
	}

	public EventView()
	{
		Current = this;
	}

	public EventView SetCriticalityText(string criticalityText)
	{
		CriticalityText = criticalityText;
		return this;
	}

	public EventView SetCriticality(int criticality)
	{
		this.criticality = criticality;
		for (int i = 0; i < criticality; i++)
		{
			((Collection<int>)(object)CriticalityQuantity).Add(criticality);
		}
		return this;
	}

	public EventView SetVenue(string venue)
	{
		Venue = venue;
		return this;
	}

	public EventView SetEventDescribe(string eventDescribe)
	{
		EventDescribe = eventDescribe;
		return this;
	}

	public EventView SetEventTitle(string eventTitle)
	{
		EventTitle = eventTitle;
		return this;
	}

	public EventView SetTitle(string title)
	{
		Title = title;
		return this;
	}

	public EventView SetEventBackground(string eventBackground)
	{
		EventBackground = eventBackground;
		return this;
	}

	public EventView AddButtonEvent(RandomEventBase randomEventBase, string eventDescribe)
	{
		((Collection<ButtonEventView>)(object)ButtonEventView).Add(new ButtonEventView(randomEventBase, eventDescribe));
		return this;
	}

	public EventView AddEventManager(SikaEventManager eventManager)
	{
		this.eventManager = eventManager;
		return this;
	}

	public SikaEventManager GetEventManager()
	{
		return eventManager;
	}
}
