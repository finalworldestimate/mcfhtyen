using QuestSystem.QuestManager;
using SettlementSelfBuild.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.GameModels;

public class SikaEncounterGameMenuModel : DefaultEncounterGameMenuModel
{
	public override string GetEncounterMenu(PartyBase attackerParty, PartyBase defenderParty, out bool startBattle, out bool joinBattle)
	{
		Settlement settlement = ((DefaultEncounterGameMenuModel)this).GetEncounteredPartyBase(attackerParty, defenderParty).Settlement;
		bool flag = defenderParty.MobileParty != null && attackerParty.MobileParty != null;
		bool flag2 = defenderParty.MobileParty != null && defenderParty.MobileParty.Party.NumberOfHealthyMembers > 0 && attackerParty.MobileParty.Party.NumberOfHealthyMembers > 0;
		string result;
		if (settlement != null && settlement.SettlementComponent != null && ((MBObjectBase)settlement).StringId.Contains("elf"))
		{
			result = "Sika_elfsettlement_menu";
			startBattle = false;
			joinBattle = false;
		}
		else if (settlement != null && settlement.SettlementComponent != null && ((MBObjectBase)settlement).StringId.Contains("witch"))
		{
			result = "Sika_witchsettlement_menu";
			startBattle = false;
			joinBattle = false;
		}
		else if (settlement != null && settlement.SettlementComponent != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 0 && settlement.IsSelfSettlement())
		{
			result = "Sika_presettlement_menu";
			startBattle = false;
			joinBattle = false;
		}
		else if (settlement != null && settlement.IsSelfSettlement())
		{
			result = "Sika_settlement_menu";
			startBattle = false;
			joinBattle = false;
		}
		else if (flag && flag2 && (((MBObjectBase)defenderParty.MobileParty).StringId.Contains("SikaBanditParty_") || ((MBObjectBase)attackerParty.MobileParty).StringId.Contains("SikaBanditParty_")))
		{
			result = "SikaBanditParty";
			startBattle = true;
			joinBattle = false;
		}
		else if (flag && flag2 && (((MBObjectBase)defenderParty.MobileParty).StringId.Contains("SikaBanditLeaderParty_") || ((MBObjectBase)attackerParty.MobileParty).StringId.Contains("SikaBanditLeaderParty_")))
		{
			result = "SikaBanditLeaderParty";
			startBattle = true;
			joinBattle = false;
		}
		else if (flag && flag2 && (((MBObjectBase)defenderParty.MobileParty).StringId.Contains("story_slave_bandit_fighter_") || ((MBObjectBase)attackerParty.MobileParty).StringId.Contains("story_slave_bandit_fighter_")))
		{
			result = "SlaveBanditFighter";
			startBattle = true;
			joinBattle = false;
		}
		else if (flag && flag2 && (((MBObjectBase)defenderParty.MobileParty).StringId.Contains("story_SlaveLeader") || ((MBObjectBase)attackerParty.MobileParty).StringId.Contains("story_SlaveLeader")))
		{
			result = "SlaveLeaderAmbush";
			startBattle = true;
			joinBattle = false;
		}
		else if (flag && flag2 && (((MBObjectBase)defenderParty.MobileParty).StringId.Contains("story_villager_trader_chaser") || ((MBObjectBase)attackerParty.MobileParty).StringId.Contains("story_villager_trader_chaser")))
		{
			result = "TraderSlaveChaser";
			startBattle = true;
			joinBattle = false;
		}
		else if (flag && flag2 && defenderParty.MapEvent == null && (isSpecialMinor(defenderParty.MobileParty.ActualClan) || isSpecialMinor(attackerParty.MobileParty.ActualClan)))
		{
			result = "SpecialClanEncounterMenu";
			startBattle = true;
			joinBattle = false;
		}
		else if (flag && flag2 && (((MBObjectBase)defenderParty.MobileParty).StringId.Contains("mobileparty_save_elin") || ((MBObjectBase)attackerParty.MobileParty).StringId.Contains("mobileparty_save_elin")))
		{
			result = "SaveElinDaughterMenu";
			startBattle = true;
			joinBattle = false;
		}
		else
		{
			result = ((DefaultEncounterGameMenuModel)this).GetEncounterMenu(attackerParty, defenderParty, ref startBattle, ref joinBattle);
		}
		return result;
	}

	public static bool isSpecialMinor(Clan clan)
	{
		if (clan != null && ((MBObjectBase)clan).StringId != null)
		{
			bool flag = ((MBObjectBase)clan).StringId.Contains("dark_wave_knight");
			bool flag2 = ((MBObjectBase)clan).StringId.Contains("devour_demons_army");
			bool flag3 = ((MBObjectBase)clan).StringId.Contains("blood_lotus_revenge_legion");
			bool flag4 = ((MBObjectBase)clan).StringId.Contains("white_frost_temple_army");
			bool flag5 = ((MBObjectBase)clan).StringId.Contains("evil_flame_invader");
			bool flag6 = ((MBObjectBase)clan).StringId.Contains("obscure_soul_inquisition");
			if (flag || flag2 || flag3 || flag4 || flag5 || flag6)
			{
				return true;
			}
		}
		return false;
	}
}
