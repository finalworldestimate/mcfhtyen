using System;
using System.Linq;
using System.Security.Cryptography;
using StoryCamera.CameraMission;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage.MosterProBabitityHandlePackage;
using StoryCamera.Utils;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.SpawnPointPackage;

internal class SpawnPoint
{
	private static Random ran2 = new Random(GetRandomSeed());

	private string SpawnPointId { get; set; }

	private Vec3 Position { get; set; } = default(Vec3);

	private float SpawnRange { get; set; } = 1f;

	private bool Isplayer { get; set; } = true;

	private bool IsSpawn { get; set; } = true;

	private int MaxMonsterCount { get; set; } = 0;

	private int MonsterCurrentCount { get; set; } = 0;

	public int VictoryTimes { get; private set; }

	public int DieCount { get; private set; } = 0;

	private MonsterProbabilityQueue MonsterProbabilityQueue { get; set; } = new MonsterProbabilityQueue();

	private IMonsterProBabilityHandle MonsterProBabilityHandle { get; set; }

	private Agent SpawnAgent(string troopid, Vec3 initialPosition, Vec2 initialDirection, bool isplayer = true)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		BasicCharacterObject val = Game.Current.ObjectManager.GetObject<BasicCharacterObject>(troopid);
		Agent val2 = null;
		BasicBattleAgentOrigin troopOrigin = new BasicBattleAgentOrigin(val);
		return val2 = Mission.Current.GetMissionBehavior<SpawnAgent2>().SpawnTroop((IAgentOriginBase)(object)troopOrigin, isplayer, hasFormation: false, spawnWithHorse: true, isReinforcement: false, enforceSpawningOnInitialPoint: true, 1, 1, isAlarmed: true, wieldInitialWeapons: true, forceDismounted: false, initialPosition, initialDirection);
	}

	public SpawnPoint Reset()
	{
		MonsterCurrentCount = 0;
		DieCount = 0;
		IsSpawn = true;
		MonsterProbabilityQueue.Reset();
		return this;
	}

	public SpawnPoint MonsterDie()
	{
		MonsterCurrentCount--;
		DieCount++;
		Spawn(VictoryTimes);
		return this;
	}

	private static int GetRandomSeed()
	{
		byte[] array = new byte[4];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		return BitConverter.ToInt32(array, 0);
	}

	private float CalculationRange(float spawnRange)
	{
		float num = 0f;
		return ran2.Next((int)(0f - spawnRange), (int)(spawnRange + 1f));
	}

	private float Range()
	{
		float num = 0f;
		num = ran2.Next(-100, 101);
		return num / 100f;
	}

	public SpawnPoint Spawn(int victoryTimes)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I4
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		VictoryTimes = victoryTimes;
		InstanceZonesMonster instanceZonesMonster = MonsterProBabilityHandle.Handle(MonsterProbabilityQueue, this);
		if (IsSpawn && MonsterProbabilityQueue.currentCount != MonsterProbabilityQueue.monsterProbabilityQueueCount && Mission.Current.Agents.All((Agent s) => s.GetComponent<BossMonsterComponent>() == null))
		{
			Vec3 initialPosition = default(Vec3);
			Vec3 val = default(Vec3);
			while (MonsterCurrentCount < MaxMonsterCount)
			{
				instanceZonesMonster = MonsterProBabilityHandle.Handle(MonsterProbabilityQueue, this);
				instanceZonesMonster.SetSpawnPointCurrent(this);
				float num = CalculationRange(SpawnRange);
				float num2 = CalculationRange(SpawnRange);
				Vec3 position = Position;
				float num3 = ((Vec3)(ref position)).X + num;
				position = Position;
				float num4 = ((Vec3)(ref position)).Y + num2;
				position = Position;
				((Vec3)(ref initialPosition))._002Ector(num3, num4, ((Vec3)(ref position)).Z, Position.w);
				float num5 = Range();
				float num6 = Range();
				position = Position;
				((Vec3)(ref val))._002Ector(num5, num6, ((Vec3)(ref position)).Z, Position.w);
				Agent val2 = SpawnAgent(instanceZonesMonster.CharacterObjectId, initialPosition, ((Vec3)(ref val)).AsVec2, Isplayer);
				instanceZonesMonster.SetStatValues((float[])Invoke.GetFieldNotPublicPro(val2.AgentDrivenProperties, "_statValues"));
				foreach (DrivenProperty value in Enum.GetValues(typeof(DrivenProperty)))
				{
					if ((int)value < 84 && (int)value >= 0)
					{
						val2.SetAgentDrivenPropertyValueFromConsole(value, instanceZonesMonster.StatValues[value] * (1f + (float)VictoryTimes * 0.05f));
						val2.UpdateCustomDrivenProperties();
					}
				}
				val2.OnAgentHealthChanged += instanceZonesMonster.OnAgentHealthChanged;
				val2.OnMountHealthChanged += instanceZonesMonster.OnMountHealthChanged;
				instanceZonesMonster.SelfAgent = val2;
				val2.AddComponent((AgentComponent)(object)new MonsterComponent(val2, instanceZonesMonster));
				val2.AddComponent((AgentComponent)(object)new PatrolComponent(val2, instanceZonesMonster));
				MonsterCurrentCount++;
			}
		}
		return this;
	}

	public SpawnPoint SpawnBoss()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Invalid comparison between Unknown and I4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (!Mission.Current.Agents.All((Agent s) => s.GetComponent<BossMonsterComponent>() != null))
		{
			IsSpawn = false;
			InstanceZonesMonster instanceZonesMonster = MonsterProBabilityHandle.Handle(MonsterProbabilityQueue, this);
			instanceZonesMonster.SetSpawnPointCurrent(this);
			float num = 0f;
			float num2 = 0f;
			switch (ran2.Next(0, 4))
			{
			case 0:
				num = 20f;
				num2 = 20f;
				break;
			case 1:
				num = -20f;
				num2 = -20f;
				break;
			case 2:
				num = 20f;
				num2 = -20f;
				break;
			case 3:
				num = -20f;
				num2 = 20f;
				break;
			}
			Vec3 position = Agent.Main.Position;
			float num3 = ((Vec3)(ref position)).X + num;
			position = Agent.Main.Position;
			float num4 = ((Vec3)(ref position)).Y + num2;
			position = Agent.Main.Position;
			Vec3 initialPosition = default(Vec3);
			((Vec3)(ref initialPosition))._002Ector(num3, num4, ((Vec3)(ref position)).Z, Agent.Main.Position.w);
			float num5 = Range();
			float num6 = Range();
			position = Position;
			Vec3 val = default(Vec3);
			((Vec3)(ref val))._002Ector(num5, num6, ((Vec3)(ref position)).Z, Position.w);
			Agent val2 = SpawnAgent(instanceZonesMonster.CharacterObjectId, initialPosition, ((Vec3)(ref val)).AsVec2, Isplayer);
			instanceZonesMonster.SetStatValues((float[])Invoke.GetFieldNotPublicPro(val2.AgentDrivenProperties, "_statValues"));
			foreach (DrivenProperty value in Enum.GetValues(typeof(DrivenProperty)))
			{
				if ((int)value < 84 && (int)value >= 0)
				{
					val2.SetAgentDrivenPropertyValueFromConsole(value, instanceZonesMonster.StatValues[value] * (1f + (float)VictoryTimes * 0.05f));
					val2.UpdateCustomDrivenProperties();
				}
			}
			val2.OnAgentHealthChanged += instanceZonesMonster.OnAgentHealthChanged;
			val2.OnMountHealthChanged += instanceZonesMonster.OnMountHealthChanged;
			instanceZonesMonster.SelfAgent = val2;
			val2.AddComponent((AgentComponent)(object)new MonsterComponent(val2, instanceZonesMonster));
			val2.AddComponent((AgentComponent)(object)new BossMonsterComponent(val2));
		}
		return this;
	}

	public SpawnPoint(string spawnPointId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SpawnPointId = spawnPointId;
	}

	public SpawnPoint(string spawnPointId, Vec3 position, float spawnRange = 1f, int maxMonsterCount = 1, bool isplayer = true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		SpawnPointId = spawnPointId;
		Position = position;
		SpawnRange = spawnRange;
		Isplayer = isplayer;
		MaxMonsterCount = maxMonsterCount;
	}

	public SpawnPoint StopSpawn()
	{
		IsSpawn = false;
		return this;
	}

	public SpawnPoint SetAll(string spawnPointId, Vec3 position = default(Vec3), float spawnRange = 1f, int maxMonsterCount = 1, bool isplayer = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SpawnPointId = spawnPointId;
		Position = position;
		SpawnRange = spawnRange;
		Isplayer = isplayer;
		MaxMonsterCount = maxMonsterCount;
		return this;
	}

	public SpawnPoint SetSpawnPointId(string spawnPointId)
	{
		SpawnPointId = spawnPointId;
		return this;
	}

	public SpawnPoint SetPosition(Vec3 position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Position = position;
		return this;
	}

	public SpawnPoint SetIsplayer(bool isplayer)
	{
		Isplayer = isplayer;
		return this;
	}

	public SpawnPoint SetSpawnRange(float spawnRange)
	{
		SpawnRange = spawnRange;
		return this;
	}

	public SpawnPoint SetMonsterProbabilityQueue(MonsterProbabilityQueue monsterProbabilityQueue)
	{
		MonsterProbabilityQueue = monsterProbabilityQueue;
		return this;
	}

	public SpawnPoint SetMonsterProBabilityHandle(IMonsterProBabilityHandle monsterProBabilityHandle)
	{
		MonsterProBabilityHandle = monsterProBabilityHandle;
		return this;
	}
}
