using System.Collections.Generic;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.CustomGameModels;

public class CustomDefaultEncounterModel : DefaultEncounterModel
{
	public override IEnumerable<PartyBase> GetDefenderPartiesOfSettlement(Settlement settlement, BattleTypes mapEventType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (settlement.IsFortification)
		{
			return settlement.Town.GetDefenderParties(mapEventType);
		}
		if (settlement.IsVillage)
		{
			return settlement.Village.GetDefenderParties(mapEventType);
		}
		if (settlement.IsHideout)
		{
			return settlement.Hideout.GetDefenderParties(mapEventType);
		}
		if (((MBObjectBase)settlement).StringId.Contains("witch"))
		{
			return GetDefenderParties(settlement, mapEventType);
		}
		return null;
	}

	public IEnumerable<PartyBase> GetDefenderParties(Settlement settlement, BattleTypes battleType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		foreach (MobileParty mobileParty in settlement.Parties)
		{
			if (mobileParty.IsBandit || mobileParty.IsBanditBossParty)
			{
				yield return mobileParty.Party;
			}
		}
	}
}
