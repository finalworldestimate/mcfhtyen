using StoryCamera.Utils;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Screens;

namespace StoryCamera.SpecialEffectTemplates;

public abstract class AbstractSpecialEffectTemplate : MissionView, SpecialEffectTemplate
{
	public abstract MatrixFrame targetMatrixFrame { get; set; }

	public abstract Camera controlCamera { get; set; }

	public abstract Mission controlMission { get; set; }

	public abstract MissionCameraFadeView cameraFadeViewController { get; set; }

	public abstract float speed { get; set; }

	public Mat3 targetMat3 { get; set; }

	public abstract bool trigger { get; set; }

	public virtual void SpecialEffectOperation(ref Camera controlCamera, Mission mission, float v, Mat3 rotation, float dt = 0f)
	{
	}

	public virtual void SpecialEffectOperation(ref Camera controlCamera, Mission mission, float v, Vec3 vec3, float dt = 0f)
	{
	}

	public virtual void SpecialEffectOperation(ref Camera controlCamera, MissionScreen missionScreen, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
	}

	public virtual void Targe(ref MatrixFrame OriginalPosition, float movingDistanceORradian, int type)
	{
	}

	public virtual void Targe(Vec3 targetVec3, Mat3 targetMat3)
	{
	}

	public virtual void Targe(Vec3 targetVec3)
	{
	}

	public virtual void Targe(Mat3 targetMat3)
	{
	}

	public abstract void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFrame = default(MatrixFrame), float dt = 0f);

	public virtual void SpecialEffectLinearControl(params AbstractSpecialEffectTemplateStruct[] AbstractSpecialEffectTemplateStructs)
	{
	}

	public virtual void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission, float fadeOutTime, float blackTime, float fadeInTime)
	{
	}

	public virtual void SpecialEffectOperation(ref Camera controlCamera, Agent agent, float distance, float time, float radianS = 0f, float radianF = 0f, float radianU = 0f)
	{
	}

	public virtual void AgentControllers(Agent agent, ControllerType controllerType)
	{
	}
}
