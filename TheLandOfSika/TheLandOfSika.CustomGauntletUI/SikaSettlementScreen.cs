using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TheLandOfSika.CustomVM;

namespace TheLandOfSika.CustomGauntletUI;

public class SikaSettlementScreen : ScreenBase
{
	private static GauntletLayer _gauntletLayer;

	private static GauntletMovie _gauntletMovie;

	private static SikaSettlementVM _dataSource;

	public static void CreateVMLayer()
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		try
		{
			if (_gauntletLayer == null)
			{
				_gauntletLayer = new GauntletLayer(2000, "GauntletLayer", true);
				if (_dataSource == null)
				{
					_dataSource = new SikaSettlementVM();
				}
				((ViewModel)_dataSource).RefreshValues();
				_gauntletMovie = (GauntletMovie)_gauntletLayer.LoadMovie("AmbitionTownManagement", (ViewModel)(object)_dataSource);
				((ScreenLayer)_gauntletLayer).InputRestrictions.SetInputRestrictions(true, (InputUsageMask)7);
				((ScreenLayer)_gauntletLayer).IsFocusLayer = true;
				ScreenManager.TopScreen.AddLayer((ScreenLayer)(object)_gauntletLayer);
				ScreenManager.TrySetFocus((ScreenLayer)(object)_gauntletLayer);
				return;
			}
			ScreenBase topScreen = ScreenManager.TopScreen;
			if (_gauntletLayer != null)
			{
				((ScreenLayer)_gauntletLayer).InputRestrictions.ResetInputRestrictions();
				((ScreenLayer)_gauntletLayer).IsFocusLayer = false;
				if (_gauntletMovie != null)
				{
					_gauntletLayer.ReleaseMovie((IGauntletMovie)(object)_gauntletMovie);
				}
				topScreen.RemoveLayer((ScreenLayer)(object)_gauntletLayer);
			}
			_gauntletLayer = null;
			_gauntletMovie = null;
			_dataSource = null;
		}
		catch (Exception ex)
		{
			InformationManager.DisplayMessage(new InformationMessage(ex.ToString()));
			Console.WriteLine(ex);
		}
	}

	public static void DeleteVMLayer()
	{
		ScreenBase topScreen = ScreenManager.TopScreen;
		if (_gauntletLayer != null)
		{
			((ScreenLayer)_gauntletLayer).InputRestrictions.ResetInputRestrictions();
			((ScreenLayer)_gauntletLayer).IsFocusLayer = false;
			if (_gauntletMovie != null)
			{
				_gauntletLayer.ReleaseMovie((IGauntletMovie)(object)_gauntletMovie);
			}
			topScreen.RemoveLayer((ScreenLayer)(object)_gauntletLayer);
		}
		_gauntletLayer = null;
		_gauntletMovie = null;
		_dataSource = null;
	}

	protected override void OnInitialize()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		((ScreenBase)this).OnInitialize();
		if (_dataSource == null)
		{
			_dataSource = new SikaSettlementVM();
		}
		((ViewModel)_dataSource).RefreshValues();
		_gauntletLayer = new GauntletLayer(1000, "GauntletLayer", false)
		{
			IsFocusLayer = true
		};
		_gauntletMovie = (GauntletMovie)_gauntletLayer.LoadMovie("SikaSettlementManagement", (ViewModel)(object)_dataSource);
		((ScreenLayer)_gauntletLayer).Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
		((ScreenLayer)_gauntletLayer).InputRestrictions.SetInputRestrictions(true, (InputUsageMask)7);
		((ScreenLayer)_gauntletLayer).IsFocusLayer = true;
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
