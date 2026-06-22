using System.Collections.Generic;
using BaseOverhaul.Utils;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace TheLandOfSika.CustomGameModels;

internal class CustomPartyVisibility : DefaultMapVisibilityModel
{
	public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		ExplainedNumber partySpottingRange = ((DefaultMapVisibilityModel)this).GetPartySpottingRange(party, includeDescriptions);
		if (party == MobileParty.MainParty && PetsData.PlayerPet != null)
		{
			if (PetsData.PlayerPet.PetBaseGrade == 4)
			{
				((ExplainedNumber)(ref partySpottingRange)).Add(4f, new TextObject("{=strSikaPetState000}Pet Perfect State", (Dictionary<string, object>)null), (TextObject)null);
			}
			else if (PetsData.PlayerPet.PetBaseGrade == 3)
			{
				((ExplainedNumber)(ref partySpottingRange)).Add(2f, new TextObject("{=strSikaPetState001}Pet Satisfied State", (Dictionary<string, object>)null), (TextObject)null);
			}
			else if (PetsData.PlayerPet.PetBaseGrade == 2)
			{
				((ExplainedNumber)(ref partySpottingRange)).Add(1f, new TextObject("{=strSikaPetState002}Pet Basic State", (Dictionary<string, object>)null), (TextObject)null);
			}
			else if (PetsData.PlayerPet.PetBaseGrade == 1)
			{
				((ExplainedNumber)(ref partySpottingRange)).Add(-1f, new TextObject("{=strSikaPetState003}Pet Depressed State", (Dictionary<string, object>)null), (TextObject)null);
			}
			else
			{
				((ExplainedNumber)(ref partySpottingRange)).Add(-3f, new TextObject("{=strSikaPetState004}Pet Deadly State", (Dictionary<string, object>)null), (TextObject)null);
			}
		}
		if (party != null && party.LeaderHero != null && party.LeaderHero.Culture.HasFeat(CustomDefaultFeats.Cultural.CustomBattanianNegativeFeatTwo))
		{
			((ExplainedNumber)(ref partySpottingRange)).Add(-1f, new TextObject("{=strCustomFeats010}Blind Charge", (Dictionary<string, object>)null), (TextObject)null);
		}
		return partySpottingRange;
	}
}
