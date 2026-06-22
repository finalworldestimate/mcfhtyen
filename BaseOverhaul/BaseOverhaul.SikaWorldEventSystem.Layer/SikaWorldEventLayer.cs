using BaseOverhaul.SikaWorldEventSystem.ViewModels;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace BaseOverhaul.SikaWorldEventSystem.Layer;

public class SikaWorldEventLayer : GlobalLayer
{
	private static SikaWorldEventView _dataSource;

	private static GauntletLayer _layer;

	private static IGauntletMovie _movie;

	internal static bool StopGameOnFocusLost;

	public bool Islock = true;

	public SikaWorldEventLayer(SikaWorldEventView eventView)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		_dataSource = eventView;
		if (_dataSource == null)
		{
			_dataSource = new SikaWorldEventView();
		}
		_dataSource.AddEventManager(this);
		_layer = new GauntletLayer(4007, "GauntletLayer", false);
		LoadMovie(forMultiplayer: false);
		((ScreenLayer)_layer).IsFocusLayer = true;
		((GlobalLayer)this).Layer = (ScreenLayer)(object)_layer;
		((ScreenLayer)_layer).InputRestrictions.SetInputRestrictions(false, (InputUsageMask)3);
		Game.Current.GameStateManager.RegisterActiveStateDisableRequest((object)this);
	}

	public void LoadMovie(bool forMultiplayer)
	{
		if (_movie != null)
		{
			_layer.ReleaseMovie(_movie);
		}
		if (forMultiplayer)
		{
			_movie = _layer.LoadMovie("EventUI", (ViewModel)(object)_dataSource);
		}
		else
		{
			_movie = _layer.LoadMovie("EventUI", (ViewModel)(object)_dataSource);
		}
	}

	protected override void OnTick(float dt)
	{
		if (Islock)
		{
			if (BannerlordConfig.StopGameOnFocusLost)
			{
				StopGameOnFocusLost = BannerlordConfig.StopGameOnFocusLost;
				BannerlordConfig.StopGameOnFocusLost = false;
			}
			else
			{
				StopGameOnFocusLost = false;
			}
		}
	}
}
