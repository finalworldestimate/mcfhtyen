using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace BaseOverhaul.GameData;

public class GameSelfSettlementData
{
	public static GameSelfSettlementData instance = new GameSelfSettlementData();

	[SaveableField(1)]
	public int PlayerSettlementVillageLevel = 0;

	[SaveableField(2)]
	public int PlayerSettlementLordShallLevel = 0;

	[SaveableField(3)]
	public int PlayerSettlementInnerHouseLevel = 0;

	[SaveableField(4)]
	public int PlayerSettlementFarmlandLevel = 0;

	[SaveableField(5)]
	public int PlayerSettlementQuarryLevel = 0;

	[SaveableField(6)]
	public int PlayerSettlementLoggingYardLevel = 0;

	[SaveableField(7)]
	public int PlayerSettlementArmyLevel = 0;

	[SaveableField(8)]
	public int PlayerSettlementMarketLevel = 0;

	[SaveableField(9)]
	public int PlayerSettlementCurePlaceLevel = 0;

	[SaveableField(10)]
	public int PlayerSettlementPlayerHouseLevel = 0;

	[SaveableField(96)]
	public string PlayerSettlementCurrentProjectSpriteID;

	[SaveableField(97)]
	public CampaignTime PlayerSettlementCurrentProjectStartTime;

	[SaveableField(98)]
	public int PlayerSettlementCurrentProjectRemainTime = 0;

	[SaveableField(99)]
	public string PlayerSettlementCurrentProjectName = ((object)new TextObject("{=strPlayerSettlementCurrentProjectName}Nothing", (Dictionary<string, object>)null)).ToString();

	[SaveableField(100)]
	public string PlayerSettlementName;

	[SaveableField(101)]
	public string PlayerLordName;

	[SaveableField(102)]
	public MobileParty playerSettlementMobileParty;
}
