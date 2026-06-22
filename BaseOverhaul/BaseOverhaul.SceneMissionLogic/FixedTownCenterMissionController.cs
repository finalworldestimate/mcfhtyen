using SandBox.Missions.MissionLogics.Towns;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BaseOverhaul.SceneMissionLogic;

public class FixedTownCenterMissionController : TownCenterMissionController
{
	public override void AfterStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		EquipmentElement horse = Hero.MainHero.BattleEquipment.Horse;
		EquipmentElement equipmentFromSlot = Hero.MainHero.BattleEquipment.GetEquipmentFromSlot((EquipmentIndex)11);
		Mission current = Mission.Current;
		Vec3 val = Agent.Main.LookDirection;
		Vec2 asVec = ((Vec3)(ref val)).AsVec2;
		if (!((EquipmentElement)(ref horse)).IsEmpty)
		{
			EquipmentElement val2 = horse;
			val = Agent.Main.Position;
			Agent val3 = current.SpawnMonster(val2, equipmentFromSlot, ref val, ref asVec, -1);
		}
	}
}
