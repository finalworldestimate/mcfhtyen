using System;
using System.Security.Cryptography;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage.MosnterPackage;

internal class PatrolComponent : AgentComponent
{
	private static Random ran2 = new Random(GetRandomSeed());

	private MissionTimer missionTimer = new MissionTimer((float)ran2.Next(4, 11));

	public InstanceZonesMonster InstanceZonesMonster { get; set; }

	public float Range { get; private set; }

	public Vec3 BirthPoint { get; private set; }

	private PatrolComponent(Agent agent)
		: base(agent)
	{
	}//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	//IL_0019: Expected O, but got Unknown


	public PatrolComponent(Agent agent, InstanceZonesMonster instanceZonesMonster)
		: base(agent)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		InstanceZonesMonster = instanceZonesMonster;
		Range = InstanceZonesMonster.Range;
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

	public override void OnHit(Agent affectorAgent, int damage, in MissionWeapon affectorWeapon)
	{
		base.Agent.SetWatchState((WatchState)2);
	}

	public override void OnTickAsAI(float dt)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if ((int)base.Agent.CurrentWatchState == 0)
		{
			_ = BirthPoint;
			if (BirthPoint == Vec3.Zero)
			{
				BirthPoint = base.Agent.Position;
			}
			float num = CalculationRange(Range);
			float num2 = CalculationRange(Range);
			Vec3 birthPoint = BirthPoint;
			float num3 = ((Vec3)(ref birthPoint)).X + num;
			birthPoint = BirthPoint;
			float num4 = ((Vec3)(ref birthPoint)).Y + num2;
			birthPoint = BirthPoint;
			Vec3 val = default(Vec3);
			((Vec3)(ref val))._002Ector(num3, num4, ((Vec3)(ref birthPoint)).Z, BirthPoint.w);
			Vec2 asVec = ((Vec3)(ref val)).AsVec2;
			Vec3 val2 = val - base.Agent.Position;
			if (missionTimer.Check(true))
			{
				missionTimer = new MissionTimer((float)ran2.Next(4, 11));
				base.Agent.SetTargetPositionAndDirectionSynched(ref asVec, ref val2);
				base.Agent.SetLookToPointOfInterest(val);
				Agent agent = base.Agent;
				Vec2 asVec2 = ((Vec3)(ref val2)).AsVec2;
				agent.SetMovementDirection(ref asVec2);
			}
		}
		else if ((int)base.Agent.MovementLockedState > 0)
		{
			base.Agent.ClearTargetFrame();
			base.Agent.ResetLookAgent();
			base.Agent.DisableLookToPointOfInterest();
		}
	}
}
