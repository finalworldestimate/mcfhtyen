using System.Collections.Generic;
using StoryCamera.CameraMission.SandBox;
using StoryCamera.ScenePresetMissionLogics;
using StoryCamera.SpecialEffectTemplates;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.Behaviors;

internal class AddAdditionalMissionBehaviourView : MissionView
{
	public override void OnCreated()
	{
		((MissionBehavior)this).OnCreated();
		foreach (MissionBehavior item in new List<MissionBehavior>
		{
			(MissionBehavior)(object)new RotateSwing(),
			(MissionBehavior)(object)new FadeOutAndIn(),
			(MissionBehavior)(object)new FadeOut(),
			(MissionBehavior)(object)new FadeIn(),
			(MissionBehavior)(object)new EyePerspective(),
			(MissionBehavior)(object)new SpecialEffectController(),
			(MissionBehavior)(object)new OriginalCamera(),
			(MissionBehavior)(object)new SmoothMovement(),
			(MissionBehavior)(object)new PointToPointRotationAndMovement(),
			(MissionBehavior)(object)new RotateSwingCoordinateVersion(),
			(MissionBehavior)(object)new FollowTheCamera(),
			(MissionBehavior)(object)new TeleportCamera(),
			(MissionBehavior)(object)new AgentControllerSwitch(),
			(MissionBehavior)(object)new MyMissionConversationHandler(),
			(MissionBehavior)(object)new FirstScenePreset(),
			(MissionBehavior)(object)new FirstScenePresetCamera()
		})
		{
			if (!(item is AddAdditionalMissionBehaviourView))
			{
				AddMissionBehavior(item);
			}
		}
	}

	private void AddMissionBehavior(MissionBehavior behaviour)
	{
		((MissionBehavior)this).Mission.AddMissionBehavior(behaviour);
	}
}
