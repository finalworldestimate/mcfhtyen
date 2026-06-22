using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

public class FadeOutAndIn : AbstractSpecialEffectTemplate
{
	public override MatrixFrame targetMatrixFrame { get; set; }

	public override Camera controlCamera { get; set; }

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public float blackTime { get; set; } = 0f;

	public float fadeOutTime { get; set; } = 1f;

	public float fadeInTime { get; set; } = 1f;

	public override bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		targetMatrixFrame = targetMatrixFrame;
		this.controlMission = controlMission;
		this.speed = speed;
		trigger = true;
	}

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float fadeOutTime = 1f, float blackTime = 0f, float fadeInTime = 1f)
	{
		this.controlCamera = controlCamera;
		this.controlMission = controlMission;
		this.fadeOutTime = fadeOutTime;
		this.blackTime = blackTime;
		this.fadeInTime = fadeInTime;
		trigger = true;
	}

	public override void OnMissionScreenTick(float dt)
	{
		((MissionView)this).OnMissionScreenTick(dt);
		if (trigger)
		{
			cameraFadeViewController = controlMission.GetMissionBehavior<MissionCameraFadeView>();
			cameraFadeViewController.BeginFadeOutAndIn(fadeOutTime, blackTime, fadeInTime);
			trigger2 = true;
			if (trigger2)
			{
				trigger = false;
				trigger2 = false;
			}
		}
	}
}
