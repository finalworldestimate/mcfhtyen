using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace TheLandOfSika.MobilePartyExtension;

public class SpecialClanPartyComponent : WarPartyComponent
{
	[SaveableProperty(1)]
	public static int strinIdNumber { get; set; }

	public override Hero PartyOwner
	{
		get
		{
			Clan actualClan = ((PartyComponent)this).MobileParty.ActualClan;
			if (actualClan == null)
			{
				return null;
			}
			return actualClan.Leader;
		}
	}

	public override TextObject Name => new TextObject(((MBObjectBase)((PartyComponent)this).MobileParty).StringId, (Dictionary<string, object>)null);

	public override Settlement HomeSettlement { get; }

	public static MobileParty CreateSpecialClanParty(string stringId, Clan clan)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		return MobileParty.CreateParty(stringId + strinIdNumber, (PartyComponent)(object)new SpecialClanPartyComponent(), (OnPartyComponentCreatedDelegate)delegate(MobileParty mobileParty)
		{
			mobileParty.ActualClan = clan;
			strinIdNumber++;
		});
	}

	internal SpecialClanPartyComponent()
	{
	}
}
