using System.Collections.Generic;
using QuestSystem.QuestManager;
using SandBox;
using SandBox.Missions.MissionLogics;
using StoryCamera.DialogBox.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.QuestMissionLogic;

public class QuestElinVillageLogic : MissionLogic
{
	private bool IsInitialization = false;

	public override void EarlyStart()
	{
		AddSpawnNPC1();
		AddSpawnNPC4();
		AddSpawnVillager();
	}

	public override void AfterStart()
	{
		if (Mission.Current == null || Mission.Current.SceneName == "Levente_Theloserin")
		{
		}
		if (Agent.Main != null)
		{
			Agent.Main.ToggleInvulnerable();
		}
	}

	public override void OnMissionTick(float dt)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		if (!IsInitialization && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 5)
		{
			IsInitialization = true;
			Agent.Main.Controller = (ControllerType)1;
			CharacterObject announcerCharacter = CharacterObject.Find("story_elin_leader_daughter");
			CharacterObject announcerCharacter2 = CharacterObject.Find("story_witch_apprentice");
			CharacterObject announcerCharacter3 = CharacterObject.Find("sika_knight_derian");
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkElinLeaderDaughter1201}Welcome to Elin's Settlement!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkElinLeaderDaughter1202}Wow, it's so beautiful here.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkElinLeaderDaughter1203}Indeed, it deserves to be the settlement of the Elin.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter3);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkElinLeaderDaughter1204}Of course! Our Elin people have lived here for generations, which is our proudest place.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkElinLeaderDaughter1205}Who should we go to now?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkElinLeaderDaughter1206}Go to the village and find Geliran. She should have finished reporting to my mother.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter, "", dialogBoxEnds);
		}
	}

	private void dialogBoxEnds(bool IsComplete)
	{
		Agent.Main.Controller = (ControllerType)2;
		QuestElinVillage.questElinVillage.QuestState = 6;
		QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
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
		Location locationWithId = LocationComplex.Current.GetLocationWithId("settlment_elf_village");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_elin_leader");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "story_elin_leader", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_elin_leader"))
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
		Location locationWithId = LocationComplex.Current.GetLocationWithId("settlment_elf_village");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_elin_guard_captain");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "story_elin_guard_captain", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_elin_guard_captain"))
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
		Location locationWithId = LocationComplex.Current.GetLocationWithId("settlment_elf_village");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_elin_scout");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "story_elin_scout", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_elin_scout"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnElinScoutNPCAfter()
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
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_elin_scout");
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
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = new Vec3(637f, 762f, 54f, -1f);
		identity.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref identity.origin);
		Vec2 val7 = ((Vec3)(ref identity.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}

	private void AddSpawnElinCaptainNPCAfter()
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
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_elin_guard_captain");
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
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = new Vec3(432f, 707f, 51f, -1f);
		identity.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref identity.origin);
		Vec2 val7 = ((Vec3)(ref identity.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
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
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Expected O, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected O, but got Unknown
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected O, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Expected O, but got Unknown
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected O, but got Unknown
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected O, but got Unknown
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Expected O, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Expected O, but got Unknown
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Expected O, but got Unknown
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected O, but got Unknown
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Expected O, but got Unknown
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Expected O, but got Unknown
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Expected O, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Expected O, but got Unknown
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Expected O, but got Unknown
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Expected O, but got Unknown
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Expected O, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Expected O, but got Unknown
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Expected O, but got Unknown
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("settlment_elf_village");
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("sika_villager"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_male_001");
			AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val4 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_male_002");
			AgentData val5 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val4, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager2 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val6 = new LocationCharacter(val5, new AddBehaviorsDelegate(agentBehaviorManager2.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val7 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_male_003");
			AgentData val8 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val7, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager3 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val9 = new LocationCharacter(val8, new AddBehaviorsDelegate(agentBehaviorManager3.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val10 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_male_004");
			AgentData val11 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val10, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager4 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val12 = new LocationCharacter(val11, new AddBehaviorsDelegate(agentBehaviorManager4.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val13 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_female_001");
			AgentData val14 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val13, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager5 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val15 = new LocationCharacter(val14, new AddBehaviorsDelegate(agentBehaviorManager5.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val16 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_female_002");
			AgentData val17 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager6 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val18 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager6.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val19 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_female_003");
			AgentData val20 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager7 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val21 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager7.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val22 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_female_004");
			AgentData val23 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager8 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val24 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager8.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val25 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_adult_female_005");
			AgentData val26 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager9 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val27 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager9.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val28 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_teenager_boy_001");
			AgentData val29 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager10 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val30 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager10.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val31 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_teenager_boy_002");
			AgentData val32 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager11 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val33 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager11.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val34 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_teenager_girl_001");
			AgentData val35 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager12 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val36 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager12.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			CharacterObject val37 = Game.Current.ObjectManager.GetObject<CharacterObject>("elin_villager_teenager_girl_002");
			AgentData val38 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val16, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager13 = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val39 = new LocationCharacter(val17, new AddBehaviorsDelegate(agentBehaviorManager13.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, false, true);
			locationWithId.AddCharacter(val3);
			locationWithId.AddCharacter(val6);
			locationWithId.AddCharacter(val9);
			locationWithId.AddCharacter(val12);
			locationWithId.AddCharacter(val15);
			locationWithId.AddCharacter(val18);
			locationWithId.AddCharacter(val21);
			locationWithId.AddCharacter(val24);
			locationWithId.AddCharacter(val27);
			locationWithId.AddCharacter(val30);
			locationWithId.AddCharacter(val33);
			locationWithId.AddCharacter(val36);
			locationWithId.AddCharacter(val39);
		}
	}
}
