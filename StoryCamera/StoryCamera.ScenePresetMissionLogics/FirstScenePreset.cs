using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using BaseOverhaul.GameData;
using SandBox.Objects.AnimationPoints;
using SandBox.Objects.Usables;
using StoryCamera.CameraMission;
using StoryCamera.DialogBox.Core;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.ScenePresetMissionLogics;

internal class FirstScenePreset : MissionLogic
{
	public enum Formations
	{
		Column,
		VerticalColumn,
		VerticalColumnCross
	}

	private MissionTimer missionTimer3 = new MissionTimer(4.1f);

	private bool _temp = false;

	private bool _isBattleStarted;

	public bool f = true;

	public static Formation formation1;

	public static Formation formation2;

	public static Formation formation3;

	public static List<Vec3> CoordinatePoints = new List<Vec3>();

	private Agent agent1;

	public static Agent agent2;

	public static Agent agent3;

	public static Agent agent10;

	public static List<Agent> agents3 = new List<Agent>();

	private EquipmentIndex equipmentIndex;

	private ActionIndexCache d4;

	private MBActionSet ActionSet2;

	private bool flagopen2 = true;

	private bool flag = true;

	private bool flag2 = false;

	private bool flag3 = false;

	private bool flag4 = false;

	private bool flag5 = true;

	private bool flag6 = true;

	private bool flag7 = true;

	private bool flag8 = true;

	private bool flag9 = true;

	private bool flag15 = false;

	private bool flag16 = false;

	private bool flag17 = true;

	public static bool flag10 = false;

	public static bool flag12 = true;

	public static bool flag13 = true;

	public static bool flag14 = false;

	public bool flag11 = true;

	private bool flag18 = false;

	private bool flag19 = true;

	private float dt2 = 0f;

	private float dt3 = 0f;

	private int x;

	private MissionTimer missionTimer = new MissionTimer(0f);

	private MissionTimer missionTimer2 = new MissionTimer(5f);

	private MissionTimer missionTimer4 = new MissionTimer(5f);

	private MissionTimer missionTimer5 = new MissionTimer(15f);

	private MissionTimer missionTimer6 = new MissionTimer(15f);

	private MissionTimer missionTimer7 = new MissionTimer(15f);

	private List<Formation> formation4s = new List<Formation>();

	private List<Formation> formation4s2 = new List<Formation>();

	private List<Agent> agents2 = new List<Agent>();

	private ActionIndexCache d3;

	private MBActionSet ActionSet;

	private bool flagopen22 = true;

	public static Dictionary<int, Agent> agents = new Dictionary<int, Agent>();

	public static int i = 0;

	public FirstScenePresetCamera firstScenePresetCamera => ((MissionBehavior)this).Mission.GetMissionBehavior<FirstScenePresetCamera>();

	public void IsComplete3(bool IsComplete)
	{
		if (IsComplete)
		{
			Mission.Current.OnAgentInteraction(Agent.Main, agent1);
		}
	}

	public void BasicSpawn()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = default(List<string>);
		MissionWeapon val8 = default(MissionWeapon);
		Vec3 val9 = default(Vec3);
		Vec3 val10 = default(Vec3);
		Vec2 val11 = default(Vec2);
		while (f)
		{
			missionTimer3 = new MissionTimer(3f);
			firstScenePresetCamera.Initialization();
			Mission.Current.CameraIsFirstPerson = true;
			XmlDocument mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("sika_action_sets", ref list);
			XDocument xDocument = MBObjectManager.ToXDocument(mergedXmlForNative);
			List<XElement> list2 = xDocument.Descendants("action_set").ToList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (XElement item in list2)
			{
				List<XElement> list3 = item.Elements().ToList();
				List<string> list4 = new List<string>();
				foreach (XElement item2 in list3)
				{
					list4.Add(item2.FirstAttribute.Value);
					dictionary.ADD(item2.FirstAttribute.Value, item.FirstAttribute.Value);
				}
			}
			List<GameEntity> list5 = Mission.Current.Scene.FindEntitiesWithTag("sika_common").ToList();
			MatrixFrame frame;
			Vec3 val;
			foreach (GameEntity item3 in Mission.Current.Scene.FindEntitiesWithTag("sika_dance").ToList())
			{
				Vec3 globalPosition = item3.GlobalPosition;
				frame = item3.GetFrame();
				val = ((Vec3)(ref frame.rotation.f)).ProjectOnUnitVector(item3.GetFrame().rotation.f);
				agent3 = Spawn("story_first_night_dancer", globalPosition, ((Vec3)(ref val)).AsVec2);
				AnimationSystemData val2 = MonsterExtensions.FillAnimationSystemData(agent3.Monster, MBGlobals.GetActionSet(dictionary[item3.GetFirstScriptOfType<AnimationPoint>().LoopStartAction]), agent3.Character.GetStepSize(), false);
				agent3.SetActionSet(ref val2);
				ActionIndexCache val3 = ActionIndexCache.Create(item3.GetFirstScriptOfType<AnimationPoint>().LoopStartAction);
				agent3.SetActionChannel(0, val3, false, 0uL, 0f, 1f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
				agent3.Controller = (ControllerType)0;
				agents3.Add(agent3);
			}
			foreach (GameEntity item4 in Mission.Current.Scene.FindEntitiesWithTag("sika_musician").ToList())
			{
				if (!list5.Contains(item4))
				{
					list5.Add(item4);
				}
			}
			foreach (GameEntity item5 in list5)
			{
				Vec3 globalPosition2 = item5.GlobalPosition;
				frame = item5.GetFrame();
				val = ((Vec3)(ref frame.rotation.f)).ProjectOnUnitVector(item5.GetFrame().rotation.f);
				Agent val4 = Spawn("story_first_night_caravan_guard", globalPosition2, ((Vec3)(ref val)).AsVec2);
				d4 = val4.GetCurrentAction(1);
				ActionSet2 = val4.ActionSet;
				AnimationSystemData val5 = MonsterExtensions.FillAnimationSystemData(val4.Monster, MBGlobals.GetActionSet(dictionary[item5.GetFirstScriptOfType<AnimationPoint>().LoopStartAction]), val4.Character.GetStepSize(), false);
				val4.SetActionSet(ref val5);
				ActionIndexCache val6 = ActionIndexCache.Create(item5.GetFirstScriptOfType<AnimationPoint>().LoopStartAction);
				val4.SetActionChannel(0, val6, false, 0uL, 0f, 1f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
				val4.Controller = (ControllerType)0;
				agents3.Add(val4);
			}
			Team playerTeam = ((MissionBehavior)this).Mission.PlayerTeam;
			Team playerEnemyTeam = ((MissionBehavior)this).Mission.PlayerEnemyTeam;
			agent1 = Spawn("story_caravan_master", playerTeam, new Vec3(589.72f, 436.73f, 11.88f, -1f), new Vec2(-0.8964898f, 0.4427898f)).NewUseGameObject<Chair>("npc_wait", false);
			Vec3 val7 = new Vec3(600.83f, 438.6f, 11.35f, -1f) - new Vec3(598.77f, 439.09f, 11f, -1f);
			Vec3 initialPosition = new Vec3(598.77f, 439.09f, 11f, -1f);
			val = Agent.Main.Position - new Vec3(590.82f, 439.46f, 12.22f, -1f);
			agent2 = Spawn("story_first_night_caravan_guard", initialPosition, ((Vec3)(ref val)).AsVec2);
			((MissionWeapon)(ref val8))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("test_mug"), (ItemModifier)null, (Banner)null);
			equipmentIndex = agent2.GetWieldedItemIndex((HandIndex)0);
			EquipmentIndex wieldedItemIndex = agent2.GetWieldedItemIndex((HandIndex)1);
			agent2.RemoveEquippedWeapon(equipmentIndex);
			agent2.RemoveEquippedWeapon(wieldedItemIndex);
			agent2.RemoveEquippedWeapon((EquipmentIndex)0);
			agent2.RemoveEquippedWeapon((EquipmentIndex)1);
			agent2.RemoveEquippedWeapon((EquipmentIndex)2);
			agent2.RemoveEquippedWeapon((EquipmentIndex)3);
			agent2.RemoveEquippedWeapon((EquipmentIndex)4);
			agent2.EquipWeaponWithNewEntity(equipmentIndex, ref val8);
			agent2.SetLookAgent(agent3);
			((Vec3)(ref val9))._002Ector(520.4988f, 760.2424f, 22.84241f, -1f);
			((Vec3)(ref val10))._002Ector(589.72f, 436.73f, 11.88f, -1f);
			((Vec2)(ref val11))._002Ector(0f, 3f);
			f = false;
		}
	}

	public void IsComplete(bool IsComplete)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		d3 = Agent.Main.GetCurrentAction(1);
		ActionSet = Agent.Main.ActionSet;
		MissionWeapon val = default(MissionWeapon);
		((MissionWeapon)(ref val))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("test_mug"), (ItemModifier)null, (Banner)null);
		Agent.Main.EquipWeaponWithNewEntity(equipmentIndex, ref val);
		AnimationSystemData val2 = MonsterExtensions.FillAnimationSystemData(Agent.Main.Monster, MBGlobals.GetActionSet("as_human_hideout_bandit"), Agent.Main.Character.GetStepSize(), false);
		Agent.Main.SetActionSet(ref val2);
		ActionIndexCache val3 = ActionIndexCache.Create("act_drunk_idle");
		Agent.Main.SetActionChannel(0, val3, false, 0uL, 0f, 1f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
		AnimationSystemData val4 = MonsterExtensions.FillAnimationSystemData(agent2.Monster, MBGlobals.GetActionSet("as_human_hideout_bandit"), agent2.Character.GetStepSize(), false);
		agent2.SetActionSet(ref val4);
		ActionIndexCache val5 = ActionIndexCache.Create("act_drunk_idle");
		agent2.SetActionChannel(0, val5, false, 0uL, 0f, 1f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
		missionTimer4 = new MissionTimer(5f);
		flag14 = true;
	}

	public void IsComplete2(bool IsComplete)
	{
		BannerlordConfig.HideBattleUI = true;
	}

	public void Control(float dt)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected O, but got Unknown
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected O, but got Unknown
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Expected O, but got Unknown
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Expected O, but got Unknown
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Expected O, but got Unknown
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b33: Expected O, but got Unknown
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb2: Expected O, but got Unknown
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c50: Expected O, but got Unknown
		//IL_0cdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		if (flag19 && Agent.Main == null)
		{
			flag18 = true;
			missionTimer7 = new MissionTimer(4f);
			flag19 = false;
		}
		if (flag18 && missionTimer7.Check(false))
		{
			TextObject val = new TextObject("{=strFirstNightWindow001}You are down.", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strFirstNightWindow002}You fought to the death, but the attackers kept coming. You barely held on for a period of time but was finally knocked down.", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strFirstNightWindow003}Pass Out", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strFirstNightWindow003}Pass Out", (Dictionary<string, object>)null);
			InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)Mission.Current.EndMission, (Action)Mission.Current.EndMission, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val5, true, false);
			flag18 = false;
		}
		if (!flag10)
		{
			return;
		}
		Vec3 val7;
		if (flag13)
		{
			Mission.Current.SetMissionMode((MissionMode)2, true);
			Agent.Main.ToggleInvulnerable();
			agent1.FadeOut(true, false);
			Agent.Main.Controller = (ControllerType)1;
			Vec3 val6 = default(Vec3);
			((Vec3)(ref val6))._002Ector(0f, 1.5f, 0f, -1f);
			agent2.Controller = (ControllerType)1;
			Agent obj = agent2;
			val7 = Agent.Main.Position - new Vec3(590.82f, 439.46f, 12.22f, -1f);
			Vec2 asVec = ((Vec3)(ref val7)).AsVec2;
			obj.SetMovementDirection(ref asVec);
			agent2.TeleportToPosition(new Vec3(590.82f, 439.46f, 12.22f, -1f));
			Agent obj2 = agent2;
			val7 = new Vec3(590.82f, 439.46f, 12.22f, -1f);
			obj2.SetTargetPosition(((Vec3)(ref val7)).AsVec2);
			agent2.LookDirection = Agent.Main.Position - new Vec3(590.82f, 439.46f, 12.22f, -1f);
			agent2.SetLookToPointOfInterest(Agent.Main.Position);
			agent2.SetLookAgent(Agent.Main);
			AnimationSystemData val8 = MonsterExtensions.FillAnimationSystemData(agent2.Monster, MBGlobals.GetActionSet("as_human_hideout_bandit"), agent2.Character.GetStepSize(), false);
			agent2.SetActionSet(ref val8);
			ActionIndexCache val9 = ActionIndexCache.Create("act_drunk_idle");
			agent2.SetActionChannel(0, val9, false, 0uL, 0f, 1f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
			Mission.Current.CameraIsFirstPerson = false;
			Agent.Main.Controller = (ControllerType)1;
			Agent.Main.SetLookAgent(agent2);
			firstScenePresetCamera.drink();
			agent2.SetLookAgent(Agent.Main);
			Agent.Main.Controller = (ControllerType)2;
			Agent.Main.StopUsingGameObject(true, true, false);
			MissionWeapon val10 = default(MissionWeapon);
			((MissionWeapon)(ref val10))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("test_mug"), (ItemModifier)null, (Banner)null);
			Agent.Main.EquipWeaponWithNewEntity((EquipmentIndex)0, ref val10);
			Agent.Main.CheckEquipmentForCapeClothSimulationStateChange();
			Agent.Main.SetLookAgent(agent2);
			Agent.Main.Controller = (ControllerType)1;
			GameEntity val11 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_special_000");
			DialogBoxEvent.AddDialogBox(new TextObject("{=strFirstNightTalk001}Ha ha ha, {PLAYER.NAME}, stop listening to his old story. It's full of boring stories. Come and have a drink with us. When we get to the city in two days, I'll take you to a great place and make sure there are all kinds of tales. Come and have a drink.", (Dictionary<string, object>)null), 0, agent2.Character, "", IsComplete2);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strFirstNightTalk002}Cheers!", (Dictionary<string, object>)null), 0, Agent.Main.Character, "", IsComplete);
			flag11 = true;
			flag13 = false;
		}
		if (!flag14 || !missionTimer4.Check(false))
		{
			return;
		}
		if (flag11)
		{
			Agent obj3 = agent2;
			float health = (agent2.HealthLimit = 1f);
			obj3.Health = health;
			Vec3 val12 = new Vec3(590.82f, 439.46f, 12.22f, -1f) - new Vec3(591.05f, 435.31f, 12.56f, -1f);
			AnimationSystemData val13 = MonsterExtensions.FillAnimationSystemData(Agent.Main.Monster, MBGlobals.GetActionSet("as_human_hideout_bandit"), Agent.Main.Character.GetStepSize(), false);
			Agent.Main.SetActionSet(ref val13);
			ActionIndexCache val14 = ActionIndexCache.Create("act_drunk_idle");
			agent10 = Spawn("wlt_t6_arc_18", new Vec3(591.05f, 435.31f, 12.56f, -1f), ((Vec3)(ref val12)).AsVec2, isplayer: false);
			agent10.SetLookAgent(agent2);
			agent10.Controller = (ControllerType)0;
			MissionWeapon val15 = default(MissionWeapon);
			((MissionWeapon)(ref val15))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("lmc_ab_01"), (ItemModifier)null, (Banner)null);
			Mission.Current.AddCustomMissile(agent10, val15, agent10.GetEyeGlobalPosition(), agent10.LookDirection, agent10.Frame.rotation, 20f, 20f, true, (MissionObject)null, -1);
			Agent.Main.SetActionChannel(0, val14, false, 0uL, 0f, 0.2f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
			Agent.Main.Controller = (ControllerType)1;
			agent10.FadeOut(true, false);
			MBMusicManager.Current.StartTheme((MusicTheme)35, 100f, true);
			formation1 = QueueSpawn("story_slave_bandit_rider", team: false, new Vec3(438.28f, 775.92f, 24.67f, -1f), new Vec2(-0f, -1f), 80, Formations.VerticalColumn, 4).ALLAgent().GetTorch4().TransformationFormation();
			formation2 = QueueSpawn("story_slave_bandit_rider", team: false, new Vec3(545.12f, 676.44f, 20.17f, -1f), new Vec2(-0f, -1f), 30, Formations.VerticalColumn, 2).ALLAgent().GetTorch4().TransformationFormation();
			formation3 = QueueSpawn("story_slave_bandit_rider", team: false, new Vec3(614.96f, 580.77f, 11.13f, -1f), new Vec2(-0f, -1f), 30, Formations.VerticalColumn, 2).ALLAgent().GetTorch4().TransformationFormation();
			Vec3 val16 = default(Vec3);
			Vec3 item = default(Vec3);
			for (int i = 0; i < formation3.CountOfUnits; i++)
			{
				((Vec3)(ref val16))._002Ector(589.92f, 438.21f, 11.99f, -1f);
				double num2 = Math.PI * 2.0 / (double)formation3.CountOfUnits;
				float num3 = 589.92f + (float)(Math.Sin(num2 * (double)i + 1.0) * 45.0);
				float num4 = 438.21f + (float)(Math.Cos(num2 * (double)i + 1.0) * 45.0);
				((Vec3)(ref item))._002Ector(num3, num4, 11.99f, -1f);
				CoordinatePoints.Add(item);
			}
			x = formation3.CountOfUnits;
			flag11 = !flag11;
			missionTimer = new MissionTimer(4.1f);
		}
		formation1.ContainJudgementSetMovementOrder(new Vec3(470.63f, 724.33f, 25.54f, -1f), ref flag, ref flag2, ref flag5, firstScenePresetCamera.FirstCamera, missionTimer, 1.5f);
		formation2.ContainJudgementSetMovementOrder(new Vec3(531.25f, 549.8f, 16.6f, -1f), ref flag2, ref flag3, ref flag6, firstScenePresetCamera.SecondCamera, missionTimer, 8f);
		formation3.ContainJudgementSetMovementOrder(new Vec3(621.92f, 487.7f, 11.1f, -1f), ref flag3, ref flag4, ref flag7, firstScenePresetCamera.ThirdCamera, missionTimer, 15f);
		if (!flag7 && flag8)
		{
			for (int j = 0; j < x; j++)
			{
				agents2.Add(formation3.GetUnitWithIndex(j));
			}
			for (int k = 0; k < x; k++)
			{
				if (k % 2 == 0)
				{
					Formation val17 = agents2[k].TransformationFormation();
					val17.SetMovementOrder(MovementOrder.MovementOrderMove(new WorldPosition(Mission.Current.Scene, CoordinatePoints[0])));
					formation4s.Add(val17);
				}
				else
				{
					Formation val18 = agents2[k].TransformationFormation();
					val18.SetMovementOrder(MovementOrder.MovementOrderMove(new WorldPosition(Mission.Current.Scene, CoordinatePoints[x - 1])));
					formation4s2.Add(val18);
				}
			}
			CharacterObject announcerCharacter = CharacterObject.Find("story_slave_bandit_rider");
			DialogBoxEvent.AddDialogBox(new TextObject("{=strFirstNightTalk003}Everyone, charge!", (Dictionary<string, object>)null), -7, (BasicCharacterObject)(object)announcerCharacter);
			missionTimer2 = new MissionTimer(0f);
			flag8 = !flag8;
		}
		if (!flag8 && flag9 && missionTimer2.Check(false))
		{
			for (int l = 0; l < formation4s.Count; l++)
			{
				formation4s[l].SetMovementOrder(MovementOrder.MovementOrderMove(new WorldPosition(Mission.Current.Scene, CoordinatePoints[l])));
			}
			for (int m = 0; m < formation4s2.Count; m++)
			{
				formation4s2[m].SetMovementOrder(MovementOrder.MovementOrderMove(new WorldPosition(Mission.Current.Scene, CoordinatePoints[CoordinatePoints.Count - 1 - m])));
			}
			flag9 = !flag9;
			missionTimer5 = new MissionTimer(4f);
		}
		if (!flag16 && !flag9 && missionTimer5.Check(false))
		{
			agent3.Controller = (ControllerType)1;
			foreach (Agent item2 in agents3)
			{
				item2.Controller = (ControllerType)1;
			}
			QueueSpawn("story_first_night_archer", team: false, new Vec3(570.43f, 380.49f, 11.13f, -1f), new Vec2(-0f, -1f), 20, Formations.VerticalColumn, 5).ALLAgent().GetTorch3().ALLSetHealth(200f);
			QueueSpawn("story_slave_bandit_fighter", team: false, new Vec3(570.43f, 380.49f, 11.13f, -1f), new Vec2(-0f, -1f), 30, Formations.VerticalColumn, 5).ALLAgent().GetTorch3().ALLSetHealth(200f);
			missionTimer6 = new MissionTimer(4f);
			flag16 = true;
			flag15 = true;
		}
		if (!flag15 || !missionTimer6.Check(false))
		{
			return;
		}
		firstScenePresetCamera.EndCamera();
		CharacterObject announcerCharacter2 = CharacterObject.Find("story_first_night_caravan_guard");
		DialogBoxEvent.AddDialogBox(new TextObject("{=strFirstNightTalk004}Robber! Here comes the robber. Defend, defend!", (Dictionary<string, object>)null), -7, (BasicCharacterObject)(object)announcerCharacter2);
		_isBattleStarted = true;
		foreach (Agent item3 in agents2)
		{
			Vec3 position = item3.Position;
			val7 = item3.Position;
			Spawn("story_slave_bandit_rider", position, ((Vec3)(ref val7)).AsVec2, isplayer: false).Health = 200f;
			item3.FadeOut(true, true);
		}
		foreach (Agent item4 in agents3)
		{
			Vec3 position2 = item4.Position;
			val7 = item4.Position;
			Spawn("story_first_night_caravan_guard", position2, ((Vec3)(ref val7)).AsVec2).Health = 200f;
			item4.FadeOut(true, true);
		}
		Agent.Main.ToggleInvulnerable();
		BannerlordConfig.HideBattleUI = false;
		flag15 = false;
		flag10 = false;
	}

	public override void OnMissionTick(float dt)
	{
		((MissionBehavior)this).OnMissionTick(dt);
		dt2 += dt;
		if (flagopen2 && dt2 > 0.1f)
		{
			dt2 = 0f;
			Control(dt);
		}
		if (SikaExtensionDataMethod.GlobalSoundEvent != null && SikaExtensionDataMethod.GlobalMissionTimer.Check(false))
		{
			SikaExtensionDataMethod.GlobalSoundEvent.Stop();
			SikaExtensionDataMethod.GlobalSoundEvent = null;
		}
	}

	public override void OnPreMissionTick(float dt)
	{
		((MissionBehavior)this).OnPreMissionTick(dt);
		if (((MissionBehavior)this).Mission.SceneName == "sika_first_night")
		{
			BasicSpawn();
			if (((MissionBehavior)this).Mission.InputManager.IsKeyPressed((InputKey)33) && flagopen22)
			{
				Mission.Current.OnAgentInteraction(Agent.Main, agent1);
				flagopen22 = false;
			}
		}
		if (!((MissionBehavior)this).Mission.InputManager.IsKeyPressed((InputKey)80))
		{
		}
	}

	public Dictionary<int, List<Agent>> QueueSpawn(string troopid, bool team, Vec3 initialPosition, Vec2 initialDirection, int quantity = 1, Formations formation = Formations.Column, int FormationNumber = 1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		List<Agent> list = new List<Agent>();
		List<Agent> list2 = new List<Agent>();
		Dictionary<int, List<Agent>> dictionary = new Dictionary<int, List<Agent>>();
		Vec3 initialPosition2 = initialPosition;
		int num = 3;
		switch (formation)
		{
		case Formations.Column:
		{
			for (int l = 0; l < FormationNumber; l++)
			{
				for (int m = 0; m < quantity / FormationNumber; m++)
				{
					initialPosition2.y = initialPosition.y + (float)(l * num);
					initialPosition2.x = initialPosition.x + (float)(m * num);
					Agent val4 = Spawn(troopid, initialPosition2, initialDirection, team);
					list.Add(val4);
					agents.ADD(m, val4);
				}
				dictionary.ADD(l, new List<Agent>(list.ToArray()));
				list.Clear();
			}
			return dictionary;
		}
		case Formations.VerticalColumn:
		{
			for (int j = 0; j < FormationNumber; j++)
			{
				for (int k = 0; k < quantity / FormationNumber; k++)
				{
					initialPosition2.y = initialPosition.y + (float)(k * num);
					initialPosition2.x = initialPosition.x + (float)(j * num);
					Agent val3 = Spawn(troopid, initialPosition2, initialDirection, team);
					list.Add(val3);
					agents.ADD(k, val3);
				}
				dictionary.ADD(j, new List<Agent>(list.ToArray()));
				list.Clear();
			}
			return dictionary;
		}
		case Formations.VerticalColumnCross:
		{
			for (int i = 0; i < quantity; i++)
			{
				if (i % 2 == 0)
				{
					initialPosition2.y = initialPosition.y + (float)(i * num);
					Agent val = Spawn(troopid, initialPosition2, initialDirection, team);
					list.Add(val);
					agents.ADD(i, val);
				}
				else
				{
					initialPosition2.y = initialPosition.y + (float)(i * num);
					Agent val2 = Spawn(troopid, initialPosition2, initialDirection, team);
					list2.Add(val2);
					agents.ADD(i, val2);
				}
			}
			dictionary.ADD(0, new List<Agent>(list.ToArray()));
			dictionary.ADD(1, new List<Agent>(list2.ToArray()));
			list.Clear();
			list2.Clear();
			return dictionary;
		}
		default:
			return dictionary;
		}
	}

	public Agent Spawn(string troopid, MatrixFrame matrixFrame, string actionSetCode)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>(troopid);
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter locationCharacter = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), "npc_common", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, false);
		Agent val3 = ((MissionBehavior)this).Mission.GetMissionBehavior<SpawnAgent>().SpawnHiddenLocationCharacter(locationCharacter, matrixFrame);
		agents.ADD(i++, val3);
		return val3;
	}

	public Agent Spawn(string troopid, Team team, Vec3 initialPosition, Vec2 initialDirection)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Agent val = ((MissionBehavior)this).Mission.GetMissionBehavior<SpawnAgent>().SpawnAgents(Game.Current.ObjectManager.GetObject<CharacterObject>(troopid), team, initialPosition, initialDirection);
		agents.ADD(i++, val);
		return val;
	}

	public Agent Spawn(string troopid, Vec3 initialPosition, Vec2 initialDirection, bool isplayer = true)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IBattleCombatant val = null;
		BasicCharacterObject val2 = Game.Current.ObjectManager.GetObject<BasicCharacterObject>(troopid);
		Agent val3 = null;
		BasicBattleAgentOrigin troopOrigin = new BasicBattleAgentOrigin(val2);
		return val3 = ((MissionBehavior)this).Mission.GetMissionBehavior<SpawnAgent>().SpawnTroop((IAgentOriginBase)(object)troopOrigin, isplayer, hasFormation: false, spawnWithHorse: true, isReinforcement: false, enforceSpawningOnInitialPoint: true, 1, 1, isAlarmed: true, wieldInitialWeapons: true, forceDismounted: false, initialPosition, initialDirection);
	}

	public override InquiryData OnEndMissionRequest(out bool canLeave)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		if (!_isBattleStarted)
		{
			canLeave = false;
			MBInformationManager.AddQuickInformation(new TextObject("{=strFirstNightTip001}Please Continue", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else if (Mission.Current.PlayerEnemyTeam.ActiveAgents.Count <= 0 && _isBattleStarted)
		{
			canLeave = true;
			MBInformationManager.AddQuickInformation(new TextObject("{=strFirstNightTip002}You resisted a wave of attack, but they kept coming, and finally you were knocked to the ground.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else
		{
			canLeave = false;
			MBInformationManager.AddQuickInformation(new TextObject("{=strFirstNightTip003}You're surrounded and there is no way to retreat.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		return null;
	}
}
