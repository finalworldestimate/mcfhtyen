using System;
using System.Collections.Generic;
using HarmonyLib;
using StoryCamera.Behaviors;
using StoryCamera.CampaignBehaviors;
using StoryCamera.ComponentSystem.Example;
using StoryCamera.DialogBox.GlobalLayerS;
using StoryCamera.InstanceZonesSystem.Save.Globals;
using StoryCamera.LordDecision.Behaviors;
using StoryCamera.MistyForest.Behaviors;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Behaviors;
using StoryCamera.NewCreateMyWarband.Behaviors;
using StoryCamera.NewCreateMyWarband.Globals;
using StoryCamera.NewGlobals;
using StoryCamera.NewRandomEvents.Behaviors;
using StoryCamera.NewRandomEvents.Globals;
using StoryCamera.ScenePresetMissionLogics;
using StoryCamera.UISystem.UILoadPNGPackage;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace StoryCamera;

internal class SubModule : MBSubModuleBase
{
	internal static Harmony harmony;

	private static readonly List<Action> ActionsToExecuteNextTick = new List<Action>();

	private bool _initialized;

	protected override void OnSubModuleLoad()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		float num = 850f;
		float num2 = 850f;
		Vec2 vec = default(Vec2);
		((Vec2)(ref vec))._002Ector(num, num2);
		HarmonyComputeMapCamera.vec2 = vec;
		harmony = new Harmony("DarkKnight.MB2.TheLandOfSika");
		harmony.PatchAll();
		LoadPNGUtils.Instance.LoadPNG("EventUI");
	}

	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		CampaignGameStarter val = (CampaignGameStarter)(object)((gameStarterObject is CampaignGameStarter) ? gameStarterObject : null);
		if (val != null)
		{
			AddBehaviors(val);
			val.AddBehavior((CampaignBehaviorBase)(object)new CreateNewBanditBehaviors());
			val.AddBehavior((CampaignBehaviorBase)(object)new TryTry());
			val.AddBehavior((CampaignBehaviorBase)(object)new StoryCamera.NewRandomEvents.Behaviors.SaveBehaviors());
			val.AddBehavior((CampaignBehaviorBase)(object)new LordDecisionBehaviors());
			val.AddBehavior((CampaignBehaviorBase)(object)new StoryCamera.InstanceZonesSystem.Save.Globals.SaveBehaviors());
			val.AddBehavior((CampaignBehaviorBase)(object)new MistyForestStartLoadBehavior());
			val.AddBehavior((CampaignBehaviorBase)(object)new cs());
		}
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		if (mission.SceneName == "sika_first_night")
		{
			Mission.Current.AddMissionBehavior((MissionBehavior)(object)new AddAdditionalMissionBehaviourView());
		}
	}

	public static void ExecuteActionOnNextTick(Action action)
	{
		if (action != null)
		{
			ActionsToExecuteNextTick.Add(action);
		}
	}

	private void AddBehaviors(CampaignGameStarter gameInitializer)
	{
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new CreateMyWarbandBaseBehaviors());
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		((MBSubModuleBase)this).OnBeforeInitialModuleScreenSetAsRoot();
	}

	protected override void OnApplicationTick(float dt)
	{
		foreach (Action item in ActionsToExecuteNextTick)
		{
			item();
		}
		ActionsToExecuteNextTick.Clear();
	}

	public override void OnInitialState()
	{
		DialogBoxManager.OnInitialize();
	}

	public override void OnGameEnd(Game game)
	{
		if (game.GameType is Campaign)
		{
			Global.clearFieldsT.Add(typeof(StoryCamera.NewRandomEvents.Globals.SaveGlobals), typeof(GlobalsDatas), typeof(StoryCamera.InstanceZonesSystem.Save.Globals.SaveGlobals));
			Global.clearFieldsT.AutoClear();
			RelayDeviceExample.Instance.Clear();
			FirstScenePreset.formation1 = null;
			FirstScenePreset.formation2 = null;
			FirstScenePreset.formation3 = null;
			FirstScenePreset.CoordinatePoints = new List<Vec3>();
			FirstScenePreset.agent2 = null;
			FirstScenePreset.agent3 = null;
			FirstScenePreset.agent10 = null;
			FirstScenePreset.agents3 = new List<Agent>();
			FirstScenePreset.flag10 = false;
			FirstScenePreset.flag12 = true;
			FirstScenePreset.flag13 = true;
			FirstScenePreset.flag14 = false;
			FirstScenePreset.agents = new Dictionary<int, Agent>();
			FirstScenePreset.i = 0;
		}
	}

	public override void OnBeforeMissionBehaviorInitialize(Mission mission)
	{
		_initialized = true;
	}
}
