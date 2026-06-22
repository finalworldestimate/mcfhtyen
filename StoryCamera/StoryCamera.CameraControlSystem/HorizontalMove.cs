using StoryCamera.Utils;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace StoryCamera.CameraControlSystem;

public static class HorizontalMove
{
	public static void Move(ref MatrixFrame cameraFrame, float distance = 1f, CameraMoveEnum type = CameraMoveEnum.ELEVATE, float MoveSpeed = 1f)
	{
		MoveCamera.SetMoveCamera(ref cameraFrame, distance * MoveSpeed, type);
	}

	public static void Move(ref Camera camera, float distance = 1f, CameraMoveEnum type = CameraMoveEnum.ELEVATE, float MoveSpeed = 1f)
	{
		if ((NativeObject)(object)camera != (NativeObject)null)
		{
			MoveCamera.SetMoveCamera(ref camera, distance * MoveSpeed, type);
		}
	}
}
