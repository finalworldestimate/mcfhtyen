using System.Collections.Generic;
using SandBox.View;
using SandBox.View.Missions;
using SandBox.View.Missions.Sound.Components;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.MissionViews.Sound;
using TaleWorlds.MountAndBlade.View.MissionViews.Sound.Components;

namespace SettlementSelfBuild.Utils;

[ViewCreatorModule]
internal class SikaViewCreatorModule
{
	[ViewMethod("SepcialMission")]
	public static MissionView[] OpenVillageMission(Mission mission)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		List<MissionView> list = new List<MissionView>();
		list.Add((MissionView)new MissionCampaignView());
		list.Add((MissionView)new MissionConversationCameraView());
		list.Add(SandBoxViewCreator.CreateMissionConversationView(mission));
		list.Add(ViewCreator.CreateMissionSingleplayerEscapeMenu(CampaignOptions.IsIronmanMode));
		list.Add(ViewCreator.CreateOptionsUIHandler());
		list.Add(ViewCreator.CreateMissionMainAgentEquipDropView(mission));
		list.Add((MissionView)new MissionSingleplayerViewHandler());
		list.Add(ViewCreator.CreateMissionAgentStatusUIHandler(mission));
		list.Add(ViewCreator.CreateMissionMainAgentEquipmentController(mission));
		list.Add(ViewCreator.CreateMissionAgentLockVisualizerView(mission));
		list.Add((MissionView)new MusicMissionView((MusicBaseComponent[])(object)new MusicBaseComponent[2]
		{
			(MusicBaseComponent)new MusicMissionSettlementComponent(),
			(MusicBaseComponent)new MusicMissionAlleyFightComponent()
		}));
		list.Add(SandBoxViewCreator.CreateMissionBarterView());
		list.Add(ViewCreator.CreateMissionLeaveView());
		list.Add((MissionView)new MissionBoundaryWallView());
		list.Add(SandBoxViewCreator.CreateMissionNameMarkerUIHandler(mission));
		list.Add((MissionView)new MissionItemContourControllerView());
		list.Add((MissionView)new MissionAgentContourControllerView());
		list.Add((MissionView)new MissionCampaignBattleSpectatorView());
		list.Add(ViewCreator.CreatePhotoModeView());
		list.Add(ViewCreator.CreateSingleplayerMissionKillNotificationUIHandler());
		return list.ToArray();
	}
}
