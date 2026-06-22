using System.Collections.Generic;
using QuestSystem.QuestManager;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.QuestMissionLogic;

internal class SelfSettlementMission : MissionLogic
{
	public override void EarlyStart()
	{
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "player_settlement")
		{
			bool flag = Mission.Current.Scene.TimeOfDay >= 21f || Mission.Current.Scene.TimeOfDay < 4f;
			if (!(QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 5 && flag))
			{
				AddSpawnNPC1();
				AddSpawnNPC2();
				AddSpawnNPC3();
				AddSpawnNPC4();
				AddSpawnVillager();
				AddSpawnNPC7();
				AddSpawnNPC8();
				AddSpawnNPC9();
				AddSpawnNPC10();
				AddSpawnItem1();
				AddSpawnItem3();
			}
		}
		if (Mission.Current.SceneName == "player_test_lordshall")
		{
			if (QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState > 0)
			{
				AddSpawnNPC5();
			}
			if (QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 1)
			{
				AddSpawnNPCTemp6();
			}
			if (QuestWiseSage.questWiseSage != null && (QuestWiseSage.questWiseSage.QuestState == 4 || QuestWiseSage.questWiseSage.QuestState == 5))
			{
				AddSpawnNPCTemp7();
			}
		}
	}

	public override void AfterStart()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		if (Agent.Main != null)
		{
			Agent.Main.ToggleInvulnerable();
		}
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "player_settlement")
		{
			foreach (Agent allAgent in Mission.Current.AllAgents)
			{
				if (allAgent.IsHuman)
				{
					allAgent.ToggleInvulnerable();
				}
			}
			bool flag = Mission.Current.Scene.TimeOfDay >= 21f || Mission.Current.Scene.TimeOfDay < 4f;
			if (QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 5 && flag)
			{
				TextObject val = new TextObject("{=strSikaInformationMessage026}Now it's time, you can find navi near the fire place I find the statue.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
				AddSpawnNPCForBlueIce1();
				AddSpawnNPCForBlueIce2();
			}
		}
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "sika_scene_gather")
		{
			AddSpawnResourceNPC();
		}
		else if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "selfsettlement_resource")
		{
			AddSpawnResourceNPCAfter();
		}
	}

	private void AddSpawnNPCForBlueIce1()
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
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_questnight_girl");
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
		frame.origin = new Vec3(359.825f, 256.087f, 5.31f, -1f);
		frame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
		Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(true);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}

	private void AddSpawnNPCForBlueIce2()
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
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_questnight_boy");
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
		frame.origin = new Vec3(364.968f, 254.593f, 5.31f, -1f);
		frame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
		Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}

	private void AddSpawnNPCTemp6()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_lordshall");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_leader");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "self_adviser_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_sika_leader"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPCTemp7()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_lordshall");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_knight_derian");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "self_adviser_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("sika_knight_derian"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC5()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_lordshall");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_army_adviser");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "self_adviser_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_army_adviser"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnResourceNPC()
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
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_gatherer");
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
		frame.origin = new Vec3(91.308f, 155.395f, 25.061f, -1f);
		frame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
		Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}

	private void AddSpawnResourceNPCAfter()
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
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_gatherer");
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
		frame.origin = new Vec3(369f, 370f, 25.061f, -1f);
		frame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
		Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		if ((object)agent.Character == CharacterObject.PlayerCharacter && Mission.Current.SceneName == "player_settlement")
		{
			AddSpawnPet();
		}
	}

	public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("perfab_custom_grain") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState > 2)
		{
			TextObject val = new TextObject("{=strSikaInformationMessage023}You gain one sack of grain.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
			MobileParty.MainParty.ItemRoster.AddToCounts(DefaultItems.Grain, 1);
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState++;
			userAgent.HandleStopUsingAction();
			usedObject.IsDisabledForPlayers = true;
			((ScriptComponentBehavior)usedObject).GameEntity.Root.Remove(1);
			if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 8)
			{
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
			}
		}
		else if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("perfab_custom_carving"))
		{
			TextObject val2 = new TextObject("{=strSikaInformationMessage024}This must be the statue Navi talking about. Go back and talk to him.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), new Color(0f, 1f, 0f, 1f)));
			userAgent.HandleStopUsingAction();
			usedObject.IsDisabledForPlayers = true;
			((ScriptComponentBehavior)usedObject).GameEntity.Root.Remove(1);
			QuestBlueIce.questBlueIce.QuestState = 4;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
		}
	}

	public static void AddSpawnItem1()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame val6 = default(MatrixFrame);
		MatrixFrame val3 = default(MatrixFrame);
		MatrixFrame val = default(MatrixFrame);
		switch (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState)
		{
		case 3:
		{
			MatrixFrame val10 = MatrixFrame.Identity;
			val10.origin = new Vec3(574.151f, 191.934f, 19.611f, -1f);
			val10.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val15 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val10);
			val6 = MatrixFrame.Identity;
			val6.origin = new Vec3(572.785f, 191.595f, 19.477f, -1f);
			val6.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val16 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val6);
			val3 = MatrixFrame.Identity;
			val3.origin = new Vec3(571.789f, 190.885f, 19.426f, -1f);
			val3.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val17 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val3);
			val = MatrixFrame.Identity;
			val.origin = new Vec3(571.824f, 191.997f, 19.326f, -1f);
			val.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val18 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val);
			MatrixFrame identity11 = MatrixFrame.Identity;
			identity11.origin = new Vec3(573.475f, 192.401f, 19.541f, -1f);
			identity11.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val19 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", identity11);
			break;
		}
		case 4:
		{
			MatrixFrame identity7 = MatrixFrame.Identity;
			MatrixFrame val10 = default(MatrixFrame);
			val10.origin = new Vec3(574.151f, 191.934f, 19.611f, -1f);
			val10.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val11 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val10);
			MatrixFrame identity8 = MatrixFrame.Identity;
			val6.origin = new Vec3(572.785f, 191.595f, 19.477f, -1f);
			val6.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val12 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val6);
			MatrixFrame identity9 = MatrixFrame.Identity;
			val3.origin = new Vec3(571.789f, 190.885f, 19.426f, -1f);
			val3.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val13 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val3);
			MatrixFrame identity10 = MatrixFrame.Identity;
			val.origin = new Vec3(571.824f, 191.997f, 19.326f, -1f);
			val.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val14 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val);
			break;
		}
		case 5:
		{
			MatrixFrame identity4 = MatrixFrame.Identity;
			val6.origin = new Vec3(572.785f, 191.595f, 19.477f, -1f);
			val6.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val7 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val6);
			MatrixFrame identity5 = MatrixFrame.Identity;
			val3.origin = new Vec3(571.789f, 190.885f, 19.426f, -1f);
			val3.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val8 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val3);
			MatrixFrame identity6 = MatrixFrame.Identity;
			val.origin = new Vec3(571.824f, 191.997f, 19.326f, -1f);
			val.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val9 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val);
			break;
		}
		case 6:
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			val3.origin = new Vec3(571.789f, 190.885f, 19.426f, -1f);
			val3.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val4 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val3);
			MatrixFrame identity3 = MatrixFrame.Identity;
			val.origin = new Vec3(571.824f, 191.997f, 19.326f, -1f);
			val.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val5 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val);
			break;
		}
		case 7:
		{
			MatrixFrame identity = MatrixFrame.Identity;
			val.origin = new Vec3(571.824f, 191.997f, 19.326f, -1f);
			val.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val2 = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_grain", val);
			break;
		}
		}
	}

	private void AddSpawnItem2()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		if (QuestPlayerHouse.questPlayerHouse == null)
		{
			QuestPlayerHouse.questPlayerHouse = new QuestPlayerHouse("QuestPlayerHouse1", null, CampaignTime.YearsFromNow(100f), 100);
			QuestPlayerHouse.questPlayerHouse.QuestState = 0;
			QuestPlayerHouse.questPlayerHouse.QuestItems = new Dictionary<int, bool>();
			for (int i = 1; i < 11; i++)
			{
				QuestPlayerHouse.questPlayerHouse.QuestItems.Add(i, value: false);
			}
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[1])
		{
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = new Vec3(243.774f, 250.46f, 1.161f, -1f);
			identity.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[2])
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.origin = new Vec3(201.866f, 258.9f, 1.447f, -1f);
			identity2.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[3])
		{
			MatrixFrame identity3 = MatrixFrame.Identity;
			identity3.origin = new Vec3(210.098f, 288.317f, 1.035f, -1f);
			identity3.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[4])
		{
			MatrixFrame identity4 = MatrixFrame.Identity;
			identity4.origin = new Vec3(237.769f, 262.796f, 0.22f, -1f);
			identity4.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[5])
		{
			MatrixFrame identity5 = MatrixFrame.Identity;
			identity5.origin = new Vec3(219.46f, 241.8f, 11.392f, -1f);
			identity5.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[6])
		{
			MatrixFrame identity6 = MatrixFrame.Identity;
			identity6.origin = new Vec3(232.874f, 270.035f, 11.392f, -1f);
			identity6.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[7])
		{
			MatrixFrame identity7 = MatrixFrame.Identity;
			identity7.origin = new Vec3(231.061f, 292.021f, 11.392f, -1f);
			identity7.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[8])
		{
			MatrixFrame identity8 = MatrixFrame.Identity;
			identity8.origin = new Vec3(236.263f, 263.242f, 10.615f, -1f);
			identity8.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[9])
		{
			MatrixFrame identity9 = MatrixFrame.Identity;
			identity9.origin = new Vec3(226.971f, 240.904f, 10.559f, -1f);
			identity9.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
		if (!QuestPlayerHouse.questPlayerHouse.QuestItems[10])
		{
			MatrixFrame identity10 = MatrixFrame.Identity;
			identity10.origin = new Vec3(229.562f, 268.519f, 11.69f, -1f);
			identity10.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
		}
	}

	public static void AddSpawnItem3()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (QuestBlueIce.questBlueIce.QuestState == 3)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = new Vec3(375f, 229f, 4.2f, -1f);
			identity.rotation = new Mat3(0.98f, 0.194f, 0f, -0.194f, 0.98f, 0f, 0f, 0f, 1f);
			GameEntity val = GameEntity.Instantiate(Mission.Current.Scene, "perfab_custom_carving", identity);
		}
	}

	private void AddSpawnNPC1()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_leader");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "sika_leader_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_sika_leader"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC2()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("slave_sally");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "slave_sally_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("slave_sally"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC3()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement == null || SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState <= 12)
		{
			return;
		}
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_village_trader");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "self_trader_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_village_trader"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC4()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		if (QuestWiseSage.questWiseSage == null || QuestWiseSage.questWiseSage.QuestState != 0)
		{
			return;
		}
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_army_adviser");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "self_adviser_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_army_adviser"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC7()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		bool flag = true;
		bool flag2 = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_villager_betray");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_sika_villager_betray"))
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC8()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		bool flag = true;
		bool flag2 = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_villager_girl");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddQuestCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_sika_villager_girl"))
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC9()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		bool flag = true;
		bool flag2 = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_villager_boy");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddQuestCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_sika_villager_boy"))
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC10()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		if (QuestBanditXiang.questBanditXiang == null || QuestBanditXiang.questBanditXiang.QuestState != 5)
		{
			return;
		}
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_village_protecter");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_village_protecter"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnVillager()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected O, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("sika_villager"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_child_girl_001");
			AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val4 = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_teenager_girl_001");
			AgentData val5 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val4, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager2 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val6 = new LocationCharacter(val5, new AddBehaviorsDelegate(agentBehaviorManager2.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val7 = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_adult_female_001");
			AgentData val8 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val7, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager3 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val9 = new LocationCharacter(val8, new AddBehaviorsDelegate(agentBehaviorManager3.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val10 = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_child_boy_001");
			AgentData val11 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val10, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager4 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val12 = new LocationCharacter(val11, new AddBehaviorsDelegate(agentBehaviorManager4.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val13 = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_teenager_boy_001");
			AgentData val14 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val13, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager5 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val15 = new LocationCharacter(val14, new AddBehaviorsDelegate(agentBehaviorManager5.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val16 = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_adult_male_001");
			AgentData val17 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager6 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val18 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager6.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			locationWithId.AddCharacter(val3);
			locationWithId.AddCharacter(val6);
			locationWithId.AddCharacter(val9);
			locationWithId.AddCharacter(val12);
			locationWithId.AddCharacter(val15);
			locationWithId.AddCharacter(val18);
		}
	}

	public static void AddSpawnPet()
	{
	}
}
