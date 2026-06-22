using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(MakePeaceAction))]
public class CustomMakePeaceAction
{
	[HarmonyPrefix]
	[HarmonyPatch("ApplyInternal")]
	public static bool ApplyInternal_Prefix(IFaction faction1, IFaction faction2)
	{
		bool flag = faction1.StringId.Contains("slave_clan_mnr_01") || faction2.StringId.Contains("slave_clan_mnr_01");
		bool flag2 = faction1.StringId.Contains("dark_wave_knight") || faction2.StringId.Contains("dark_wave_knight");
		bool flag3 = faction1.StringId.Contains("devour_demons_army") || faction2.StringId.Contains("devour_demons_army");
		bool flag4 = faction1.StringId.Contains("blood_lotus_revenge_legion") || faction2.StringId.Contains("blood_lotus_revenge_legion");
		bool flag5 = faction1.StringId.Contains("white_frost_temple_army") || faction2.StringId.Contains("white_frost_temple_army");
		bool flag6 = faction1.StringId.Contains("evil_flame_invader") || faction2.StringId.Contains("evil_flame_invader");
		bool flag7 = faction1.StringId.Contains("obscure_soul_inquisition") || faction2.StringId.Contains("obscure_soul_inquisition");
		if (flag || flag2 || flag3 || flag4 || flag5 || flag6 || flag7)
		{
			return false;
		}
		return true;
	}
}
