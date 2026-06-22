using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace BaseOverhaul.SceneMissionLogic;

public class FlagLogic : MissionLogic
{
	private int _totalNumberAttacker = 14;

	private int _totalNumberDefender = 14;

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		((MissionBehavior)this).OnAgentBuild(agent, banner);
		if (agent.IsHuman)
		{
			bool isHero = agent.Character.IsHero;
			bool isPlayerControlled = agent.IsPlayerControlled;
			bool isSoldier = agent.Character.IsSoldier;
			if (!isHero && !isPlayerControlled && isSoldier)
			{
				RaiseBanner(agent, banner);
			}
		}
	}

	public void RaiseBanner(Agent agent, Banner banner)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		bool isAttacker = agent.Team.IsAttacker;
		MissionWeapon val;
		if (isAttacker)
		{
			_totalNumberAttacker++;
			bool flag = _totalNumberAttacker > 14;
			val = agent.Equipment[(EquipmentIndex)4];
			bool isEmpty = ((MissionWeapon)(ref val)).IsEmpty;
			if (flag && isEmpty)
			{
				_totalNumberAttacker = 0;
				MissionWeapon val2 = default(MissionWeapon);
				((MissionWeapon)(ref val2))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_banner_2"), (ItemModifier)null, banner);
				agent.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val2);
			}
		}
		if (!isAttacker)
		{
			_totalNumberDefender++;
			bool flag2 = _totalNumberDefender > 14;
			val = agent.Equipment[(EquipmentIndex)4];
			bool isEmpty2 = ((MissionWeapon)(ref val)).IsEmpty;
			if (flag2 && isEmpty2)
			{
				_totalNumberDefender = 0;
				MissionWeapon val3 = default(MissionWeapon);
				((MissionWeapon)(ref val3))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_banner_2"), (ItemModifier)null, banner);
				agent.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val3);
			}
		}
	}
}
