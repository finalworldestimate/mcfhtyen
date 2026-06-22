using StoryCamera.NewCreateMyWarband.Globals;
using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using StoryCamera.NewCreateMyWarband.ViewModels;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.NewCreateMyWarband.Screens;

public class CreateMyWarbandBaseScreen : ScreenBase
{
	[SaveableField(0)]
	public static CreateMyWarbandBaseVM _dataSource;

	[SaveableField(1)]
	public static GauntletLayer _gauntletLayer;

	[SaveableField(2)]
	public static GauntletMovie _movie;

	protected override void OnInitialize()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		((ScreenBase)this).OnInitialize();
		LoadWork();
		_dataSource = new CreateMyWarbandBaseVM();
		_gauntletLayer = new GauntletLayer(1000, "GauntletLayer", false)
		{
			IsFocusLayer = true
		};
		_movie = (GauntletMovie)_gauntletLayer.LoadMovie("CreateMyWarband", (ViewModel)(object)_dataSource);
		((ScreenLayer)_gauntletLayer).Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
		((ScreenLayer)_gauntletLayer).InputRestrictions.SetInputRestrictions(true, (InputUsageMask)7);
		((ScreenLayer)_gauntletLayer).IsFocusLayer = true;
		Game.Current.GameStateManager.RegisterActiveStateDisableRequest((object)this);
		ScreenManager.TopScreen.AddLayer((ScreenLayer)(object)_gauntletLayer);
		ScreenManager.TrySetFocus((ScreenLayer)(object)_gauntletLayer);
	}

	public static void LoadWork()
	{
		if (GlobalsDatas.SaveCharacterObjects == null)
		{
			return;
		}
		foreach (string key in GlobalsDatas.SaveCharacterObjects.Keys)
		{
			foreach (MyWarbandUnitBase item in GlobalsDatas.MyWarbandUnitBase)
			{
				if (item.Id == key)
				{
					item.MySaveCharacterObject = GlobalsDatas.SaveCharacterObjects[key];
					item.ReadSaveCharacterObject();
				}
			}
		}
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
		if (LoadingWindow.GetGlobalLoadingWindowState())
		{
			LoadingWindow.DisableGlobalLoadingWindow();
		}
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)this);
		((ScreenBase)this).RemoveLayer((ScreenLayer)(object)_gauntletLayer);
		_dataSource = null;
		_gauntletLayer = null;
	}
}
