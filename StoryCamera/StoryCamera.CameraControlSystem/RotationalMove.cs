using StoryCamera.Utils;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace StoryCamera.CameraControlSystem;

public static class RotationalMove
{
	public static void Move(ref MatrixFrame cameraFrame, float radian = 0f, Vec3 axis = default(Vec3), float moveSpeed = 1f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetMoveCamera(ref cameraFrame, radian * moveSpeed, axis);
	}

	public static void Move(ref Camera camera, float radian = 0f, Vec3 axis = default(Vec3), float moveSpeed = 1f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetMoveCamera(ref camera, radian * moveSpeed, axis);
	}
}
