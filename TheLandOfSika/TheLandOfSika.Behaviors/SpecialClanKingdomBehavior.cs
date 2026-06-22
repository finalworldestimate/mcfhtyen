using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.Behaviors;

public class SpecialClanKingdomBehavior : CampaignBehaviorBase
{
	public static Dictionary<string, int> ClanNums = new Dictionary<string, int>();

	public override void RegisterEvents()
	{
		CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener((object)this, (Action<MobileParty, PartyBase>)OnMobilePartyDestroyed);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<Dictionary<string, int>>("_ClanNums", ref ClanNums);
	}

	private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
	{
		if (mobileParty == null || destroyerParty == null || destroyerParty.MobileParty == null)
		{
			return;
		}
		Clan actualClan = destroyerParty.MobileParty.ActualClan;
		if (isSpecialMinor(actualClan))
		{
			if (ClanNums != null && ClanNums.ContainsKey(((MBObjectBase)actualClan).StringId))
			{
				ClanNums[((MBObjectBase)actualClan).StringId] = ClanNums[((MBObjectBase)actualClan).StringId] + 1;
			}
			else
			{
				ClanNums.Add(((MBObjectBase)actualClan).StringId, 1);
			}
		}
	}

	public void RandomKingdomName()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected O, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected O, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected O, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		char randomElement = Extensions.GetRandomElement<char>((IReadOnlyList<char>)((object)Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)Settlement.All).Name).ToString().ToList());
		char randomElement2 = Extensions.GetRandomElement<char>((IReadOnlyList<char>)((object)Extensions.GetRandomElement<Clan>((IReadOnlyList<Clan>)Clan.All).Name).ToString().ToList());
		List<TextObject> list = new List<TextObject>();
		list.Add(new TextObject("{=strSikaKingdomName1001}{=strSikaKingdomName1001}Kingdom", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1002}Principality", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1003}Empire", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1004}Dynasty", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1005}Federal", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1006}Witch Dynasty", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1007}Kingdom of Heaven", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1008}Upper Kingdom", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1009}State", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1010}Tribe", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1011}Khanate", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1012}Legion", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1013}Rebel Army", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1014}Renaissance Kingdom", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1015}Union", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1016}Imperial Dynasty", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1017}Villa", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1018}Fraternity", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1019}Church", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1020}Temple Kingdom", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1021}Knights", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1022}Temple Army", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1023}Nautical Regiment", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1024}Church of Saints", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1025}Invader Army", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1026}Wanderer Legion", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1027}Mercenary Legion", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1028}Corps", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1029}Guardian", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1030}Shadow Army", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1031}Wanderer Army", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1032}Assassin Regiment", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1033}Nautical Army", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1034}Inquisitor Regiment", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1035}Dark Empire", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1036}Evil Kingdom", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1037}Nation", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1038}Ice Domain", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1039}Shogunate", (Dictionary<string, object>)null));
		list.Add(new TextObject("{=strSikaKingdomName1040}Imperial Domain", (Dictionary<string, object>)null));
		string text = ((object)Extensions.GetRandomElement<TextObject>((IReadOnlyList<TextObject>)list)).ToString();
		TextObject val = new TextObject(randomElement2.ToString() + randomElement + text, (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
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
}
