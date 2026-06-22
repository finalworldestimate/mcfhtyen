using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TheLandOfSika.CustomMissionLogic;

internal class SikaKnightHallMissionLogic : MissionLogic
{
	public override void AfterStart()
	{
		if (Mission.Current.SceneName == "sikaknighthall")
		{
			AddSpawnSikaHallNPC();
		}
	}

	private void AddSpawnSikaHallNPC()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected I4, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_resource");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_knighthall_envoy");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddQuestCharacterBehaviors), "sika_resource_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		Team val4 = Team.Invalid;
		CharacterRelations characterRelation = val3.CharacterRelation;
		CharacterRelations val5 = characterRelation;
		switch ((int)val5)
		{
		case 0:
			val4 = Team.Invalid;
			break;
		case 1:
			val4 = ((MissionBehavior)this).Mission.PlayerAllyTeam;
			break;
		case 2:
			val4 = ((MissionBehavior)this).Mission.PlayerEnemyTeam;
			break;
		}
		MatrixFrame frame = Agent.Main.Frame;
		frame.origin = new Vec3(16f, 108f, 1f, -1f);
		frame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
		Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
		if (Agent.Main != null)
		{
			val9.SetLookAgent(Agent.Main);
		}
	}
}
