using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace BaseOverhaul.SceneMissionLogic;

public class TorchLogic : MissionLogic
{
	private int _totalNumberTorch = 20;

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		((MissionBehavior)this).OnAgentBuild(agent, banner);
		if (agent.IsHuman)
		{
			bool isHero = agent.Character.IsHero;
			bool isPlayerControlled = agent.IsPlayerControlled;
			if (!isHero && !isPlayerControlled)
			{
				RaiseTorch(agent, banner);
			}
		}
	}

	public void RaiseTorch(Agent agent, Banner banner)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		_totalNumberTorch++;
		bool flag = _totalNumberTorch > 9;
		MissionWeapon val = agent.Equipment[(EquipmentIndex)4];
		bool isEmpty = ((MissionWeapon)(ref val)).IsEmpty;
		if (flag && isEmpty)
		{
			_totalNumberTorch = 0;
			MissionWeapon val2 = default(MissionWeapon);
			((MissionWeapon)(ref val2))._002Ector(MBObjectManager.Instance.GetObject<ItemObject>("mod_torch_2"), (ItemModifier)null, banner);
			agent.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val2);
			Light val3 = Light.CreatePointLight(20f);
			val3.Intensity = 50f;
			val3.LightColor = new Vec3(1f, 0.58f, 0.216f, -1f);
			agent.GetWeaponEntityFromEquipmentSlot((EquipmentIndex)4).AddLight(val3);
		}
	}
}
