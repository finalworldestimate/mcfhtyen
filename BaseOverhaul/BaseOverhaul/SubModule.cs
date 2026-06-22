using BaseOverhaul.BehaviorBases;
using BaseOverhaul.GameData;
using BaseOverhaul.SceneMissionLogic;
using BaseOverhaul.Utils;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BaseOverhaul;

public class SubModule : MBSubModuleBase
{
	public static bool SikaSandBoxMode;

	protected override void OnSubModuleLoad()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Harmony val = new Harmony("DarkKnight.MB2.TheLandOfSika");
		val.PatchAll();
	}

	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		((MBSubModuleBase)this).OnGameStart(game, gameStarterObject);
		if (game.GameType is Campaign)
		{
			SikaSandBoxMode = true;
			CampaignGameStarter val = (CampaignGameStarter)gameStarterObject;
			AddBehaviors((CampaignGameStarter)(object)((gameStarterObject is CampaignGameStarter) ? gameStarterObject : null));
		}
	}

	private void LoadXMLs(CampaignGameStarter campaignGameStarter)
	{
	}

	private void AddBehaviors(CampaignGameStarter gameInitializer)
	{
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new BaseBehaviour());
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		if (!SikaSandBoxMode || (int)Mission.Current.CombatType != 0)
		{
			return;
		}
		switch (mission.GetMissionType())
		{
		case TorchFlagSetting.MissionType.FieldBattle:
		{
			int num3 = MBRandom.RandomInt(1, 100);
			if (num3 < 11)
			{
				Vec3 val3 = new Vec3
				{
					x = 10f,
					y = 10f,
					z = 10f
				};
				Mission.Current.Scene.SetFog(5f, ref val3, 1f);
			}
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			bool flag3 = Mission.Current.Scene.TimeOfDay >= 21f || Mission.Current.Scene.TimeOfDay < 4f;
			bool isTorch3 = CustomGameSetting.customGameSetting.IsTorch;
			if (flag3 && isTorch3)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new TorchLogic());
			}
			if (CustomGameSetting.customGameSetting.IsFlag)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new FlagLogic());
			}
			if (CustomGameSetting.customGameSetting.IsFireArrow)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new FirArrowLogic());
			}
			break;
		}
		case TorchFlagSetting.MissionType.Siege:
		{
			int num2 = MBRandom.RandomInt(1, 100);
			if (num2 < 11)
			{
				Vec3 val2 = new Vec3
				{
					x = 10f,
					y = 10f,
					z = 10f
				};
				Mission.Current.Scene.SetFog(5f, ref val2, 1f);
			}
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			bool flag2 = Mission.Current.Scene.TimeOfDay >= 21f || Mission.Current.Scene.TimeOfDay < 4f;
			bool isTorch2 = CustomGameSetting.customGameSetting.IsTorch;
			if (flag2 && isTorch2)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new TorchLogic());
			}
			if (CustomGameSetting.customGameSetting.IsFlag)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new FlagLogic());
			}
			if (CustomGameSetting.customGameSetting.IsFireArrow)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new FirArrowLogic());
			}
			break;
		}
		case TorchFlagSetting.MissionType.Hideout:
		{
			int num = MBRandom.RandomInt(1, 100);
			if (num < 11)
			{
				Vec3 val = new Vec3
				{
					x = 10f,
					y = 10f,
					z = 10f
				};
				Mission.Current.Scene.SetFog(5f, ref val, 1f);
			}
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			bool flag = Mission.Current.Scene.TimeOfDay >= 21f || Mission.Current.Scene.TimeOfDay < 4f;
			bool isTorch = CustomGameSetting.customGameSetting.IsTorch;
			if (flag && isTorch)
			{
				mission.AddMissionBehavior((MissionBehavior)(object)new TorchLogic());
			}
			break;
		}
		case TorchFlagSetting.MissionType.Tournament:
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			break;
		case TorchFlagSetting.MissionType.TownVisit:
			mission.AddMissionBehavior((MissionBehavior)(object)new FixedTownCenterMissionController());
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			break;
		case TorchFlagSetting.MissionType.VillageVisit:
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			break;
		case TorchFlagSetting.MissionType.CustomBattle:
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			break;
		case TorchFlagSetting.MissionType.Unknown:
			mission.AddMissionBehavior((MissionBehavior)(object)new AgentHealthLimitLogic());
			break;
		}
	}
}
