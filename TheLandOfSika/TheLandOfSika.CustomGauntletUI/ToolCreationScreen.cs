using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TheLandOfSika.CustomVM;

namespace TheLandOfSika.CustomGauntletUI;

public class ToolCreationScreen : ScreenBase
{
	private static GauntletLayer _gauntletLayer;

	private static GauntletMovie _gauntletMovie;

	private static ToolCreationVM _dataSource;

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
				_gauntletLayer = new GauntletLayer(2000, "GauntletLayer", false);
				if (_dataSource == null)
				{
					_dataSource = new ToolCreationVM();
				}
				((ViewModel)_dataSource).RefreshValues();
				_gauntletMovie = (GauntletMovie)_gauntletLayer.LoadMovie("ToolManagement", (ViewModel)(object)_dataSource);
				((ScreenLayer)_gauntletLayer).InputRestrictions.SetInputRestrictions(true, (InputUsageMask)7);
				ScreenManager.TopScreen.AddLayer((ScreenLayer)(object)_gauntletLayer);
				((ScreenLayer)_gauntletLayer).IsFocusLayer = true;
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
}
