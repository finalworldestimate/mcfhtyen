using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.MissionLogics;
using StoryCamera.CameraMission;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;
using StoryCamera.MistyForest.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.Utils;

[MissionManager]
public static class NewSelfSettlementMissionMethod
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static InitializeMissionBehaviorsDelegate _003C_003E9__0_0;

		public static InitializeMissionBehaviorsDelegate _003C_003E9__1_0;

		internal IEnumerable<MissionBehavior> _003COpenSikaFirstNight_003Eb__0_0(Mission mission)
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
				(MissionBehavior)new SpawnAgent()
			};
		}

		internal IEnumerable<MissionBehavior> _003COpenSikaFirstNight2_003Eb__1_0(Mission mission)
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
			return (IEnumerable<MissionBehavior>)(object)new MissionBehavior[8]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new MissionConversationLogic(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new InitializationMissionLogic(),
				(MissionBehavior)new SpawnAgent2(),
				(MissionBehavior)new MonsterMissionController()
			};
		}
	}

	[MissionMethod]
	public static Mission OpenSikaFirstNight(string scene)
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
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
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
		MissionInitializerRecord val6 = default(MissionInitializerRecord);
		((MissionInitializerRecord)(ref val6))._002Ector(scene);
		val6.DoNotUseLoadingScreen = false;
		val6.PlayingInCampaignMode = false;
		val6.TimeOfDay = 22f;
		val6.AtmosphereOnCampaign = CreateAtmosphereInfoForMission("spring", 22);
		MissionInitializerRecord val7 = val6;
		object obj = _003C_003Ec._003C_003E9__0_0;
		if (obj == null)
		{
			InitializeMissionBehaviorsDelegate val8 = (Mission mission) => (IEnumerable<MissionBehavior>)(object)new MissionBehavior[6]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new MissionConversationLogic(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new SpawnAgent()
			};
			_003C_003Ec._003C_003E9__0_0 = val8;
			obj = (object)val8;
		}
		return MissionState.OpenNew("SepcialMission", val7, (InitializeMissionBehaviorsDelegate)obj, true, false);
	}

	[MissionMethod]
	public static Mission OpenSikaFirstNight2(string scene)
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
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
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
		MissionInitializerRecord val6 = default(MissionInitializerRecord);
		((MissionInitializerRecord)(ref val6))._002Ector(scene);
		val6.DoNotUseLoadingScreen = false;
		val6.PlayingInCampaignMode = false;
		val6.TimeOfDay = 22f;
		val6.AtmosphereOnCampaign = CreateAtmosphereInfoForMission("spring", 22);
		MissionInitializerRecord val7 = val6;
		object obj = _003C_003Ec._003C_003E9__1_0;
		if (obj == null)
		{
			InitializeMissionBehaviorsDelegate val8 = (Mission mission) => (IEnumerable<MissionBehavior>)(object)new MissionBehavior[8]
			{
				(MissionBehavior)new CampaignMissionComponent(),
				(MissionBehavior)new MissionSettlementPrepareLogic(),
				(MissionBehavior)new MissionOptionsComponent(),
				(MissionBehavior)new MissionConversationLogic(),
				(MissionBehavior)new EquipmentControllerLeaveLogic(),
				(MissionBehavior)new InitializationMissionLogic(),
				(MissionBehavior)new SpawnAgent2(),
				(MissionBehavior)new MonsterMissionController()
			};
			_003C_003Ec._003C_003E9__1_0 = val8;
			obj = (object)val8;
		}
		return MissionState.OpenNew("SepcialMission", val7, (InitializeMissionBehaviorsDelegate)obj, true, false);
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
}
