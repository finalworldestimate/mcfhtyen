using HarmonyLib;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Behaviors;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;

namespace StoryCamera.NewBanditSystem.NewBanditGlobals.GetDataInAdvance.Harmonys;

[HarmonyPatch(typeof(PlayerEncounter), "DoMeetingInternal")]
public static class PlayerEncounterDoMeetingInternalPatch
{
	private static bool Prefix(PartyBase ____encounteredParty)
	{
		if (CreateNewBanditBehaviors.BanditParty.ContainsValue(____encounteredParty.MobileParty))
		{
			GameMenu.SwitchToMenu("encounter");
			return false;
		}
		return true;
	}
}
