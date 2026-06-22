using StoryCamera.Utils;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace StoryCamera.CameraControlSystem;

public static class PointToPointMove
{
	public static void Move(ref MatrixFrame objectWorldFrame, MatrixFrame m2, float MoveSpeed = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetPointToPointMoveCamera(ref objectWorldFrame, m2, MoveSpeed);
	}

	public static void Move(ref Camera Camera, MatrixFrame m2, float MoveSpeed = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetPointToPointMoveCamera(ref Camera, m2, MoveSpeed);
	}

	public static void Move(ref Camera Camera, Mat3 rotation, float MoveSpeed = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetPointToPointMoveCamera(ref Camera, rotation, MoveSpeed);
	}

	public static void Move(ref Camera Camera, Vec3 origin, float MoveSpeed = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetPointToPointMoveCamera(ref Camera, origin, MoveSpeed);
	}

	public static void Move(ref MatrixFrame objectWorldFrame, Vec3 origin, float MoveSpeed = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetPointToPointMoveCamera(ref objectWorldFrame, origin, MoveSpeed);
	}

	public static void Move(ref MatrixFrame objectWorldFrame, Mat3 rotation, float MoveSpeed = 1f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		MoveCamera.SetPointToPointMoveCamera(ref objectWorldFrame, rotation, MoveSpeed);
	}
}
