using StoryCamera.SceneUI.ViewModels;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.SceneUI.Layer;

internal class SceneUIManager : GlobalLayer
{
	private static SceneUIView _dataSource;

	private static GauntletLayer _layer;

	private static IGauntletMovie _movie;

	public static SceneUIManager Current { get; private set; }

	public SceneUIManager(SceneUIView eventView)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		Current = this;
		_dataSource = eventView;
		if (_dataSource == null)
		{
			_dataSource = new SceneUIView();
		}
		_layer = new GauntletLayer(4007, "GauntletLayer", false);
		LoadMovie(forMultiplayer: false);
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
			_movie = _layer.LoadMovie("SceneUI", (ViewModel)(object)_dataSource);
		}
		else
		{
			_movie = _layer.LoadMovie("SceneUI", (ViewModel)(object)_dataSource);
		}
	}

	protected override void OnTick(float dt)
	{
		_dataSource.OnTick(dt);
	}
}
