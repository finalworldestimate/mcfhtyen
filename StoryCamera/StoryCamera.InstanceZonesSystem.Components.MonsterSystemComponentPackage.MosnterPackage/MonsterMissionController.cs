using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

internal class MonsterMissionController : MissionLogic, IMissionBehavior
{
	public override void OnObjectStoppedBeingUsed(Agent userAgent, UsableMissionObject usedObject)
	{
		userAgent.SetScriptedFlags((AIScriptedFrameFlags)2);
	}

	public override void OnAgentAlarmedStateChanged(Agent agent, AIStateFlag flag)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		bool flag2 = (int)flag == 2;
		if (flag2 || (int)flag == 1)
		{
			if (agent.IsUsingGameObject)
			{
				agent.StopUsingGameObject(true, true, false);
			}
			else
			{
				agent.DisableScriptedMovement();
				HumanAIComponent humanAIComponent = agent.HumanAIComponent;
				if (humanAIComponent != null && humanAIComponent.IsMovingTo)
				{
					AgentComponentExtensions.AIMoveToGameObjectDisable(agent);
					Formation formation = agent.Formation;
					if (formation != null)
					{
						formation.Team.DetachmentManager.RemoveScoresOfAgentFromDetachments(agent);
					}
				}
			}
		}
		else if ((int)flag == 0)
		{
			agent.TryToSheathWeaponInHand((HandIndex)0, (WeaponWieldActionType)0);
		}
		if (flag2)
		{
			agent.SetWantsToYell();
		}
	}
}
