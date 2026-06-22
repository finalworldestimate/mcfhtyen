using System;
using StoryCamera.BackgroundMenu.Datas;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.BackgroundMenu.ViewModelS;

public class StoryMenuItemVM : ViewModel
{
	private string _titleText;

	private string _text;

	private string _background;

	private bool _isAffirmativeOptionShown;

	private bool _isNegativeOptionShown;

	private string _affirmativeText;

	private string _negativeText;

	private string _soundEventPath;

	private BackgroundMenuInquiryData _backgroundMenuInquiryData;

	private bool _flag = false;

	private string _notificationSoundId;

	private string _inputText;

	[DataSourceProperty]
	public string InputText
	{
		get
		{
			return _inputText;
		}
		set
		{
			if (value != _inputText)
			{
				_inputText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "InputText");
				((ViewModel)this).OnPropertyChanged("IsAffirmativeOptionShown");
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

	[DataSourceProperty]
	public string TitleText
	{
		get
		{
			return _titleText;
		}
		set
		{
			if (value != _titleText)
			{
				_titleText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "TitleText");
			}
		}
	}

	[DataSourceProperty]
	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			if (value != _text)
			{
				_text = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Text");
			}
		}
	}

	[DataSourceProperty]
	public string Background
	{
		get
		{
			return _background;
		}
		set
		{
			if (value != _background)
			{
				_background = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Background");
			}
		}
	}

	[DataSourceProperty]
	public bool IsAffirmativeOptionShown
	{
		get
		{
			return _isAffirmativeOptionShown;
		}
		set
		{
			if (value != _isAffirmativeOptionShown)
			{
				_isAffirmativeOptionShown = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsAffirmativeOptionShown");
			}
		}
	}

	[DataSourceProperty]
	public bool IsNegativeOptionShown
	{
		get
		{
			return _isNegativeOptionShown;
		}
		set
		{
			if (value != _isNegativeOptionShown)
			{
				_isNegativeOptionShown = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsNegativeOptionShown");
			}
		}
	}

	[DataSourceProperty]
	public string AffirmativeText
	{
		get
		{
			return _affirmativeText;
		}
		set
		{
			if (value != _affirmativeText)
			{
				_affirmativeText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "AffirmativeText");
			}
		}
	}

	[DataSourceProperty]
	public string NegativeText
	{
		get
		{
			return _negativeText;
		}
		set
		{
			if (value != _negativeText)
			{
				_negativeText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "NegativeText");
			}
		}
	}

	[DataSourceProperty]
	public string SoundEventPath
	{
		get
		{
			return _soundEventPath;
		}
		set
		{
			if (value != _soundEventPath)
			{
				_soundEventPath = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SoundEventPath");
			}
		}
	}

	[DataSourceProperty]
	public BackgroundMenuInquiryData BackgroundMenuInquiryData
	{
		get
		{
			return _backgroundMenuInquiryData;
		}
		set
		{
			if (value != _backgroundMenuInquiryData)
			{
				_backgroundMenuInquiryData = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "BackgroundMenuInquiryData");
			}
		}
	}

	[DataSourceProperty]
	public bool Flag
	{
		get
		{
			return _flag;
		}
		set
		{
			if (value != _flag)
			{
				_flag = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Flag");
			}
		}
	}

	private event Action _affirmativeAction;

	private event Action _negativeAction;

	public StoryMenuItemVM(BackgroundMenuInquiryData backgroundMenuInquiryData, bool flag)
	{
		BackgroundMenuInquiryData = backgroundMenuInquiryData;
		_titleText = backgroundMenuInquiryData.TitleText;
		_text = backgroundMenuInquiryData.Text;
		_background = backgroundMenuInquiryData.Background;
		_isAffirmativeOptionShown = backgroundMenuInquiryData.IsAffirmativeOptionShown;
		_isNegativeOptionShown = backgroundMenuInquiryData.IsNegativeOptionShown;
		_affirmativeText = backgroundMenuInquiryData.AffirmativeText;
		_negativeText = backgroundMenuInquiryData.NegativeText;
		this._affirmativeAction = backgroundMenuInquiryData.AffirmativeAction2;
		this._negativeAction = backgroundMenuInquiryData.NegativeAction;
		_soundEventPath = backgroundMenuInquiryData.SoundEventPath;
		_flag = flag;
	}

	public void ExecuteCancelProcess()
	{
		if (this._affirmativeAction != null)
		{
			this._affirmativeAction();
		}
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)this);
		ScreenManager.PopScreen();
	}

	public void ExecuteProcess()
	{
		if (this._negativeAction != null)
		{
			this._negativeAction();
		}
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)this);
		ScreenManager.PopScreen();
	}
}
