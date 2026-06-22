using System;
using System.Collections.Generic;
using StoryCamera.ComponentSystem.Example;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.DropSystemPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage.MosterProBabitityHandlePackage;
using StoryCamera.InstanceZonesSystem.Realization;
using StoryCamera.MistyForest.Globals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.MistyForest.Behaviors;

internal class MistyForestStartLoadBehavior : CampaignBehaviorBase
{
	public bool IsOver;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)InitializationCreate);
		CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener((object)this, (Action<IMission>)over);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void InitializationCreate(CampaignGameStarter campaignGameSystemStarter)
	{
		initialization();
	}

	public void over(IMission mission)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (((Mission)mission).SceneName == GlobalDatas.MistyForest.SceneId && IsOver)
		{
			Hero.MainHero.HitPoints = 1;
			IsOver = false;
		}
	}

	public void initialization()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		GlobalDatas.IsSignOut = false;
		InstanceZones instanceZones = (GlobalDatas.MistyForest = new InstanceZones("MistyForest", 1));
		instanceZones.GameOver += delegate
		{
			IsOver = true;
		};
		TextObject val = new TextObject("{=strMistyForest001}You entered the Banish Land.", (Dictionary<string, object>)null);
		instanceZones.SetInstanceZonesPlot(((object)val).ToString());
		MonsterSystemComponent monsterSystemComponent = new MonsterSystemComponent("MistyForestMonster", 1);
		SpawnPoint spawnPoint = new SpawnPoint("one", new Vec3(529f, 630f, 50f, -1f), 260f, 120, isplayer: false);
		MonsterProbabilityQueue monsterProbabilityQueue = new MonsterProbabilityQueue();
		monsterProbabilityQueue.Add(new MonsterProbabilityList().Add((new InstanceZonesMonster("story_forest_monster_01").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(50)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(8)), 0.85)).Add((new InstanceZonesMonster("story_forest_monster_02").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(100)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(12)), 0.15)).AddSwitchingConditions((SpawnPoint s) => s.DieCount >= 2)
			.AddSwitchingEffect(delegate(MonsterProbabilityQueue m, SpawnPoint s)
			{
				m.Next();
			}), new MonsterProbabilityList().Add((new InstanceZonesMonster("story_forest_monster_01").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(50)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(8)), 0.64)).Add((new InstanceZonesMonster("story_forest_monster_02").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(100)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(12)), 0.18)).Add((new InstanceZonesMonster("story_forest_monster_03").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(120)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(15)), 0.18))
			.AddSwitchingConditions((SpawnPoint s) => s.DieCount >= 7)
			.AddSwitchingEffect(delegate(MonsterProbabilityQueue m, SpawnPoint s)
			{
				m.Next();
			}), new MonsterProbabilityList().Add((new InstanceZonesMonster("story_forest_monster_01").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(50)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(8)), 0.4)).Add((new InstanceZonesMonster("story_forest_monster_02").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(100)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(12)), 0.22)).Add((new InstanceZonesMonster("story_forest_monster_03").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(120)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(15)), 0.22))
			.Add((new InstanceZonesMonster("story_forest_monster_05").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(150)).AddMonsterDropSystems(new BuildingMaterialDropSystemComponet(18)), 0.16))
			.AddSwitchingConditions((SpawnPoint s) => s.DieCount >= 27)
			.AddSwitchingEffect(delegate(MonsterProbabilityQueue m, SpawnPoint s)
			{
				m.Next();
				s.StopSpawn();
				s.SpawnBoss();
			}), new MonsterProbabilityList().Add((new InstanceZonesMonster("story_forest_monster_06").SetRange(10f).AddMonsterDropSystems(new GoldDropSystemComponet(5000)).AddMonsterDropSystems(new PlayerRockDropSystemComponet(300))
			.AddMonsterDropSystems(new PlayerFoodDropSystemComponet(300))
			.AddMonsterDropSystems(new PlayerTreeDropSystemComponet(300)), 1.0)).AddSwitchingConditions().AddSwitchingEffect());
		spawnPoint.SetMonsterProbabilityQueue(monsterProbabilityQueue).SetMonsterProBabilityHandle(new MonsterProBabilityHandle());
		monsterSystemComponent.AddSpawnPoint(spawnPoint).RegistrationRelayComponent(RelayDeviceExample.Instance);
		instanceZones.RegistrationRelayComponentization(RelayDeviceExample.Instance);
	}
}
