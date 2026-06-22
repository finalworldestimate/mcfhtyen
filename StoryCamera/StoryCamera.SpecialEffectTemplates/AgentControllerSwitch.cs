using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

public class AgentControllerSwitch : AbstractSpecialEffectTemplate
{
	private MatrixFrame rotaryPositioning = MatrixFrame.Identity;

	public override MatrixFrame targetMatrixFrame { get; set; }

	public override Camera controlCamera { get; set; }

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public override bool trigger { get; set; } = false;

	public Agent agent { get; set; }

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

	public override void AgentControllers(Agent agent, ControllerType controllerType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Expected I4, but got Unknown
		switch ((int)controllerType)
		{
		case 0:
			agent.Controller = (ControllerType)0;
			break;
		case 1:
			agent.Controller = (ControllerType)1;
			break;
		case 2:
			agent.Controller = (ControllerType)2;
			break;
		case 3:
			agent.Controller = (ControllerType)3;
			break;
		}
	}
}
