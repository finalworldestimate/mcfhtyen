using BaseOverhaul.SikaWorldEventSystem.ViewModels;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;
using TaleWorlds.ScreenSystem;

namespace BaseOverhaul.SikaWorldEventSystem.Screen;

public class SikaWorldEventScreen : ScreenBase
{
	[SaveableField(0)]
	public static SikaWorldEventView _dataSource;

	[SaveableField(1)]
	public static GauntletLayer _gauntletLayer;

	[SaveableField(2)]
	public static GauntletMovie _movie;

	public SikaWorldEventScreen(SikaWorldEventView eventView)
	{
		_dataSource = eventView;
	}

	protected override void OnInitialize()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		((ScreenBase)this).OnInitialize();
		if (_dataSource == null)
		{
			_dataSource = new SikaWorldEventView();
		}
		_gauntletLayer = new GauntletLayer(0, "EventUI", true)
		{
			IsFocusLayer = true
		};
		_movie = (GauntletMovie)_gauntletLayer.LoadMovie("EventUI", (ViewModel)(object)_dataSource);
		((ScreenLayer)_gauntletLayer).Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
		((ScreenLayer)_gauntletLayer).InputRestrictions.SetInputRestrictions(true, (InputUsageMask)7);
		((ScreenLayer)_gauntletLayer).IsFocusLayer = true;
		Game.Current.GameStateManager.RegisterActiveStateDisableRequest((object)this);
		ScreenManager.TopScreen.AddLayer((ScreenLayer)(object)_gauntletLayer);
		ScreenManager.TrySetFocus((ScreenLayer)(object)_gauntletLayer);
	}

	public bool isActive()
	{
		if (_dataSource == null)
		{
			return false;
		}
		return true;
	}

	protected override void OnActivate()
	{
		((ScreenBase)this).OnActivate();
		((ScreenLayer)_gauntletLayer).InputRestrictions.SetInputRestrictions(true, (InputUsageMask)7);
		((ScreenLayer)_gauntletLayer).Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
		((ScreenLayer)_gauntletLayer).IsFocusLayer = true;
		ScreenManager.TrySetFocus((ScreenLayer)(object)_gauntletLayer);
		ScreenManager.TrySetFocus((ScreenLayer)(object)_gauntletLayer);
	}

	protected override void OnDeactivate()
	{
		((ScreenBase)this).OnDeactivate();
		((ScreenLayer)_gauntletLayer).IsFocusLayer = false;
		ScreenManager.TryLoseFocus((ScreenLayer)(object)_gauntletLayer);
	}

	protected override void OnFinalize()
	{
		((ScreenBase)this).OnFinalize();
		((ScreenBase)this).RemoveLayer((ScreenLayer)(object)_gauntletLayer);
		_dataSource = null;
		_gauntletLayer = null;
	}
}
