using BaseOverhaul.Utils;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(Campaign))]
public class CustomCampaign
{
	[HarmonyPostfix]
	[HarmonyPatch("InitializeDefaultCampaignObjects")]
	public static void LoadXml_Postfix()
	{
		CustomDefaultFeats customDefaultFeats = new CustomDefaultFeats();
	}
}
