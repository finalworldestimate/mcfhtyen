using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;

namespace StoryCamera.CameraMission.SandBox;

public class MyMissionConversationHandler : MissionLogic
{
	public Agent myAgent;

	private const string CenterConversationPointMappingTag = "CenterConversationPoint";

	private MissionMode _oldMissionMode;

	private readonly CharacterObject _teleportNearCharacter;

	private GameEntity _selectedConversationPoint;

	private bool _conversationStarted;

	private bool _teleported;

	private bool _conversationAgentFound;

	private bool _disableStartConversation;

	private Dictionary<string, List<GameEntity>> _conversationPoints;

	private string _customSpawnTag;

	public static MyMissionConversationHandler Current => Mission.Current.GetMissionBehavior<MyMissionConversationHandler>();

	public MissionState State { get; private set; }

	public ConversationManager ConversationManager { get; private set; }

	public bool IsReadyForConversation => ConversationAgent != null && ConversationManager != null && Agent.Main != null && Agent.Main.IsActive();

	public Agent ConversationAgent { get; private set; }

	public MyMissionConversationHandler(CharacterObject teleportNearChar)
	{
		_teleportNearCharacter = teleportNearChar;
		_conversationPoints = new Dictionary<string, List<GameEntity>>();
	}

	public MyMissionConversationHandler()
	{
	}

	public override void OnBehaviorInitialize()
	{
		((MissionBehavior)this).OnBehaviorInitialize();
		CampaignEvents.LocationCharactersSimulatedEvent.AddNonSerializedListener((object)this, (Action)OnLocationCharactersSimulated);
	}

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		if (_teleportNearCharacter != null && (object)agent.Character == _teleportNearCharacter)
		{
			ConversationAgent = agent;
			_conversationAgentFound = true;
		}
	}

	public void SetSpawnArea(CommonArea commonArea)
	{
		_customSpawnTag = ((SettlementArea)commonArea).Tag;
	}

	public void SetSpawnArea(Workshop workshop)
	{
		_customSpawnTag = ((SettlementArea)workshop).Tag;
	}

	public void SetSpawnArea(string customTag)
	{
		_customSpawnTag = customTag;
	}

	private void OnLocationCharactersSimulated()
	{
		if (!_conversationAgentFound)
		{
			return;
		}
		if (FillConversationPointList())
		{
			DetermineSpawnPoint();
			_teleported = TryToTeleportBothToCertainPoints();
			return;
		}
		MissionAgentHandler missionBehavior = ((MissionBehavior)this).Mission.GetMissionBehavior<MissionAgentHandler>();
		if (missionBehavior != null)
		{
			missionBehavior.TeleportTargetAgentNearReferenceAgent(ConversationAgent, Agent.Main, true, false);
		}
	}

	public override void OnMissionTick(float dt)
	{
		((MissionBehavior)this).OnMissionTick(dt);
		if (!IsReadyForConversation)
		{
			return;
		}
		if (!_teleported)
		{
			((MissionBehavior)this).Mission.GetMissionBehavior<MissionAgentHandler>().TeleportTargetAgentNearReferenceAgent(ConversationAgent, Agent.Main, true, false);
			_teleported = true;
		}
		if (_teleportNearCharacter != null && !_conversationStarted)
		{
			StartConversation(ConversationAgent, myAgent, setActionsInstantly: true, isInitialization: true);
			if (ConversationManager.NeedsToActivateForMapConversation && !GameNetwork.IsReplay)
			{
				ConversationManager.BeginConversation();
			}
		}
	}

	private bool TryToTeleportBothToCertainPoints()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ((MissionBehavior)this).Mission.GetMissionBehavior<MissionAgentHandler>() != null;
		bool flag2 = Agent.Main.MountAgent != null;
		WorldFrame val = default(WorldFrame);
		((WorldFrame)(ref val))._002Ector(_selectedConversationPoint.GetGlobalFrame().rotation, new WorldPosition(_selectedConversationPoint.Scene, _selectedConversationPoint.GetGlobalFrame().origin));
		((WorldPosition)(ref val.Origin)).SetVec2(((WorldPosition)(ref val.Origin)).AsVec2 + ((Vec3)(ref val.Rotation.f)).AsVec2 * (flag2 ? 1f : 0.5f));
		WorldFrame val2 = default(WorldFrame);
		((WorldFrame)(ref val2))._002Ector(_selectedConversationPoint.GetGlobalFrame().rotation, new WorldPosition(_selectedConversationPoint.Scene, _selectedConversationPoint.GetGlobalFrame().origin));
		((WorldPosition)(ref val2.Origin)).SetVec2(((WorldPosition)(ref val2.Origin)).AsVec2 - ((Vec3)(ref val2.Rotation.f)).AsVec2 * (flag2 ? 1f : 0.5f));
		Vec3 val3 = default(Vec3);
		((Vec3)(ref val3))._002Ector(((WorldPosition)(ref val.Origin)).AsVec2 - ((WorldPosition)(ref val2.Origin)).AsVec2, 0f, -1f);
		Vec3 val4 = default(Vec3);
		((Vec3)(ref val4))._002Ector(((WorldPosition)(ref val2.Origin)).AsVec2 - ((WorldPosition)(ref val.Origin)).AsVec2, 0f, -1f);
		((Mat3)(ref val.Rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
		ConversationAgent.LookDirection = ((Vec3)(ref val4)).NormalizedCopy();
		ConversationAgent.TeleportToPosition(((WorldPosition)(ref val.Origin)).GetGroundVec3());
		((Mat3)(ref val2.Rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
		if (Agent.Main.MountAgent != null)
		{
			Vec2 val5 = ((Vec3)(ref val4)).AsVec2;
			val5 = ((Vec2)(ref val5)).RightVec();
			Vec3 val6 = ((Vec2)(ref val5)).ToVec3(0f);
			Agent.Main.MountAgent.LookDirection = ((Vec3)(ref val6)).NormalizedCopy();
		}
		((MissionBehavior)this).Mission.MainAgent.LookDirection = ((Vec3)(ref val3)).NormalizedCopy();
		((MissionBehavior)this).Mission.MainAgent.TeleportToPosition(((WorldPosition)(ref val2.Origin)).GetGroundVec3());
		SetConversationAgentAnimations(ConversationAgent);
		WorldPosition origin = val2.Origin;
		((WorldPosition)(ref origin)).SetVec2(((WorldPosition)(ref origin)).AsVec2 - ((Vec3)(ref val2.Rotation.s)).AsVec2 * 2f);
		if (flag)
		{
			foreach (Agent agent in ((MissionBehavior)this).Mission.Agents)
			{
				LocationCharacter val7 = LocationComplex.Current.FindCharacter((IAgent)(object)agent);
				AccompanyingCharacter accompanyingCharacter = PlayerEncounter.LocationEncounter.GetAccompanyingCharacter(val7);
				if (accompanyingCharacter != null && accompanyingCharacter.IsFollowingPlayerAtMissionStart)
				{
					if (agent.MountAgent != null && Agent.Main.MountAgent != null)
					{
						agent.MountAgent.LookDirection = Agent.Main.MountAgent.LookDirection;
					}
					if (accompanyingCharacter.LocationCharacter.Character == _teleportNearCharacter)
					{
						agent.LookDirection = ((Vec3)(ref val4)).NormalizedCopy();
						Agent val8 = agent;
						Vec2 asVec = ((Vec3)(ref val2.Rotation.f)).AsVec2;
						val8.SetMovementDirection(ref asVec);
						agent.TeleportToPosition(((WorldPosition)(ref val.Origin)).GetGroundVec3());
					}
					else
					{
						agent.LookDirection = ((Vec3)(ref val3)).NormalizedCopy();
						Agent val9 = agent;
						Vec2 asVec2 = ((Vec3)(ref val.Rotation.f)).AsVec2;
						val9.SetMovementDirection(ref asVec2);
						agent.TeleportToPosition(((WorldPosition)(ref origin)).GetGroundVec3());
					}
				}
			}
		}
		_teleported = true;
		return true;
	}

	private void SetConversationAgentAnimations(Agent conversationAgent)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		CampaignAgentComponent component = conversationAgent.GetComponent<CampaignAgentComponent>();
		AgentNavigator agentNavigator = component.AgentNavigator;
		AgentBehavior val = ((agentNavigator != null) ? agentNavigator.GetActiveBehavior() : null);
		if (val != null)
		{
			val.IsActive = false;
			component.AgentNavigator.ForceThink(0f);
			conversationAgent.SetActionChannel(0, ActionIndexCache.act_none, false, (ulong)conversationAgent.GetCurrentActionPriority(0), 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			conversationAgent.TickActionChannels(0.1f);
			conversationAgent.AgentVisuals.GetSkeleton().TickAnimationsAndForceUpdate(0.1f, conversationAgent.AgentVisuals.GetGlobalFrame(), true);
		}
	}

	private void OnConversationEnd()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		foreach (IAgent conversationAgent in ConversationManager.ConversationAgents)
		{
			Agent val = (Agent)conversationAgent;
			val.AgentVisuals.SetVisible(true);
			val.AgentVisuals.SetClothComponentKeepStateOfAllMeshes(false);
			Agent mountAgent = val.MountAgent;
			if (mountAgent != null)
			{
				mountAgent.AgentVisuals.SetVisible(true);
			}
		}
		if ((int)((MissionBehavior)this).Mission.Mode == 1)
		{
			((MissionBehavior)this).Mission.SetMissionMode(_oldMissionMode, false);
		}
		if (Agent.Main != null)
		{
			Agent.Main.AgentVisuals.SetVisible(true);
			Agent.Main.AgentVisuals.SetClothComponentKeepStateOfAllMeshes(false);
			if (Agent.Main.MountAgent != null)
			{
				Agent.Main.MountAgent.AgentVisuals.SetVisible(true);
			}
		}
		((MissionBehavior)this).Mission.MainAgentServer.Controller = (ControllerType)2;
		ConversationManager.ConversationEnd -= OnConversationEnd;
	}

	public override void EarlyStart()
	{
		GameState activeState = Game.Current.GameStateManager.ActiveState;
		State = (MissionState)(object)((activeState is MissionState) ? activeState : null);
	}

	protected override void OnEndMission()
	{
		if (ConversationManager != null && ConversationManager.IsConversationInProgress)
		{
			ConversationManager.EndConversation();
		}
		State = null;
		CampaignEvents.LocationCharactersSimulatedEvent.ClearListeners((object)this);
	}

	public override void OnAgentInteraction(Agent userAgent, Agent agent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)Campaign.Current.GameMode == 1 && Game.Current.GameStateManager.ActiveState is MissionState && ((MissionBehavior)this).IsThereAgentAction(userAgent, agent))
		{
			StartConversation(agent, myAgent, setActionsInstantly: false);
		}
	}

	public void StartConversation(Agent agent, Agent myagent, bool setActionsInstantly, bool isInitialization = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		_oldMissionMode = ((MissionBehavior)this).Mission.Mode;
		myAgent = myAgent;
		ConversationManager = Campaign.Current.ConversationManager;
		ConversationManager.SetupAndStartMissionConversation((IAgent)(object)agent, (IAgent)(object)myAgent, setActionsInstantly);
		ConversationManager.ConversationEnd += OnConversationEnd;
		_conversationStarted = true;
		foreach (IAgent conversationAgent in ConversationManager.ConversationAgents)
		{
			Agent val = (Agent)conversationAgent;
			val.ForceAiBehaviorSelection();
			val.AgentVisuals.SetClothComponentKeepStateOfAllMeshes(true);
		}
		((MissionBehavior)this).Mission.MainAgentServer.AgentVisuals.SetClothComponentKeepStateOfAllMeshes(true);
		((MissionBehavior)this).Mission.SetMissionMode((MissionMode)1, setActionsInstantly);
	}

	public override bool IsThereAgentAction(Agent userAgent, Agent otherAgent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if ((int)((MissionBehavior)this).Mission.Mode != 2 && (int)((MissionBehavior)this).Mission.Mode != 3 && (int)((MissionBehavior)this).Mission.Mode != 1 && !_disableStartConversation && otherAgent.IsActive() && !otherAgent.IsEnemyOf(userAgent))
		{
			if (PlayerEncounter.LocationEncounter != null)
			{
				LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
				TownEncounter val = (TownEncounter)(object)((locationEncounter is TownEncounter) ? locationEncounter : null);
				if (val != null && ((LocationEncounter)val).DuelOpponent != null)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public override void OnRenderingStarted()
	{
		ConversationManager = Campaign.Current.ConversationManager;
		if (ConversationManager == null)
		{
			throw new ArgumentNullException("conversationManager");
		}
	}

	public void DisableStartConversation(bool isDisabled)
	{
		_disableStartConversation = isDisabled;
	}

	private bool FillConversationPointList()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		List<GameEntity> list = ((MissionBehavior)this).Mission.Scene.FindEntitiesWithTag("sp_player_conversation").ToList();
		bool result = false;
		if (!Extensions.IsEmpty<GameEntity>((IEnumerable<GameEntity>)list))
		{
			List<AreaMarker> list2 = MBExtensions.FindAllWithType<AreaMarker>((IEnumerable<MissionObject>)((MissionBehavior)this).Mission.ActiveMissionObjects).ToList();
			foreach (GameEntity item in list)
			{
				bool flag = false;
				foreach (AreaMarker item2 in list2)
				{
					if (item2.IsPositionInRange(item.GlobalPosition))
					{
						if (_conversationPoints.ContainsKey(item2.Tag))
						{
							_conversationPoints[item2.Tag].Add(item);
						}
						else
						{
							_conversationPoints.Add(item2.Tag, new List<GameEntity> { item });
						}
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					if (_conversationPoints.ContainsKey("CenterConversationPoint"))
					{
						_conversationPoints["CenterConversationPoint"].Add(item);
						continue;
					}
					_conversationPoints.Add("CenterConversationPoint", new List<GameEntity> { item });
				}
			}
			result = true;
		}
		return result;
	}

	private void DetermineSpawnPoint()
	{
		if (_customSpawnTag != null && _conversationPoints.TryGetValue(_customSpawnTag, out var value))
		{
			_selectedConversationPoint = Extensions.GetRandomElement<GameEntity>((IReadOnlyList<GameEntity>)value);
			return;
		}
		string agentsTag = ConversationAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.SpecialTargetTag;
		if (agentsTag != null)
		{
			List<GameEntity> value2 = _conversationPoints.FirstOrDefault((KeyValuePair<string, List<GameEntity>> x) => agentsTag.Contains(x.Key)).Value;
			_selectedConversationPoint = ((value2 != null) ? Extensions.GetRandomElement<GameEntity>((IReadOnlyList<GameEntity>)value2) : null);
		}
		if ((NativeObject)(object)_selectedConversationPoint == (NativeObject)null)
		{
			_selectedConversationPoint = Extensions.GetRandomElement<GameEntity>((IReadOnlyList<GameEntity>)_conversationPoints["CenterConversationPoint"]);
		}
	}
}
