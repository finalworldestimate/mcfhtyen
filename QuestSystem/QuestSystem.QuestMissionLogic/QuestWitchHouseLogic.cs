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

namespace QuestSystem.QuestMissionLogic;

public class QuestWitchHouseLogic : MissionLogic
{
	private bool IsInitialization = false;

	public override void AfterStart()
	{
		if (Mission.Current != null && Mission.Current.SceneName == "witch_house" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 4)
		{
			AddSpawnWitchGirlNPCAfter();
		}
	}

	private void AddSpawnWitchGirlNPCAfter()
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
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_witch_apprentice");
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
		identity.origin = new Vec3(83f, 61f, 6.14f, -1f);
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

	public override void OnMissionTick(float dt)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		if (!IsInitialization && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 4)
		{
			IsInitialization = true;
			Agent.Main.TeleportToPosition(new Vec3(92f, 60f, 6.5f, -1f));
			Agent.Main.Controller = (ControllerType)1;
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkWitchStudent1201}Am I dead? Or? What happened?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkWitchStudent1202}There is some noise outside the door. It's better to go out and see what's going on.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)CharacterObject.PlayerCharacter, "", dialogBoxEnds);
		}
	}

	private void dialogBoxEnds(bool IsComplete)
	{
		if (QuestMysteriousWitch.questMysteriousWitch.QuestState == 4)
		{
			Agent.Main.Controller = (ControllerType)2;
			QuestMysteriousWitch.questMysteriousWitch.QuestState = 5;
			QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
		}
	}

	public override InquiryData OnEndMissionRequest(out bool canLeave)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 6)
		{
			canLeave = true;
		}
		else
		{
			canLeave = false;
			TextObject val = new TextObject("{=strReminderBanner1001}Find out what happened first.", (Dictionary<string, object>)null);
			MBInformationManager.AddQuickInformation(val, 0, (BasicCharacterObject)null, "");
		}
		return null;
	}
}
