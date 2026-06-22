using System;
using System.Collections.Generic;
using System.Linq;
using BaseOverhaul.SikaWorldEventSystem.Layer;
using BaseOverhaul.SikaWorldEventSystem.ViewModels;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace TheLandOfSika.Behaviors;

public class SikaKingdomBehavior : CampaignBehaviorBase
{
	private int firstKingdomNums = 0;

	private bool firstKingdom = false;

	public override void RegisterEvents()
	{
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)SikaKingdomHourly);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)SikaKingdomDaily);
		CampaignEvents.WeeklyTickEvent.AddNonSerializedListener((object)this, (Action)SikaKingdomWeekly);
		CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener((object)this, (Action<MobileParty, PartyBase>)OnMobilePartyDestroyed);
		CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener((object)this, (Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementDetail>)OnSettlementOwnerChanged);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<int>("_firstKingdomNums", ref firstKingdomNums);
		dataStore.SyncData<bool>("_firstKingdom", ref firstKingdom);
	}

	private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
	{
		firstKingdomNums++;
	}

	private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementDetail detail)
	{
	}

	public void SikaKingdomDaily()
	{
	}

	public void SikaKingdomHourly()
	{
	}

	public void SikaKingdomWeekly()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		extinctKingdom();
		if (!firstKingdom)
		{
			firstKingdomNums += MBRandom.RandomInt(1, 10) * 10;
			if (firstKingdomNums > 1500)
			{
				SikaWorldEventView sikaWorldEventView = new SikaWorldEventView();
				TextObject val = new TextObject("{=strRandomEvents1101}Kingdom Creation", (Dictionary<string, object>)null);
				TextObject val2 = new TextObject("{=strRandomEvents1102}The event of Sika", (Dictionary<string, object>)null);
				TextObject val3 = new TextObject("{=strRandomEvents1103}New Kingdom Raise", (Dictionary<string, object>)null);
				TextObject val4 = new TextObject("{=strRandomEvents1104}A new kingdom has emerged in the land of Sika. It is said that the kingdom has been established by two clans, and that the land of Sika will rise again!", (Dictionary<string, object>)null);
				TextObject val5 = new TextObject("{=strRandomEvents1105}Importance", (Dictionary<string, object>)null);
				TextObject val6 = new TextObject("{=strRandomEvents1106}Confirm Information", (Dictionary<string, object>)null);
				sikaWorldEventView.SetVenue(((object)val).ToString()).SetTitle(((object)val2).ToString()).SetEventTitle(((object)val3).ToString())
					.SetEventDescribe(((object)val4).ToString())
					.SetCriticalityText(((object)val5).ToString())
					.SetCriticality(3)
					.AddButtonEvent(newRaisingKingdom, ((object)val6).ToString());
				ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SikaWorldEventLayer(sikaWorldEventView), false);
			}
		}
	}

	private void newRaisingKingdom(bool IsComplete)
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_01f0: Expected O, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Expected O, but got Unknown
		//IL_0270: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		Kingdom kingdom1 = null;
		foreach (Kingdom item in Kingdom.All)
		{
			if (!item.IsEliminated)
			{
				if (kingdom1 == null)
				{
					kingdom1 = item;
				}
				else if (item.TotalStrength < kingdom1.TotalStrength)
				{
					kingdom1 = item;
				}
			}
		}
		List<Kingdom> list = ((IEnumerable<Kingdom>)Kingdom.All).Where((Kingdom x) => x != null && !x.IsEliminated && x != kingdom1 && x.Settlements.Count > 20 && x.RulingClan != Clan.PlayerClan).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		Kingdom kingdom2 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)list);
		Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && x.OwnerClan.Kingdom == kingdom2 && x.OwnerClan != Clan.PlayerClan && x.OwnerClan != kingdom2.RulingClan && x.IsTown).ToList());
		if (randomElement == null)
		{
			return;
		}
		Settlement val = SettlementHelper.FindNearestCastle((Func<Settlement, bool>)((Settlement y) => y != null && y.OwnerClan != Clan.PlayerClan && y.OwnerClan != y.OwnerClan.Kingdom.RulingClan), (IMapPoint)(object)randomElement);
		Clan clan = randomElement.OwnerClan;
		Clan val2 = null;
		val2 = ((val == null) ? Extensions.GetRandomElement<Clan>((IReadOnlyList<Clan>)((IEnumerable<Clan>)Clan.All).Where((Clan x) => x != null && x.Kingdom == kingdom2 && x != clan && x != kingdom2.RulingClan && !x.IsMinorFaction && !isNonMobilePartyClan(x) && x != Clan.PlayerClan).ToList()) : val.OwnerClan);
		if (clan == val2)
		{
			val2 = Extensions.GetRandomElement<Clan>((IReadOnlyList<Clan>)((IEnumerable<Clan>)Clan.All).Where((Clan x) => x != null && x.Kingdom == kingdom2 && x != clan && x != kingdom2.RulingClan && !x.IsMinorFaction && !isNonMobilePartyClan(x) && x != Clan.PlayerClan).ToList());
		}
		string _kingdomName = RandomKingdomName();
		Campaign.Current.KingdomManager.CreateKingdom(new TextObject(_kingdomName, (Dictionary<string, object>)null), new TextObject(_kingdomName, (Dictionary<string, object>)null), kingdom2.Culture, clan, (IReadOnlyList<PolicyObject>)null, (TextObject)null, (TextObject)null, (TextObject)null);
		Kingdom randomElement2 = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)((IEnumerable<Kingdom>)Kingdom.All).Where((Kingdom x) => x.Name.Contains(_kingdomName)).ToList());
		Banner val3 = Banner.CreateRandomClanBanner(-1);
		uint primaryColor = val3.GetPrimaryColor();
		uint firstIconColor = val3.GetFirstIconColor();
		randomElement2.InitializeKingdom(new TextObject(_kingdomName, (Dictionary<string, object>)null), new TextObject(_kingdomName, (Dictionary<string, object>)null), kingdom2.Culture, val3, primaryColor, primaryColor, Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)clan.Settlements), (TextObject)null, (TextObject)null, (TextObject)null);
		ChangeOwnerOfSettlementAction.ApplyByDefault(val2.Leader, val);
		ChangeKingdomAction.ApplyByJoinToKingdom(val2, randomElement2, true);
		MBInformationManager.ShowSceneNotification((SceneNotificationData)new KingdomCreatedSceneNotificationItem(randomElement2));
		firstKingdom = true;
	}

	private void extinctKingdom()
	{
		foreach (Kingdom item in Kingdom.All)
		{
			List<Settlement> list = ((IEnumerable<Settlement>)item.Settlements).ToList();
			List<Clan> list2 = new List<Clan>();
			List<Clan> list3 = new List<Clan>();
			if (list.Count >= 1 || item.IsEliminated || item.RulingClan == Clan.PlayerClan)
			{
				continue;
			}
			foreach (Clan clan in item.Clans)
			{
				if (clan.IsMinorFaction)
				{
					list3.Add(clan);
				}
				else if (clan.Gold > 10000 && item.RulingClan != clan)
				{
					list2.Add(clan);
				}
			}
			if (list2.Count > 0)
			{
				foreach (Clan item2 in list2)
				{
					Kingdom randomElement = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)getShouldJoinKingdoms(item));
					ChangeKingdomAction.ApplyByJoinToKingdom(item2, randomElement, true);
				}
			}
			if (list3.Count > 0)
			{
				foreach (Clan item3 in list3)
				{
					ChangeKingdomAction.ApplyByLeaveKingdomAsMercenaryWithKingDecision(item3, true);
				}
			}
			DestroyKingdomAction.Apply(item);
		}
	}

	private List<Kingdom> getShouldJoinKingdoms(Kingdom kingdom)
	{
		IEnumerable<Kingdom> kingdomsEnermy = FactionManager.GetEnemyKingdoms(kingdom);
		List<Kingdom> list = new List<Kingdom>();
		List<Kingdom> list2 = new List<Kingdom>();
		if (kingdomsEnermy.Count() > 0)
		{
			list = (from x in FactionManager.GetEnemyKingdoms(Extensions.GetRandomElementInefficiently<Kingdom>(kingdomsEnermy))
				where x != null && x != kingdom
				select x).ToList();
			if (list != null && list.Count() > 0)
			{
				list2.Add(Extensions.GetRandomElementInefficiently<Kingdom>((IEnumerable<Kingdom>)list));
			}
			else
			{
				list2 = ((IEnumerable<Kingdom>)Kingdom.All).Where((Kingdom x) => x != null && x != kingdom && !kingdomsEnermy.Contains(x)).ToList();
			}
		}
		else
		{
			list2 = ((IEnumerable<Kingdom>)Kingdom.All).Where((Kingdom x) => x != null && x != kingdom).ToList();
		}
		return list2;
	}

	public static string RandomKingdomName()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected O, but got Unknown
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected O, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected O, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected O, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Expected O, but got Unknown
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected O, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Expected O, but got Unknown
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected O, but got Unknown
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected O, but got Unknown
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Expected O, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected O, but got Unknown
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Expected O, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected O, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected O, but got Unknown
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected O, but got Unknown
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Expected O, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected O, but got Unknown
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected O, but got Unknown
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected O, but got Unknown
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected O, but got Unknown
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Expected O, but got Unknown
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Expected O, but got Unknown
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Expected O, but got Unknown
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected O, but got Unknown
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Expected O, but got Unknown
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Expected O, but got Unknown
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Expected O, but got Unknown
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Expected O, but got Unknown
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Expected O, but got Unknown
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected O, but got Unknown
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Expected O, but got Unknown
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Expected O, but got Unknown
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Expected O, but got Unknown
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Expected O, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Expected O, but got Unknown
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Expected O, but got Unknown
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Expected O, but got Unknown
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Expected O, but got Unknown
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected O, but got Unknown
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Expected O, but got Unknown
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Expected O, but got Unknown
		char c = 'a';
		char c2 = 'b';
		List<TextObject> list = new List<TextObject>();
		if (BannerlordConfig.Language.Contains("中文"))
		{
			c = Extensions.GetRandomElement<char>((IReadOnlyList<char>)((object)Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)Settlement.All).Name).ToString().ToList());
			c2 = Extensions.GetRandomElement<char>((IReadOnlyList<char>)((object)Extensions.GetRandomElement<Clan>((IReadOnlyList<Clan>)Clan.All).Name).ToString().ToList());
		}
		else
		{
			list.Add(new TextObject("{=strSikaKingdomName1001}Dosres ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1002}Icemex ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1003}Chester ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1004}Amster ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1005}Wahaka ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1006}Venper ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1007}Gereva ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1008}Huston ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1009}Burgn ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1010}Jerum ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1011}Hanaky ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1012}Scomo ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1013}Kyoto ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1014}Fireland ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1015}Wedens ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1016}Lawes ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1017}Pains ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1018}Lanscott ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1019}Holy Temple ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1020}Evil ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1021}Dunken ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1022}Siwea ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1023}Polonia ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1024}Tergy ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1025}Sehana ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1026}Themas ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1027}Nivece ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1028}Great Han ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1029}Linbera ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1030}Modoko ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1031}Wansin ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1032}Dark Knight ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1033}Geria ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1034}Lavia ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1035}Estobia ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1036}Lesotar ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1037}Zaiya ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1038}Vlanstin ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1039}Shomoka ", (Dictionary<string, object>)null));
			list.Add(new TextObject("{=strSikaKingdomName1040}Qaterana ", (Dictionary<string, object>)null));
		}
		List<TextObject> list2 = new List<TextObject>();
		list2.Add(new TextObject("{=strSikaKingdomName1001}Kingdom", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1002}Principality", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1003}Empire", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1004}Dynasty", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1005}Federal", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1006}Witch Dynasty", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1007}Kingdom of Heaven", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1008}Upper Kingdom", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1009}State", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1010}Tribe", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1011}Khanate", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1012}Legion", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1013}Rebel Army", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1014}Renaissance Kingdom", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1015}Union", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1016}Imperial Dynasty", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1017}Villa", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1018}Fraternity", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1019}Church", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1020}Temple Kingdom", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1021}Knights", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1022}Temple Army", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1023}Nautical Regiment", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1024}Church of Saints", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1025}Invader Army", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1026}Wanderer Legion", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1027}Mercenary Legion", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1028}Corps", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1029}Guardian", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1030}Shadow Army", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1031}Wanderer Army", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1032}Assassin Regiment", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1033}Nautical Army", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1034}Inquisitor Regiment", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1035}Dark Empire", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1036}Evil Kingdom", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1037}Nation", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1038}Ice Domain", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1039}Shogunate", (Dictionary<string, object>)null));
		list2.Add(new TextObject("{=strSikaKingdomName1040}Imperial Domain", (Dictionary<string, object>)null));
		string text = ((object)Extensions.GetRandomElement<TextObject>((IReadOnlyList<TextObject>)list2)).ToString();
		TextObject val = new TextObject("", (Dictionary<string, object>)null);
		if (BannerlordConfig.Language.Contains("中文"))
		{
			val = new TextObject(c2.ToString() + c + text, (Dictionary<string, object>)null);
		}
		else
		{
			string text2 = ((object)Extensions.GetRandomElement<TextObject>((IReadOnlyList<TextObject>)list)).ToString();
			val = new TextObject(text2 + text, (Dictionary<string, object>)null);
		}
		return ((object)val).ToString();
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
}
