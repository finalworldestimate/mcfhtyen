using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(ConversationHelper))]
public class CustomConversationHelper
{
	[HarmonyPrefix]
	[HarmonyPatch("GetConversationCharacterPartyLeader")]
	public static bool GetConversationCharacterPartyLeader(PartyBase party, ref CharacterObject __result)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (party == null)
		{
			__result = null;
			return true;
		}
		if (party.LeaderHero != null)
		{
			__result = party.LeaderHero.CharacterObject;
			return false;
		}
		CharacterObject val = null;
		if (party.MemberRoster.TotalManCount > 0)
		{
			foreach (TroopRosterElement item in party.MemberRoster.GetTroopRoster())
			{
				if (val == null || ((BasicCharacterObject)item.Character).Level > ((BasicCharacterObject)val).Level)
				{
					val = item.Character;
					GameModel val2 = Campaign.Current.SandBoxManager.GameStarter.Models.Where((GameModel i) => ((object)i).GetType() == typeof(DefaultCharacterStatsModel)).First();
					if (val.Tier == ((CharacterStatsModel)(DefaultCharacterStatsModel)val2).MaxCharacterTier)
					{
						break;
					}
				}
			}
		}
		__result = val;
		return false;
	}
}
