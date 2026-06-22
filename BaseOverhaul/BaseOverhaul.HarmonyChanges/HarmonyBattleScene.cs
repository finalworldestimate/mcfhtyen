using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ModuleManager;

namespace BaseOverhaul.HarmonyChanges;

[HarmonyPatch(typeof(Campaign))]
public class HarmonyBattleScene
{
	[HarmonyPrefix]
	[HarmonyPatch("InitializeScenes")]
	private static bool Postfix(Campaign __instance)
	{
		GameSceneDataManager.Instance.LoadSPBattleScenes(ModuleHelper.GetModuleFullPath("TheLandOfSika") + "ModuleData/Sika_battle_scenes.xml");
		GameSceneDataManager.Instance.LoadConversationScenes(ModuleHelper.GetModuleFullPath("Sandbox") + "ModuleData/conversation_scenes.xml");
		GameSceneDataManager.Instance.LoadMeetingScenes(ModuleHelper.GetModuleFullPath("Sandbox") + "ModuleData/meeting_scenes.xml");
		return false;
	}
}
