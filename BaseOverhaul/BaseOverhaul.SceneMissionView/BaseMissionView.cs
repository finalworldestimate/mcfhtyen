using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace BaseOverhaul.SceneMissionView;

[DefaultView]
public class BaseMissionView : MissionView
{
	private Camera _camera;

	public override void OnCreated()
	{
		((MissionBehavior)this).OnCreated();
	}

	public override void OnMissionScreenTick(float dt)
	{
		((MissionView)this).OnMissionScreenTick(dt);
		bool flag = false;
		if ((NativeObject)(object)_camera != (NativeObject)null)
		{
			UpdateCamera();
		}
	}

	private void CreateCamera()
	{
		_camera = Camera.CreateCamera();
		Camera combatCamera = ((MissionView)this).MissionScreen.CombatCamera;
		if ((NativeObject)(object)combatCamera != (NativeObject)null)
		{
			_camera.FillParametersFrom(combatCamera);
		}
		((ScreenLayer)((MissionView)this).MissionScreen.SceneLayer).Input.IsMouseWheelAllowed = false;
	}

	private void UpdateCamera()
	{
		if ((NativeObject)(object)((MissionView)this).MissionScreen.CustomCamera == (NativeObject)null)
		{
			((MissionView)this).MissionScreen.CustomCamera = _camera;
		}
	}
}
