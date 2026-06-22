using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace StoryCamera.Utils;

public static class MoveCamera
{
	public static void SetMoveCamera(ref MatrixFrame cameraFrame, float distance, CameraMoveEnum type)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		switch ((int)type)
		{
		case 1:
			cameraFrame = ((MatrixFrame)(ref cameraFrame)).Elevate(distance);
			break;
		case 2:
			cameraFrame = ((MatrixFrame)(ref cameraFrame)).Strafe(distance);
			break;
		case 3:
			cameraFrame = ((MatrixFrame)(ref cameraFrame)).Advance(distance);
			break;
		}
	}

	public static void SetMoveCamera(ref Camera camera, float distance, CameraMoveEnum type)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame frame = camera.Frame;
		switch ((int)type)
		{
		case 1:
			frame = ((MatrixFrame)(ref frame)).Elevate(distance);
			break;
		case 2:
			frame = ((MatrixFrame)(ref frame)).Strafe(distance);
			break;
		case 3:
			frame = ((MatrixFrame)(ref frame)).Advance(distance);
			break;
		}
		camera.Frame = frame;
	}

	public static void SetMoveCamera(ref Camera camera, float radian, Vec3 axis)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame frame = camera.Frame;
		((MatrixFrame)(ref frame)).Rotate(radian, axis);
		((Mat3)(ref frame.rotation)).Orthonormalize();
		camera.Frame = frame;
	}

	public static void SetMoveCamera(ref MatrixFrame cameraFrame, float radian, Vec3 axis)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((MatrixFrame)(ref cameraFrame)).Rotate(radian, axis);
		((Mat3)(ref cameraFrame.rotation)).Orthonormalize();
	}

	public static void SetPointToPointMoveCamera(ref Camera camera, MatrixFrame m2, float MoveSpeed = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame frame = camera.Frame;
		camera.Frame = MatrixFrame.Lerp(frame, m2, MoveSpeed);
	}

	public static void SetPointToPointMoveCamera(ref Camera camera, Mat3 rotation, float MoveSpeed = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame frame = camera.Frame;
		frame.rotation = Mat3.Lerp(frame.rotation, rotation, MoveSpeed);
		camera.Frame = frame;
	}

	public static void SetPointToPointMoveCamera(ref Camera camera, Vec3 origin, float MoveSpeed = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame frame = camera.Frame;
		frame.origin = Vec3.Lerp(frame.origin, origin, MoveSpeed);
		camera.Frame = frame;
	}

	public static void SetPointToPointMoveCamera(ref MatrixFrame cameraFrame, MatrixFrame m2, float MoveSpeed = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		cameraFrame = MatrixFrame.Lerp(cameraFrame, m2, MoveSpeed);
	}

	public static void SetPointToPointMoveCamera(ref MatrixFrame cameraFrame, Vec3 origin, float MoveSpeed = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		cameraFrame.origin = Vec3.Lerp(cameraFrame.origin, origin, MoveSpeed);
	}

	public static void SetPointToPointMoveCamera(ref MatrixFrame cameraFrame, Mat3 rotation, float MoveSpeed = 1f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		cameraFrame.rotation = Mat3.Lerp(cameraFrame.rotation, rotation, MoveSpeed);
	}

	public static float Vec3Rotate(Vec3 vec31, Vec3 vec32, string type = "1")
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Vec3 val = vec31 - vec32;
		if (!(type == "1"))
		{
			if (type == "2")
			{
				return val.z / val.y;
			}
			return 0f;
		}
		return val.y / val.x;
	}

	public static void Vec3Contrast(float value, float value2, Action lambda, Action lambda2 = null)
	{
		if (value < value2)
		{
			lambda();
		}
		else if (value > value2)
		{
			if (lambda2 == null)
			{
				lambda();
			}
			else
			{
				lambda2();
			}
		}
	}
}
