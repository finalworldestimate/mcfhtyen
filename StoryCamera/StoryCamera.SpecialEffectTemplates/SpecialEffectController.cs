using System.Collections.Generic;
using StoryCamera.Utils;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace StoryCamera.SpecialEffectTemplates;

public class SpecialEffectController : AbstractSpecialEffectTemplate
{
	public override MatrixFrame targetMatrixFrame { get; set; }

	public override Camera controlCamera { get; set; }

	public override Mission controlMission { get; set; }

	public override MissionCameraFadeView cameraFadeViewController { get; set; }

	public override float speed { get; set; }

	public override bool trigger { get; set; } = false;

	public bool trigger2 { get; set; } = false;

	public List<AbstractSpecialEffectTemplateStruct> abstractSpecialEffectTemplateStruct { get; set; } = new List<AbstractSpecialEffectTemplateStruct>();

	public override void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame), float dt = 0f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		this.controlCamera = controlCamera;
		targetMatrixFrame = targetMatrixFrame;
		this.controlMission = controlMission;
		this.speed = speed;
	}

	public override void SpecialEffectLinearControl(params AbstractSpecialEffectTemplateStruct[] AbstractSpecialEffectTemplateStructs)
	{
		Camera val = controlCamera;
		foreach (AbstractSpecialEffectTemplateStruct item in AbstractSpecialEffectTemplateStructs)
		{
			abstractSpecialEffectTemplateStruct.Add(item);
		}
		trigger = true;
	}

	public override void OnMissionScreenTick(float dt)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		((MissionView)this).OnMissionScreenTick(dt);
		if (trigger && trigger2 && !abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.trigger)
		{
			abstractSpecialEffectTemplateStruct.Remove(abstractSpecialEffectTemplateStruct[0]);
			if (abstractSpecialEffectTemplateStruct.Count == 0)
			{
				trigger = false;
				trigger2 = false;
			}
		}
		if (trigger && !abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.trigger)
		{
			Camera val = controlCamera;
			switch ((int)abstractSpecialEffectTemplateStruct[0].attributeStruct.useBool)
			{
			case 1:
			{
				MatrixFrame OriginalPosition = abstractSpecialEffectTemplateStruct[0].attributeStruct.originalPosition;
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.Targe(ref OriginalPosition, abstractSpecialEffectTemplateStruct[0].attributeStruct.movingDistanceORradian, abstractSpecialEffectTemplateStruct[0].attributeStruct.typeEnum);
				break;
			}
			case 2:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.SpecialEffectOperation(ref val, controlMission, abstractSpecialEffectTemplateStruct[0].attributeStruct.speed);
				break;
			case 4:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.SpecialEffectOperation(ref val, abstractSpecialEffectTemplateStruct[0].attributeStruct.missionScreen, controlMission, abstractSpecialEffectTemplateStruct[0].attributeStruct.speed, abstractSpecialEffectTemplateStruct[0].attributeStruct.targetMatrixFramee);
				break;
			case 5:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.SpecialEffectOperation(ref val, controlMission, abstractSpecialEffectTemplateStruct[0].attributeStruct.speed, abstractSpecialEffectTemplateStruct[0].attributeStruct.targetMat3);
				break;
			case 6:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.SpecialEffectOperation(ref val, controlMission, abstractSpecialEffectTemplateStruct[0].attributeStruct.fadeOutTime, abstractSpecialEffectTemplateStruct[0].attributeStruct.blackTime, abstractSpecialEffectTemplateStruct[0].attributeStruct.fadeInTime);
				break;
			case 7:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.SpecialEffectOperation(ref val, controlMission, abstractSpecialEffectTemplateStruct[0].attributeStruct.speed, abstractSpecialEffectTemplateStruct[0].attributeStruct.targetVec3);
				break;
			case 8:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.Targe(abstractSpecialEffectTemplateStruct[0].attributeStruct.targetVec3, abstractSpecialEffectTemplateStruct[0].attributeStruct.targetMat3);
				break;
			case 9:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.Targe(abstractSpecialEffectTemplateStruct[0].attributeStruct.targetVec3);
				break;
			case 10:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.SpecialEffectOperation(ref val, abstractSpecialEffectTemplateStruct[0].attributeStruct.agent, abstractSpecialEffectTemplateStruct[0].attributeStruct.distance, abstractSpecialEffectTemplateStruct[0].attributeStruct.time, abstractSpecialEffectTemplateStruct[0].attributeStruct.radianS, abstractSpecialEffectTemplateStruct[0].attributeStruct.radianF, abstractSpecialEffectTemplateStruct[0].attributeStruct.radianU);
				break;
			case 11:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.AgentControllers(abstractSpecialEffectTemplateStruct[0].attributeStruct.agent, abstractSpecialEffectTemplateStruct[0].attributeStruct.controllerType);
				break;
			case 12:
				abstractSpecialEffectTemplateStruct[0].attributeStruct.abstractSpecialEffectTemplate.Targe(abstractSpecialEffectTemplateStruct[0].attributeStruct.targetMat3);
				break;
			}
			trigger2 = true;
		}
	}
}
