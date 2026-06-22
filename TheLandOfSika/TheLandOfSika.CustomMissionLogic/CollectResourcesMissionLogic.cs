using System;
using System.Collections.Generic;
using BaseOverhaul.GameData;
using QuestSystem.QuestManager;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.CustomMissionLogic;

public class CollectResourcesMissionLogic : MissionLogic
{
	public override void EarlyStart()
	{
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "sika_scene_gather")
		{
			AddSpawnTreeResource();
			AddSpawnRockResource();
		}
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "selfsettlement_resource")
		{
			AddSpawnAfterResources();
		}
	}

	public override void AfterStart()
	{
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "sika_scene_gather")
		{
			AddSpawnAnimal();
		}
		if (SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && Mission.Current.SceneName == "selfsettlement_resource")
		{
			AddSpawnAnimalPig();
		}
	}

	public override void OnMissionTick(float dt)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		foreach (Agent allAgent in Mission.Current.AllAgents)
		{
			if (Agent.Main != null && !allAgent.IsHuman && ((MBObjectBase)allAgent.Monster).StringId == "chicken")
			{
				Vec3 position = allAgent.Position;
				Vec3 position2 = Agent.Main.Position;
				float num = Math.Abs(position2.x - position.x);
				float num2 = Math.Abs(position2.y - position.y);
				if (num < 20f && num2 < 20f && !allAgent.IsRetreating())
				{
					AgentComponentExtensions.Retreat(allAgent);
				}
			}
			else if (Agent.Main != null && !allAgent.IsHuman && ((MBObjectBase)allAgent.Monster).StringId == "hog")
			{
				Vec3 position3 = allAgent.Position;
				Vec3 position4 = Agent.Main.Position;
				float num3 = Math.Abs(position4.x - position3.x);
				float num4 = Math.Abs(position4.y - position3.y);
				if (num3 < 20f && num4 < 20f && !allAgent.IsRetreating())
				{
					AgentComponentExtensions.Retreat(allAgent);
				}
			}
		}
	}

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		if (((MBObjectBase)affectedAgent.Monster).StringId == "chicken" && affectorAgent != null && affectorAgent == Agent.Main)
		{
			GameResourcesData.instance.PlayerFood += 2;
			TextObject val = new TextObject("{=strSikaInformationMessage021}You acquired 2 food!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
		}
		if (((MBObjectBase)affectedAgent.Monster).StringId == "hog" && affectorAgent != null && affectorAgent == Agent.Main)
		{
			GameResourcesData.instance.PlayerFood += 5;
			TextObject val2 = new TextObject("{=strSikaInformationMessage022}You acquired 5 food!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
		}
	}

	private static void AddSpawnAnimal()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		List<Vec3> list = new List<Vec3>();
		for (int i = 0; i < 20; i++)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			float num = MBRandom.RandomFloatRanged(55f, 180f);
			float num2 = MBRandom.RandomFloatRanged(220f, 300f);
			identity.origin = new Vec3(num, num2, 20f, -1f);
			identity.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
			if (list.Count < 1)
			{
				list.Add(identity.origin);
				continue;
			}
			bool flag = true;
			for (int j = 0; j < list.Count - 1; j++)
			{
				float num3 = Math.Abs(identity.origin.x - list[j].x);
				float num4 = Math.Abs(identity.origin.y - list[j].y);
				if (num3 < 3f && num4 < 3f)
				{
					flag = false;
					i--;
					break;
				}
			}
			if (flag)
			{
				list.Add(identity.origin);
			}
		}
		ItemRosterElement val = default(ItemRosterElement);
		((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("hog"), 0, (ItemModifier)null);
		Mission current = Mission.Current;
		ItemRosterElement val2 = val;
		ItemRosterElement val3 = default(ItemRosterElement);
		Vec3 lookDirection = Agent.Main.LookDirection;
		Vec2 asVec = ((Vec3)(ref lookDirection)).AsVec2;
		for (int k = 0; k < list.Count - 1; k++)
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.origin = list[k];
			Agent val4 = current.SpawnMonster(val2, val3, ref identity2.origin, ref asVec, -1);
		}
	}

	private static void AddSpawnTreeResource()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		List<Vec3> list = new List<Vec3>();
		for (int i = 0; i < 50; i++)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			float num = MBRandom.RandomFloatRanged(55f, 180f);
			float num2 = MBRandom.RandomFloatRanged(220f, 300f);
			identity.origin = new Vec3(num, num2, 20f, -1f);
			identity.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
			if (list.Count < 1)
			{
				list.Add(identity.origin);
				continue;
			}
			bool flag = true;
			for (int j = 0; j < list.Count - 1; j++)
			{
				float num3 = Math.Abs(identity.origin.x - list[j].x);
				float num4 = Math.Abs(identity.origin.y - list[j].y);
				if (num3 < 3f && num4 < 3f)
				{
					flag = false;
					i--;
					break;
				}
			}
			if (flag)
			{
				list.Add(identity.origin);
			}
		}
		for (int k = 0; k < list.Count - 1; k++)
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.origin = list[k];
			GameEntity key = GameEntity.Instantiate(Mission.Current.Scene, "Sika_tree_000", identity2);
			if (GameResourcesData.instance.EntityNumbers == null)
			{
				GameResourcesData.instance.EntityNumbers = new Dictionary<GameEntity, int>();
				GameResourcesData.instance.EntityNumbers.Add(key, 10);
			}
			else
			{
				GameResourcesData.instance.EntityNumbers.Add(key, 10);
			}
		}
	}

	private static void AddSpawnRockResource()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		List<Vec3> list = new List<Vec3>();
		for (int i = 0; i < 50; i++)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			float num = MBRandom.RandomFloatRanged(180f, 300f);
			float num2 = MBRandom.RandomFloatRanged(80f, 180f);
			identity.origin = new Vec3(num, num2, 20f, -1f);
			identity.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
			if (list.Count < 1)
			{
				list.Add(identity.origin);
				continue;
			}
			bool flag = true;
			for (int j = 0; j < list.Count - 1; j++)
			{
				float num3 = Math.Abs(identity.origin.x - list[j].x);
				float num4 = Math.Abs(identity.origin.y - list[j].y);
				if (num3 < 3f && num4 < 3f)
				{
					flag = false;
					i--;
					break;
				}
			}
			if (flag)
			{
				list.Add(identity.origin);
			}
		}
		for (int k = 0; k < list.Count - 1; k++)
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.origin = list[k];
			GameEntity key = GameEntity.Instantiate(Mission.Current.Scene, "Sika_rock_000", identity2);
			if (GameResourcesData.instance.EntityNumbers == null)
			{
				GameResourcesData.instance.EntityNumbers = new Dictionary<GameEntity, int>();
				GameResourcesData.instance.EntityNumbers.Add(key, 10);
			}
			else
			{
				GameResourcesData.instance.EntityNumbers.Add(key, 10);
			}
		}
	}

	private static void AddSpawnAfterResources()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		List<Vec3> list = new List<Vec3>();
		for (int i = 0; i < 100; i++)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			float num = MBRandom.RandomFloatRanged(400f, 500f);
			float num2 = MBRandom.RandomFloatRanged(400f, 650f);
			identity.origin = new Vec3(num, num2, 20f, -1f);
			identity.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
			if (list.Count < 1)
			{
				list.Add(identity.origin);
				continue;
			}
			bool flag = true;
			for (int j = 0; j < list.Count - 1; j++)
			{
				float num3 = Math.Abs(identity.origin.x - list[j].x);
				float num4 = Math.Abs(identity.origin.y - list[j].y);
				if (num3 < 3f && num4 < 3f)
				{
					flag = false;
					i--;
					break;
				}
			}
			if (flag)
			{
				list.Add(identity.origin);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.origin = list[k];
			GameEntity key = ((k % 2 != 0) ? GameEntity.Instantiate(Mission.Current.Scene, "Sika_rock_000", identity2) : GameEntity.Instantiate(Mission.Current.Scene, "Sika_tree_000", identity2));
			if (GameResourcesData.instance.EntityNumbers == null)
			{
				GameResourcesData.instance.EntityNumbers = new Dictionary<GameEntity, int>();
				GameResourcesData.instance.EntityNumbers.Add(key, 10);
			}
			else
			{
				GameResourcesData.instance.EntityNumbers.Add(key, 10);
			}
		}
		int num5 = 0;
	}

	private static void AddSpawnAnimalPig()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		List<Vec3> list = new List<Vec3>();
		for (int i = 0; i < 20; i++)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			float num = MBRandom.RandomFloatRanged(400f, 500f);
			float num2 = MBRandom.RandomFloatRanged(400f, 650f);
			identity.origin = new Vec3(num, num2, 20f, -1f);
			identity.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
			if (list.Count < 1)
			{
				list.Add(identity.origin);
				continue;
			}
			bool flag = true;
			for (int j = 0; j < list.Count - 1; j++)
			{
				float num3 = Math.Abs(identity.origin.x - list[j].x);
				float num4 = Math.Abs(identity.origin.y - list[j].y);
				if (num3 < 3f && num4 < 3f)
				{
					flag = false;
					i--;
					break;
				}
			}
			if (flag)
			{
				list.Add(identity.origin);
			}
		}
		ItemRosterElement val = default(ItemRosterElement);
		((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("hog"), 0, (ItemModifier)null);
		Mission current = Mission.Current;
		ItemRosterElement val2 = val;
		ItemRosterElement val3 = default(ItemRosterElement);
		Vec3 lookDirection = Agent.Main.LookDirection;
		Vec2 asVec = ((Vec3)(ref lookDirection)).AsVec2;
		for (int k = 0; k < list.Count - 1; k++)
		{
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.origin = list[k];
			Agent val4 = current.SpawnMonster(val2, val3, ref identity2.origin, ref asVec, -1);
		}
	}
}
