using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(DeclareWarAction))]
public class CustomDeclareWarAction
{
	[HarmonyPrefix]
	[HarmonyPatch("ApplyInternal")]
	public static bool ApplyInternal_Prefix(IFaction faction, IFaction provocatorFaction)
	{
		bool flag = faction.StringId.Contains("slave_clan_mnr_01") || provocatorFaction.StringId.Contains("slave_clan_mnr_01");
		bool flag2 = faction.StringId.Contains("dark_wave_knight") || provocatorFaction.StringId.Contains("dark_wave_knight");
		bool flag3 = faction.StringId.Contains("devour_demons_army") || provocatorFaction.StringId.Contains("devour_demons_army");
		bool flag4 = faction.StringId.Contains("blood_lotus_revenge_legion") || provocatorFaction.StringId.Contains("blood_lotus_revenge_legion");
		bool flag5 = faction.StringId.Contains("white_frost_temple_army") || provocatorFaction.StringId.Contains("white_frost_temple_army");
		bool flag6 = faction.StringId.Contains("evil_flame_invader") || provocatorFaction.StringId.Contains("evil_flame_invader");
		bool flag7 = faction.StringId.Contains("obscure_soul_inquisition") || provocatorFaction.StringId.Contains("obscure_soul_inquisition");
		if (flag || flag2 || flag3 || flag4 || flag5 || flag6 || flag7)
		{
			return false;
		}
		return true;
	}
}
