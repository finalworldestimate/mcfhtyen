using System.Collections.Generic;
using StoryCamera.InstanceZonesSystem.Components.MonsterSystemComponentPackage;
using StoryCamera.InstanceZonesSystem.Realization;
using StoryCamera.MistyForest.Globals;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.MistyForest.MissionLogics;

internal class InitializationMissionLogic : MissionLogic
{
	private bool IsInitialization = false;

	public override void OnMissionTick(float dt)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitialization)
		{
			Agent.Main.TeleportToPosition(new Vec3(529f, 630f, 41f, -1f));
			InstanceZones.Current.Initialize();
			InstanceZones.Current.FindComponent<MonsterSystemComponent>().CreateSpawnPoint(InstanceZones.Current.victoryTimes);
			Vec3 val = default(Vec3);
			((Vec3)(ref val))._002Ector(0.4f, 0.5f, 0.4f, -1f);
			((MissionBehavior)this).Mission.Scene.SetFog(500f, ref val, 2f);
			((MissionBehavior)this).Mission.Scene.SetFogAdvanced(0f, 0f, -38f);
			IsInitialization = true;
		}
	}

	public override InquiryData OnEndMissionRequest(out bool canLeave)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (!GlobalDatas.IsSignOut)
		{
			canLeave = false;
			MBInformationManager.AddQuickInformation(new TextObject("{=strMistyForest002}你需要击杀怪物才能找到脱离的方法……", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
		}
		else
		{
			canLeave = true;
		}
		return null;
	}
}
