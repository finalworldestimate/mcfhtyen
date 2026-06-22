using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Helpers;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using SettlementSelfBuild.SettlementMissionLogic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;
using TaleWorlds.ObjectSystem;

namespace SettlementSelfBuild.Utils;

[MissionManager]
public static class SelfSettlementMissionMethod
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static InitializeMissionBehaviorsDelegate _003C_003E9__1_0;

		public static InitializeMissionBehaviorsDelegate _003C_003E9__2_0;

		internal IEnumerable<MissionBehavior> _003COpenSikaCampMission_003Eb__1_0(Mission mission)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			return (IEnumerable<MissionBehavior>)(object)new MissionBehavior[6]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new MissionConversationLogic(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new newMissionController()
			};
		}

		internal IEnumerable<MissionBehavior> _003COpenSikaSpecialBattleMission_003Eb__2_0(Mission mission)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			return (IEnumerable<MissionBehavior>)(object)new MissionBehavior[5]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new SpecialBattleMissionController()
			};
		}
	}

	[MissionMethod]
	public static Mission OpenSelfSettlementCenterMission(string scene, Location location = null, CharacterObject talkToChar = null, string sceneLevels = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		return MissionState.OpenNew("SelfSettlementCenter", SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, sceneLevels, false, (DecalAtlasGroup)0), (InitializeMissionBehaviorsDelegate)((Mission mission) => (IEnumerable<MissionBehavior>)(object)new MissionBehavior[24]
		{
			(MissionBehavior)new MissionOptionsComponent(),
			(MissionBehavior)new CampaignMissionComponent(),
			(MissionBehavior)new MissionBasicTeamLogic(),
			(MissionBehavior)new NotableSpawnPointHandler(),
			(MissionBehavior)new BasicLeaveMissionLogic(),
			(MissionBehavior)new LeaveMissionLogic(),
			(MissionBehavior)new MissionAgentLookHandler(),
			(MissionBehavior)new SandBoxMissionHandler(),
			(MissionBehavior)new MissionConversationLogic(talkToChar),
			(MissionBehavior)new MissionFightHandler(),
			(MissionBehavior)new MissionAgentHandler(location, (string)null),
			(MissionBehavior)new MissionAlleyHandler(),
			(MissionBehavior)new HeroSkillHandler(),
			(MissionBehavior)new MissionFacialAnimationHandler(),
			(MissionBehavior)new MissionAgentPanicHandler(),
			(MissionBehavior)new BattleAgentLogic(),
			(MissionBehavior)new MountAgentLogic(),
			(MissionBehavior)new MissionCrimeHandler(),
			(MissionBehavior)new MissionDebugHandler(),
			(MissionBehavior)new MissionHardBorderPlacer(),
			(MissionBehavior)new MissionBoundaryPlacer(),
			(MissionBehavior)new EquipmentControllerLeaveLogic(),
			(MissionBehavior)new MissionBoundaryCrossingHandler(),
			(MissionBehavior)new VisualTrackerMissionBehavior()
		}), true, true);
	}

	[MissionMethod]
	public static Mission OpenSikaCampMission(string scene)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		BasicCharacterObject val = (BasicCharacterObject)(object)CharacterObject.Find("story_sika_knight_leader");
		CustomBattleCombatant val2 = new CustomBattleCombatant(new TextObject("问问", (Dictionary<string, object>)null), Extensions.GetRandomElement<BasicCultureObject>((IReadOnlyList<BasicCultureObject>)MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()), Banner.CreateRandomBanner());
		CustomBattleCombatant val3 = new CustomBattleCombatant(new TextObject("算是", (Dictionary<string, object>)null), Extensions.GetRandomElement<BasicCultureObject>((IReadOnlyList<BasicCultureObject>)MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()), Banner.CreateRandomBanner());
		val2.AddCharacter(val, 1);
		val2.AddCharacter((BasicCharacterObject)(object)CharacterObject.PlayerCharacter, 1);
		val3.AddCharacter(val, 1);
		val2.SetGeneral(val);
		val3.SetGeneral(val);
		val2.Side = (BattleSideEnum)1;
		val3.Side = (BattleSideEnum)0;
		BattleSideEnum side = val2.Side;
		bool flag = (int)side == 1;
		IMissionTroopSupplier[] array = (IMissionTroopSupplier[])(object)new IMissionTroopSupplier[2];
		CustomBattleTroopSupplier val4 = new CustomBattleTroopSupplier(val2, true, true, (Func<BasicCharacterObject, bool>)null);
		array[val2.Side] = (IMissionTroopSupplier)(object)val4;
		CustomBattleTroopSupplier val5 = new CustomBattleTroopSupplier(val3, false, false, (Func<BasicCharacterObject, bool>)null);
		array[val3.Side] = (IMissionTroopSupplier)(object)val5;
		MissionInitializerRecord val6 = SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "1", false, (DecalAtlasGroup)0);
		object obj = _003C_003Ec._003C_003E9__1_0;
		if (obj == null)
		{
			InitializeMissionBehaviorsDelegate val7 = (Mission mission) => (IEnumerable<MissionBehavior>)(object)new MissionBehavior[6]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new MissionConversationLogic(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new newMissionController()
			};
			_003C_003Ec._003C_003E9__1_0 = val7;
			obj = (object)val7;
		}
		return MissionState.OpenNew("SepcialMission", val6, (InitializeMissionBehaviorsDelegate)obj, true, false);
	}

	[MissionMethod]
	public static Mission OpenSikaSpecialBattleMission(string scene)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		BasicCharacterObject val = (BasicCharacterObject)(object)CharacterObject.Find("story_sika_knight_leader");
		CustomBattleCombatant val2 = new CustomBattleCombatant(new TextObject("问问", (Dictionary<string, object>)null), Extensions.GetRandomElement<BasicCultureObject>((IReadOnlyList<BasicCultureObject>)MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()), Banner.CreateRandomBanner());
		CustomBattleCombatant val3 = new CustomBattleCombatant(new TextObject("算是", (Dictionary<string, object>)null), Extensions.GetRandomElement<BasicCultureObject>((IReadOnlyList<BasicCultureObject>)MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>()), Banner.CreateRandomBanner());
		val2.AddCharacter(val, 1);
		val2.AddCharacter((BasicCharacterObject)(object)CharacterObject.PlayerCharacter, 1);
		val3.AddCharacter(val, 1);
		val2.SetGeneral(val);
		val3.SetGeneral(val);
		val2.Side = (BattleSideEnum)1;
		val3.Side = (BattleSideEnum)0;
		BattleSideEnum side = val2.Side;
		bool flag = (int)side == 1;
		IMissionTroopSupplier[] array = (IMissionTroopSupplier[])(object)new IMissionTroopSupplier[2];
		CustomBattleTroopSupplier val4 = new CustomBattleTroopSupplier(val2, true, true, (Func<BasicCharacterObject, bool>)null);
		array[val2.Side] = (IMissionTroopSupplier)(object)val4;
		CustomBattleTroopSupplier val5 = new CustomBattleTroopSupplier(val3, false, false, (Func<BasicCharacterObject, bool>)null);
		array[val3.Side] = (IMissionTroopSupplier)(object)val5;
		MissionInitializerRecord val6 = SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "1", false, (DecalAtlasGroup)0);
		object obj = _003C_003Ec._003C_003E9__2_0;
		if (obj == null)
		{
			InitializeMissionBehaviorsDelegate val7 = (Mission mission) => (IEnumerable<MissionBehavior>)(object)new MissionBehavior[5]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new SpecialBattleMissionController()
			};
			_003C_003Ec._003C_003E9__2_0 = val7;
			obj = (object)val7;
		}
		return MissionState.OpenNew("battle", val6, (InitializeMissionBehaviorsDelegate)obj, true, false);
	}

	private static AtmosphereInfo CreateAtmosphereInfoForMission(string seasonId, int timeOfDay)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("spring", 0);
		dictionary.Add("summer", 1);
		dictionary.Add("fall", 2);
		dictionary.Add("winter", 3);
		int value = 0;
		dictionary.TryGetValue(seasonId, out value);
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		dictionary2.Add(6, "TOD_06_00_SemiCloudy");
		dictionary2.Add(12, "TOD_12_00_SemiCloudy");
		dictionary2.Add(15, "TOD_04_00_SemiCloudy");
		dictionary2.Add(18, "TOD_03_00_SemiCloudy");
		dictionary2.Add(22, "TOD_01_00_SemiCloudy");
		string value2 = "field_battle";
		dictionary2.TryGetValue(timeOfDay, out value2);
		return new AtmosphereInfo
		{
			AtmosphereName = value2,
			TimeInfo = new TimeInformation
			{
				Season = value
			}
		};
	}

	public static Mission OpenBattleJustHero(string scene, string upgradeLevel)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		MissionInitializerRecord val = default(MissionInitializerRecord);
		((MissionInitializerRecord)(ref val))._002Ector(scene);
		val.PlayingInCampaignMode = (int)Campaign.Current.GameMode == 1;
		val.AtmosphereOnCampaign = (((int)Campaign.Current.GameMode == 1) ? Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(CampaignTime.Now, MobileParty.MainParty.GetLogicalPosition()) : null);
		val.SceneLevels = upgradeLevel;
		MissionInitializerRecord val2 = val;
		bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
		bool isPlayerInArmy = MobileParty.MainParty.Army != null;
		List<string> heroesOnPlayerSideByPriority = HeroHelper.OrderHeroesOnPlayerSideByPriority();
		return MissionState.OpenNew("Battle", val2, (InitializeMissionBehaviorsDelegate)delegate
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected O, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected O, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected O, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected O, but got Unknown
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected O, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected O, but got Unknown
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Expected O, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected O, but got Unknown
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Expected O, but got Unknown
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Expected O, but got Unknown
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Expected O, but got Unknown
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Expected O, but got Unknown
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Expected O, but got Unknown
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Expected O, but got Unknown
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Expected O, but got Unknown
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Expected O, but got Unknown
			List<MissionBehavior> list = new List<MissionBehavior>
			{
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new BattleEndLogic(),
				(MissionBehavior)new MissionCombatantsLogic((IEnumerable<IBattleCombatant>)MobileParty.MainParty.MapEvent.InvolvedParties, (IBattleCombatant)(object)PartyBase.MainParty, (IBattleCombatant)(object)MobileParty.MainParty.MapEvent.GetLeaderParty((BattleSideEnum)0), (IBattleCombatant)(object)MobileParty.MainParty.MapEvent.GetLeaderParty((BattleSideEnum)1), (MissionTeamAITypeEnum)1, isPlayerSergeant),
				(MissionBehavior)new BattleMissionStarterLogic(),
				(MissionBehavior)new BattleSpawnLogic("battle_set"),
				(MissionBehavior)new MissionAgentPanicHandler(),
				(MissionBehavior)new BattleObserverMissionLogic(),
				(MissionBehavior)new MissionFightHandler(),
				(MissionBehavior)new MountAgentLogic(),
				(MissionBehavior)new BattleAgentLogic(),
				(MissionBehavior)new AgentVictoryLogic(),
				(MissionBehavior)new MissionDebugHandler(),
				(MissionBehavior)new MissionHardBorderPlacer(),
				(MissionBehavior)new MissionBoundaryPlacer(),
				(MissionBehavior)new MissionBoundaryCrossingHandler(),
				(MissionBehavior)new BattleMissionAgentInteractionLogic(),
				(MissionBehavior)new HighlightsController(),
				(MissionBehavior)new BattleHighlightsController(),
				(MissionBehavior)new AssignPlayerRoleInTeamMissionController(!isPlayerSergeant, isPlayerSergeant, isPlayerInArmy, heroesOnPlayerSideByPriority, (FormationClass)8)
			};
			Hero leaderHero = MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.LeaderHero;
			string text = ((leaderHero != null) ? ((object)leaderHero.Name).ToString() : null);
			Hero leaderHero2 = MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.LeaderHero;
			return list.ToArray();
		}, true, true);
	}
}
