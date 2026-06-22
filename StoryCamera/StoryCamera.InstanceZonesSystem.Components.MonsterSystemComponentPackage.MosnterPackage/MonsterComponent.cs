using SandBox;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

internal class MonsterComponent : AgentComponent
{
	public InstanceZonesMonster InstanceZonesMonster { get; set; }

	private MonsterComponent(Agent agent)
		: base(agent)
	{
	}

	public MonsterComponent(Agent agent, InstanceZonesMonster instanceZonesMonster)
		: base(agent)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		InstanceZonesMonster = instanceZonesMonster;
		if (base.Agent.GetComponent<BossMonsterComponent>() == null)
		{
			base.Agent.SetWatchState((WatchState)0);
			AgentFlag agentFlags = base.Agent.GetAgentFlags();
			base.Agent.SetAgentFlags((AgentFlag)((agentFlags | 0x10000) & -1048577));
			base.Agent.GetComponent<CampaignAgentComponent>().CreateAgentNavigator();
		}
	}

	public override void OnHit(Agent affectorAgent, int damage, in MissionWeapon affectorWeapon)
	{
		base.Agent.SetWatchState((WatchState)2);
	}

	public bool LookAgent(Vec3 Position, Vec3 Direction2)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Vec3.DotProduct(((Vec3)(ref Direction2)).NormalizedCopy(), ((Vec3)(ref Position)).NormalizedCopy()) > 0f)
		{
			return true;
		}
		return false;
	}

	public bool LookAgent(Mat3 Direction, Mat3 Direction2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		return LookAgent(Direction.s, Direction2.s) && LookAgent(Direction.f, Direction2.f) && LookAgent(Direction.u, Direction2.u);
	}

	public bool LookAgent(Agent agent, Agent agent2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Vec3 direction = agent2.Position - agent.Position;
		if (MathF.Abs(agent.LookFrame.origin.y - agent2.LookFrame.origin.y) <= 20f && MathF.Abs(agent.LookFrame.origin.x - agent2.LookFrame.origin.x) <= 20f)
		{
			if (LookAgent(agent.Position, direction))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public override void OnTickAsAI(float dt)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		bool flag = (int)base.Agent.AIStateFlags == 2;
		if (flag || ((int)base.Agent.AIStateFlags == 1 && !base.Agent.HumanAIComponent.IsMovingTo))
		{
			if (base.Agent.IsUsingGameObject)
			{
				base.Agent.StopUsingGameObject(true, true, false);
			}
			else
			{
				base.Agent.DisableScriptedMovement();
				HumanAIComponent humanAIComponent = base.Agent.HumanAIComponent;
				if (humanAIComponent != null && humanAIComponent.IsMovingTo)
				{
					AgentComponentExtensions.AIMoveToGameObjectDisable(base.Agent);
					Formation formation = base.Agent.Formation;
					if (formation != null)
					{
						formation.Team.DetachmentManager.RemoveScoresOfAgentFromDetachments(base.Agent);
					}
				}
			}
		}
		else if ((int)base.Agent.AIStateFlags == 0)
		{
			base.Agent.TryToSheathWeaponInHand((HandIndex)0, (WeaponWieldActionType)0);
		}
		if (!flag)
		{
		}
	}
}
