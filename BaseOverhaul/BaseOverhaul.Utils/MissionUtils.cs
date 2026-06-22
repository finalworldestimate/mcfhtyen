using System.Linq;
using BaseOverhaul.SceneMissionLogic;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Towns;
using SandBox.Tournaments.MissionLogics;
using TaleWorlds.MountAndBlade;

namespace BaseOverhaul.Utils;

public static class MissionUtils
{
	public static TorchFlagSetting.MissionType GetMissionType(this Mission mission)
	{
		if (mission.SceneName.Contains("battle_terrain_"))
		{
			return TorchFlagSetting.MissionType.FieldBattle;
		}
		if (mission.IsSiege())
		{
			return TorchFlagSetting.MissionType.Siege;
		}
		if (mission.IsHideout())
		{
			return TorchFlagSetting.MissionType.Hideout;
		}
		if (mission.IsTournament())
		{
			return TorchFlagSetting.MissionType.Tournament;
		}
		if (mission.IsHideout())
		{
			return TorchFlagSetting.MissionType.Hideout;
		}
		if (mission.IsTownVisit())
		{
			return TorchFlagSetting.MissionType.TownVisit;
		}
		if (mission.IsVillageVisit())
		{
			return TorchFlagSetting.MissionType.VillageVisit;
		}
		if (mission.IsCustomBattle())
		{
			return TorchFlagSetting.MissionType.CustomBattle;
		}
		return TorchFlagSetting.MissionType.Unknown;
	}

	public static bool IsFieldBattle(this Mission mission)
	{
		return mission.IsFieldBattle;
	}

	public static bool IsSiege(this Mission mission)
	{
		return mission.MissionLogics.OfType<SiegeMissionController>().Any();
	}

	public static bool IsHideout(this Mission mission)
	{
		return mission.MissionLogics.OfType<HideoutMissionController>().Any();
	}

	public static bool IsTournament(this Mission mission)
	{
		return mission.MissionLogics.OfType<TournamentFightMissionController>().Any();
	}

	public static bool IsCustomBattle(this Mission mission)
	{
		return mission.MissionLogics.OfType<CustomBattleAgentLogic>().Any();
	}

	public static bool IsTownVisit(this Mission mission)
	{
		return mission.MissionLogics.OfType<TownCenterMissionController>().Any();
	}

	public static bool IsVillageVisit(this Mission mission)
	{
		return mission.MissionLogics.OfType<VillageMissionController>().Any();
	}
}
