using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Overlay;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.Behaviors;

public class SpecialClanBehavior : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConsequenceDelegate _003C_003E9__11_0;

		public static OnConsequenceDelegate _003C_003E9__11_1;

		public static OnConditionDelegate _003C_003E9__11_2;

		public static OnConsequenceDelegate _003C_003E9__11_3;

		public static OnConditionDelegate _003C_003E9__24_0;

		public static OnConditionDelegate _003C_003E9__24_1;

		public static OnConditionDelegate _003C_003E9__24_2;

		public static OnConditionDelegate _003C_003E9__24_3;

		public static OnConditionDelegate _003C_003E9__24_4;

		public static OnConditionDelegate _003C_003E9__24_5;

		internal void _003CSpecialClanEncounterMenu_003Eb__11_0(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("try_to_get_away_specialclan");
		}

		internal void _003CSpecialClanEncounterMenu_003Eb__11_1(MenuCallbackArgs args)
		{
			PlayerEncounter.PlayerSurrender = true;
			PlayerEncounter.Update();
		}

		internal bool _003CSpecialClanEncounterMenu_003Eb__11_2(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			args.optionLeaveType = (LeaveType)16;
			return MobileParty.MainParty.MapEvent != null && (int)PartyBase.MainParty.Side == 1;
		}

		internal void _003CSpecialClanEncounterMenu_003Eb__11_3(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("SpecialClanEncounterMenu");
		}

		internal bool _003CAddSpecialClanDialog_003Eb__24_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_04_cav_01";
		}

		internal bool _003CAddSpecialClanDialog_003Eb__24_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_05_inf_02";
		}

		internal bool _003CAddSpecialClanDialog_003Eb__24_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_06_cav_03";
		}

		internal bool _003CAddSpecialClanDialog_003Eb__24_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_07_inf_04";
		}

		internal bool _003CAddSpecialClanDialog_003Eb__24_4()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_08_cav_05";
		}

		internal bool _003CAddSpecialClanDialog_003Eb__24_5()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_09_inf_06";
		}
	}

	public static Dictionary<string, List<MobileParty>> ClanParties = new Dictionary<string, List<MobileParty>>();

	private int _specialClanintEncounterVariable;

	private TroopRoster _specialClangetAwayCasualties;

	private ItemRoster _specialClangetAwayLostBaggage;

	public override void RegisterEvents()
	{
		CampaignEvents.WeeklyTickEvent.AddNonSerializedListener((object)this, (Action)CreateNewParty);
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
		CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnNewGameCreated);
		CampaignEvents.KingdomCreatedEvent.AddNonSerializedListener((object)this, (Action<Kingdom>)onPlayerKingdomCreated);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<Dictionary<string, List<MobileParty>>>("_ClanParties", ref ClanParties);
		dataStore.SyncData<int>("_specialClanintEncounterVariable", ref _specialClanintEncounterVariable);
		dataStore.SyncData<TroopRoster>("_specialClangetAwayCasualties", ref _specialClangetAwayCasualties);
		dataStore.SyncData<ItemRoster>("_specialClangetAwayLostBaggage", ref _specialClangetAwayLostBaggage);
	}

	public void OnNewGameCreated(CampaignGameStarter starter)
	{
		foreach (Clan item in Clan.All)
		{
			if (!isSpecialMinor(item))
			{
				continue;
			}
			foreach (Clan item2 in Clan.All)
			{
				if (item2.IsMinorFaction)
				{
					FactionManager.DeclareWar((IFaction)(object)item2, (IFaction)(object)item, false);
				}
			}
			foreach (Kingdom item3 in Kingdom.All)
			{
				FactionManager.DeclareWar((IFaction)(object)item3, (IFaction)(object)item, false);
			}
		}
	}

	public void CreateNewParty()
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		foreach (Clan item in Clan.All)
		{
			if (!isSpecialMinor(item))
			{
				continue;
			}
			if (ClanParties == null)
			{
				ClanParties = new Dictionary<string, List<MobileParty>>();
			}
			else if (ClanParties != null && ClanParties.ContainsKey(((MBObjectBase)item).StringId))
			{
				List<MobileParty> list = new List<MobileParty>();
				foreach (MobileParty item2 in ClanParties[((MBObjectBase)item).StringId])
				{
					if (item2.IsActive && item2.Party.NumberOfAllMembers > 1)
					{
						list.Add(item2);
					}
					else
					{
						MobileParty val = BanditPartyComponent.CreateLooterParty("specialMinorParties", item, Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)Settlement.All), false);
						val.InitializeMobilePartyAroundPosition(item.DefaultPartyTemplate, item.InitialPosition, 20f, 0f, -1);
						list.Add(val);
					}
					ClanParties[((MBObjectBase)item).StringId] = list;
				}
			}
			else
			{
				List<MobileParty> list2 = new List<MobileParty>();
				for (int i = 0; i < 3; i++)
				{
					MobileParty val2 = BanditPartyComponent.CreateLooterParty("specialMinorParties", item, Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)Settlement.All), false);
					val2.InitializeMobilePartyAroundPosition(item.DefaultPartyTemplate, item.InitialPosition, 20f, 0f, -1);
					list2.Add(val2);
				}
				ClanParties.Add(((MBObjectBase)item).StringId, list2);
			}
		}
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		AddSpecialClanDialog(campaignGameStarter);
		SpecialClanEncounterMenu(campaignGameStarter);
	}

	public static bool isSpecialMinor(Clan clan)
	{
		if (clan != null)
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

	public static bool isNonMobilePartyClan(Clan clan)
	{
		if (clan != null)
		{
			bool flag = ((MBObjectBase)clan).StringId.Contains("slave_clan_mnr_01");
			bool flag2 = ((MBObjectBase)clan).StringId.Contains("dark_wave_knight");
			bool flag3 = ((MBObjectBase)clan).StringId.Contains("devour_demons_army");
			bool flag4 = ((MBObjectBase)clan).StringId.Contains("blood_lotus_revenge_legion");
			bool flag5 = ((MBObjectBase)clan).StringId.Contains("white_frost_temple_army");
			bool flag6 = ((MBObjectBase)clan).StringId.Contains("evil_flame_invader");
			bool flag7 = ((MBObjectBase)clan).StringId.Contains("obscure_soul_inquisition");
			if (flag || flag2 || flag3 || flag4 || flag5 || flag6 || flag7)
			{
				return true;
			}
		}
		return false;
	}

	private void SpecialClanEncounterMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0051: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_00d9: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_016e: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_01b2: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0203: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		campaignGameStarter.AddGameMenu("SpecialClanEncounterMenu", "{=strTheLandOfSikaMenu1101}You have encountered powerful evil forces!", new OnInitDelegate(game_menu_encounter_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SpecialClanEncounterMenu", "attack", "{=strTheLandOfSikaMenu1102}Attack!", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(game_menu_encounter_attack_on_consequence), false, -1, false);
		OnConditionDelegate val = game_menu_encounter_leave_your_soldiers_behind_on_condition;
		object obj = _003C_003Ec._003C_003E9__11_0;
		if (obj == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				GameMenu.SwitchToMenu("try_to_get_away_specialclan");
			};
			_003C_003Ec._003C_003E9__11_0 = val2;
			obj = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("SpecialClanEncounterMenu", "leave_soldiers_behind", "{=qNgGoqmI}Try to get away.", val, (OnConsequenceDelegate)obj, false, -1, false);
		OnConditionDelegate val3 = game_menu_encounter_surrender_on_condition;
		object obj2 = _003C_003Ec._003C_003E9__11_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				PlayerEncounter.PlayerSurrender = true;
				PlayerEncounter.Update();
			};
			_003C_003Ec._003C_003E9__11_1 = val4;
			obj2 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("SpecialClanEncounterMenu", "surrender", "{=strTheLandOfSikaMenu1103}Surrender.。", val3, (OnConsequenceDelegate)obj2, false, -1, false);
		object obj3 = _003C_003Ec._003C_003E9__11_2;
		if (obj3 == null)
		{
			OnConditionDelegate val5 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Invalid comparison between Unknown and I4
				args.optionLeaveType = (LeaveType)16;
				return MobileParty.MainParty.MapEvent != null && (int)PartyBase.MainParty.Side == 1;
			};
			_003C_003Ec._003C_003E9__11_2 = val5;
			obj3 = (object)val5;
		}
		campaignGameStarter.AddGameMenuOption("SpecialClanEncounterMenu", "leave", "{=strTheLandOfSikaMenu1104}Temporarily Leave.", (OnConditionDelegate)obj3, new OnConsequenceDelegate(MenuHelper.EncounterLeaveConsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("try_to_get_away_specialclan", "{=bwuawgrW}As the highest tactics skilled member {HIGHEST_TACTICS_SKILLED_MEMBER} ({HIGHEST_TACTICS_SKILL}) devise a plan to disperse into the wilderness to break away from your enemies. You and most men may escape with your lives, but as many as {NEEEDED_MEN_COUNT} {SOLDIER_OR_SOLDIERS} may be lost and part of your baggage could be captured.", new OnInitDelegate(game_menu_leave_soldiers_behind_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("try_to_get_away_specialclan", "try_to_get_away_specialclan_accept", "{=DbOv36TA}Go ahead with that.", new OnConditionDelegate(game_menu_try_to_get_away_accept_on_condition), new OnConsequenceDelegate(game_menu_encounter_leave_your_soldiers_behind_accept_on_consequence), false, -1, false);
		OnConditionDelegate val6 = game_menu_try_to_get_away_reject_on_condition;
		object obj4 = _003C_003Ec._003C_003E9__11_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				GameMenu.SwitchToMenu("SpecialClanEncounterMenu");
			};
			_003C_003Ec._003C_003E9__11_3 = val7;
			obj4 = (object)val7;
		}
		campaignGameStarter.AddGameMenuOption("try_to_get_away_specialclan", "try_to_get_away_specialclan_reject", "{=f1etg9oL}Think of something else.", val6, (OnConsequenceDelegate)obj4, true, -1, false);
		campaignGameStarter.AddGameMenu("try_to_get_away_specialclan_debrief", "{=ruU70rFl}You disperse into the shrubs and bushes. The enemies halt and seem to hesitate for a while before resuming their pursuit. {CASUALTIES_AND_LOST_BAGGAGE}", new OnInitDelegate(game_menu_get_away_debrief_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("try_to_get_away_specialclan_debrief", "try_to_get_away_specialclan_continue", "{=veWOovVv}Continue...", new OnConditionDelegate(game_menu_try_to_get_away_continue_on_condition), new OnConsequenceDelegate(game_menu_try_to_get_away_end), false, -1, false);
	}

	private void game_menu_encounter_on_init(MenuCallbackArgs args)
	{
		if (PlayerEncounter.Current == null || ((PlayerEncounter.Battle == null || PlayerEncounter.Battle.AttackerSide.LeaderParty == PartyBase.MainParty || PlayerEncounter.Battle.DefenderSide.LeaderParty == PartyBase.MainParty) && !PlayerEncounter.MeetingDone))
		{
			PlayerEncounter.DoMeeting();
			return;
		}
		args.MenuContext.SetBackgroundMeshName("wait_ambush");
		if (PlayerEncounter.Battle == null)
		{
			if (MobileParty.MainParty.MapEvent != null)
			{
				PlayerEncounter.Init();
			}
			else
			{
				PlayerEncounter.StartBattle();
			}
		}
		PlayerEncounter.Update();
	}

	private bool game_menu_encounter_attack_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)12;
		bool flag = !Hero.MainHero.IsWounded;
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	private void game_menu_encounter_attack_on_consequence(MenuCallbackArgs args)
	{
		MenuHelper.EncounterAttackConsequence(args);
	}

	private bool game_menu_encounter_leave_your_soldiers_behind_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		args.optionLeaveType = (LeaveType)9;
		int num = (_specialClanintEncounterVariable = Campaign.Current.Models.TroopSacrificeModel.GetNumberOfTroopsSacrificedForTryingToGetAway(PlayerEncounter.Current.PlayerSide, PlayerEncounter.Battle));
		int num2 = PartyBase.MainParty.NumberOfRegularMembers;
		if (MobileParty.MainParty.Army != null)
		{
			foreach (MobileParty attachedParty in MobileParty.MainParty.Army.LeaderParty.AttachedParties)
			{
				num2 += attachedParty.Party.NumberOfRegularMembers;
			}
		}
		if (num < 0 || num2 < num)
		{
			args.Tooltip = new TextObject("{=MTbOGRCF}You don't have enough men!", (Dictionary<string, object>)null);
			args.IsEnabled = false;
		}
		return (int)PartyBase.MainParty.Side == 0 && PlayerEncounter.Battle.DefenderSide.LeaderParty == PartyBase.MainParty;
	}

	private bool game_menu_encounter_surrender_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)21;
		return MobileParty.MainParty.MapEvent != null;
	}

	private void game_menu_leave_soldiers_behind_on_init(MenuCallbackArgs args)
	{
		Hero heroWithHighestSkill = MobilePartyHelper.GetHeroWithHighestSkill(MobileParty.MainParty, DefaultSkills.Tactics);
		int num = ((heroWithHighestSkill != null) ? heroWithHighestSkill.GetSkillValue(DefaultSkills.Tactics) : 0);
		MBTextManager.SetTextVariable("HIGHEST_TACTICS_SKILL", num);
		MBTextManager.SetTextVariable("HIGHEST_TACTICS_SKILLED_MEMBER", (heroWithHighestSkill != null && heroWithHighestSkill != Hero.MainHero) ? heroWithHighestSkill.Name : GameTexts.FindText("str_you", (string)null), false);
		MBTextManager.SetTextVariable("NEEEDED_MEN_COUNT", _specialClanintEncounterVariable);
		MBTextManager.SetTextVariable("SOLDIER_OR_SOLDIERS", (_specialClanintEncounterVariable <= 1) ? GameTexts.FindText("str_soldier", (string)null) : GameTexts.FindText("str_soldiers", (string)null), false);
	}

	private bool game_menu_try_to_get_away_accept_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)16;
		return true;
	}

	private void game_menu_encounter_leave_your_soldiers_behind_accept_on_consequence(MenuCallbackArgs args)
	{
		PlayerEncounter.SacrificeTroops(_specialClanintEncounterVariable, ref _specialClangetAwayCasualties, ref _specialClangetAwayLostBaggage);
		((CampaignEventReceiver)CampaignEventDispatcher.Instance).OnPlayerDesertedBattle(_specialClanintEncounterVariable);
		if (MobileParty.MainParty.BesiegerCamp != null)
		{
			MobileParty.MainParty.BesiegerCamp = null;
		}
		if (Campaign.Current.CurrentMenuContext != null)
		{
			GameMenu.SwitchToMenu("try_to_get_away_specialclan_debrief");
		}
		else
		{
			GameMenu.ActivateGameMenu("try_to_get_away_specialclan_debrief");
		}
	}

	private bool game_menu_try_to_get_away_reject_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)16;
		return true;
	}

	private void game_menu_get_away_debrief_on_init(MenuCallbackArgs args)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		TextObject val = GameTexts.FindText("str_STR1_space_STR2", (string)null);
		if (_specialClangetAwayCasualties != (TroopRoster)null)
		{
			TextObject val2;
			if (_specialClangetAwayCasualties.Count > 0)
			{
				val2 = new TextObject("{=NhHzgs5e}When, after some time your forces regroup, you take a quick tally of your troops only to see you have lost: {CASUALTIES}.", (Dictionary<string, object>)null);
				val2.SetTextVariable("CASUALTIES", PartyBaseHelper.PrintRegularTroopCategories(_specialClangetAwayCasualties));
			}
			else
			{
				val2 = new TextObject("{=bXzAluln}When, after some time your forces regroup, you take a quick tally of your troops to see that your forces are intact.", (Dictionary<string, object>)null);
			}
			val.SetTextVariable("STR1", val2);
		}
		if (_specialClangetAwayLostBaggage != null)
		{
			TextObject val3 = TextObject.Empty;
			if (_specialClangetAwayLostBaggage.Count > 0)
			{
				val3 = new TextObject("{=mrjz1ka4}And in your lost baggage you had: {LOST_BAGGAGE}.", (Dictionary<string, object>)null);
				val3.SetTextVariable("LOST_BAGGAGE", PartyBaseHelper.PrintSummarisedItemRoster(_specialClangetAwayLostBaggage));
			}
			val.SetTextVariable("STR2", val3);
		}
		MBTextManager.SetTextVariable("CASUALTIES_AND_LOST_BAGGAGE", val, false);
	}

	private bool game_menu_try_to_get_away_continue_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)17;
		return true;
	}

	private void game_menu_try_to_get_away_end(MenuCallbackArgs args)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		foreach (MapEventParty item in PlayerEncounter.Battle.PartiesOnSide(PlayerEncounter.Battle.PlayerSide))
		{
			if (item.Party.MobileParty != null)
			{
				if (item.Party.MobileParty.BesiegerCamp != null)
				{
					item.Party.MobileParty.BesiegerCamp = null;
				}
				if (item.Party.MobileParty.CurrentSettlement != null && item.Party == PartyBase.MainParty)
				{
					LeaveSettlementAction.ApplyForParty(item.Party.MobileParty);
				}
			}
		}
		PlayerEncounter.Battle.DiplomaticallyFinished = true;
		PlayerEncounter.ProtectPlayerSide(3f);
		PlayerEncounter.Finish(true);
	}

	private void AddSpecialClanDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__24_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_04_cav_01";
			_003C_003Ec._003C_003E9__24_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSpecialClanDialog_mnr_04_cav_01_dialog1", "start", "AddSpecialClanDialog_mnr_04_cav_01_dialog2", "{=strSpecialClanTalk1101}The dark wave will rule everything in this world onto the end!", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSpecialClanDialog_mnr_04_cav_01_dialog2", "AddSpecialClanDialog_mnr_04_cav_01_dialog2", "close_window", "{=strSpecialClanTalk1102}I will destroy you!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__24_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_05_inf_02";
			_003C_003Ec._003C_003E9__24_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSpecialClanDialog_mnr_05_inf_02_dialog1", "start", "AddSpecialClanDialog_mnr_05_inf_02_dialog2", "{=strSpecialClanTalk1103}Human, human! Delicious! Delicious!", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSpecialClanDialog_mnr_05_inf_02_dialog2", "AddSpecialClanDialog_mnr_05_inf_02_dialog2", "close_window", "{=strSpecialClanTalk1104}Monsters! I will eliminate you all!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__24_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_06_cav_03";
			_003C_003Ec._003C_003E9__24_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSpecialClanDialog_mnr_06_cav_03_dialog1", "start", "AddSpecialClanDialog_mnr_06_cav_03_dialog2", "{=strSpecialClanTalk1105}Your sins will be swallowed by the Blood Lotus!", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSpecialClanDialog_mnr_06_cav_03_dialog2", "AddSpecialClanDialog_mnr_06_cav_03_dialog2", "close_window", "{=strSpecialClanTalk1106}I will bury the Blood Lotus under my sins!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__24_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_07_inf_04";
			_003C_003Ec._003C_003E9__24_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSpecialClanDialog_mnr_07_inf_04_dialog1", "start", "AddSpecialClanDialog_mnr_07_inf_04_dialog2", "{=strSpecialClanTalk1107}Endless white frost will cover the whole continent!", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSpecialClanDialog_mnr_07_inf_04_dialog2", "AddSpecialClanDialog_mnr_07_inf_04_dialog2", "close_window", "{=strSpecialClanTalk1108}I will split the while frost, and welcome the sunshine!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__24_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_08_cav_05";
			_003C_003Ec._003C_003E9__24_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddSpecialClanDialog_mnr_08_cav_05_dialog1", "start", "AddSpecialClanDialog_mnr_08_cav_05_dialog2", "{=strSpecialClanTalk1109}The evil flame will burn down everything!", (OnConditionDelegate)obj5, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSpecialClanDialog_mnr_08_cav_05_dialog2", "AddSpecialClanDialog_mnr_08_cav_05_dialog2", "close_window", "{=strSpecialClanTalk1110}The evil flame will be extinguished!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__24_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "mnr_09_inf_06";
			_003C_003Ec._003C_003E9__24_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddSpecialClanDialog_mnr_09_inf_06_dialog1", "start", "AddSpecialClanDialog_mnr_09_inf_06_dialog2", "{=strSpecialClanTalk1111}We are envoys from the underworld. We will punish your soul by the order of the inquisition!", (OnConditionDelegate)obj6, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSpecialClanDialog_mnr_09_inf_06_dialog2", "AddSpecialClanDialog_mnr_09_inf_06_dialog2", "close_window", "{=strSpecialClanTalk1112}No man or god can inquisite my soul!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void onPlayerKingdomCreated(Kingdom kingdom)
	{
		if (kingdom.Leader != Hero.MainHero || !kingdom.IsKingdomFaction)
		{
			return;
		}
		foreach (Clan item in Clan.All)
		{
			if (isNonMobilePartyClan(item))
			{
				FactionManager.DeclareWar((IFaction)(object)kingdom, (IFaction)(object)item, false);
			}
		}
	}
}
