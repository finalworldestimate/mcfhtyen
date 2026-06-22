using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BaseOverhaul.GameData;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.Behaviors;

internal class PlayerLogicBehavior : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConditionDelegate _003C_003E9__4_0;

		public static OnConditionDelegate _003C_003E9__5_0;

		public static OnConditionDelegate _003C_003E9__5_1;

		public static OnConditionDelegate _003C_003E9__5_2;

		public static OnConditionDelegate _003C_003E9__5_3;

		public static OnConditionDelegate _003C_003E9__5_4;

		public static OnConditionDelegate _003C_003E9__5_5;

		public static OnConsequenceDelegate _003C_003E9__5_6;

		public static OnConditionDelegate _003C_003E9__5_7;

		public static OnConditionDelegate _003C_003E9__5_8;

		public static OnConsequenceDelegate _003C_003E9__5_9;

		public static OnConditionDelegate _003C_003E9__5_10;

		public static OnConditionDelegate _003C_003E9__5_11;

		public static Func<ItemObject, bool> _003C_003E9__5_13;

		public static OnConsequenceDelegate _003C_003E9__5_12;

		internal bool _003CAddVoidProblemDialog_003Eb__4_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null;
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_4()
		{
			bool result = false;
			if (GameResourcesData.instance.PlayerChaosStone > 0)
			{
				result = true;
			}
			return result;
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_5()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal void _003CAddSikaKnightHallDialog_003Eb__5_6()
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			GameResourcesData.instance.PlayerChaosStone--;
			CharacterObject val = CharacterObject.Find("sty_cav_03");
			MobileParty.MainParty.AddElementToMemberRoster(val, 5, false);
			TextObject val2 = new TextObject("{=strSikaKnightHallDialog1014}Five Sika Knights joined your party.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_7()
		{
			bool result = false;
			if (GameResourcesData.instance.PlayerChaosStone > 0)
			{
				result = true;
			}
			return result;
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_8()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal void _003CAddSikaKnightHallDialog_003Eb__5_9()
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			GameResourcesData.instance.PlayerChaosStone--;
			Hero mainHero = Hero.MainHero;
			mainHero.Gold += 10000;
			TextObject val = new TextObject("{=strSikaKnightHallDialog1017}You get 10000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_10()
		{
			bool result = false;
			if (GameResourcesData.instance.PlayerChaosStone > 0)
			{
				result = true;
			}
			return result;
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_11()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
		}

		internal void _003CAddSikaKnightHallDialog_003Eb__5_12()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected O, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected O, but got Unknown
			GameResourcesData.instance.PlayerChaosStone--;
			ItemObject randomElement = Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => (int)x.Type != 0 && (int)x.Type != 11 && (int)x.Type != 11 && (int)x.Type != 16 && (int)x.Type != 17 && (int)x.Type != 18 && (int)x.Type != 19 && (int)x.Type != 20 && (int)x.Type != 24).ToList());
			MobileParty.MainParty.ItemRoster.AddToCounts(randomElement, 1);
			TextObject val = new TextObject("{=strSikaKnightHallDialog1020}You get a item: ", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + ((object)randomElement.Name).ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		internal bool _003CAddSikaKnightHallDialog_003Eb__5_13(ItemObject x)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Invalid comparison between Unknown and I4
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Invalid comparison between Unknown and I4
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Invalid comparison between Unknown and I4
			return (int)x.Type != 0 && (int)x.Type != 11 && (int)x.Type != 11 && (int)x.Type != 16 && (int)x.Type != 17 && (int)x.Type != 18 && (int)x.Type != 19 && (int)x.Type != 20 && (int)x.Type != 24;
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener((object)this, (Action<MobileParty, PartyBase>)OnMobilePartyDestroyed);
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		if (mobileParty != null && destroyerParty != null && destroyerParty.MobileParty != null && ((MBObjectBase)mobileParty).StringId.Contains("specialMinor") && destroyerParty.MobileParty.ActualClan == Clan.PlayerClan)
		{
			GameResourcesData.instance.PlayerChaosStone++;
			TextObject val = new TextObject("{=strPlayerLogicBehavior001}You get a Chaos Stone, your current total Chaos Stones: ", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + GameResourcesData.instance.PlayerChaosStone, new Color(0f, 1f, 0f, 1f)));
		}
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		AddVoidProblemDialog(campaignGameStarter);
		AddSikaKnightHallDialog(campaignGameStarter);
	}

	private void AddVoidProblemDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__4_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null;
			_003C_003Ec._003C_003E9__4_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddVoidProblemDialog_common_1", "start", "AddVoidProblemDialog_common_2", "{=strVoidProblemDialog001}Looks like we got a problem here.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 99, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddVoidProblemDialog_common_2", "AddVoidProblemDialog_common_2", "close_window", "{=strVoidProblemDialog002}Yeah.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 100, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaKnightHallDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected O, but got Unknown
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__5_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_1", "start", "AddSikaKnightHallDialog_common_2", "{=strSikaKnightHallDialog1001}Welcome to Sika church, is there anything I can do to help?", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_2", "AddSikaKnightHallDialog_common_2", "close_window", "{=strSikaKnightHallDialog1002}Nothing.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 100, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_3", "AddSikaKnightHallDialog_common_2", "AddSikaKnightHallDialog_common_4", "{=strSikaKnightHallDialog1003}I hear that I can exchange Chaos Stones for some help. Can you explain Chaos Stones to me?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__5_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_4", "AddSikaKnightHallDialog_common_4", "AddSikaKnightHallDialog_common_5", "{=strSikaKnightHallDialog1004}Sure, Chaos Stones are stones that are full of chaos energy. We can use that energy to help everyone, so if you are lucky enough to find one, you can use it to exchange some help.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_5", "AddSikaKnightHallDialog_common_5", "close_window", "{=strSikaKnightHallDialog1005}I see.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_6", "AddSikaKnightHallDialog_common_2", "AddSikaKnightHallDialog_common_7", "{=strSikaKnightHallDialog1006}Where I can find these Chaos Stones?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__5_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_7", "AddSikaKnightHallDialog_common_7", "AddSikaKnightHallDialog_common_8", "{=strSikaKnightHallDialog1007}In places of banishment, there are many Chaos Stones. This land also has many dark force parties, they may also hold the Chaos Stones.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_8", "AddSikaKnightHallDialog_common_8", "close_window", "{=strSikaKnightHallDialog1008}I see.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_9", "AddSikaKnightHallDialog_common_2", "AddSikaKnightHallDialog_common_10", "{=strSikaKnightHallDialog1009}I have some Chaos Stones for exchange.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__5_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_10", "AddSikaKnightHallDialog_common_10", "AddSikaKnightHallDialog_common_11", "{=strSikaKnightHallDialog1010}Sure, what do you want to exchange?", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_11", "AddSikaKnightHallDialog_common_11", "close_window", "{=strSikaKnightHallDialog1011}Maybe not this time.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__5_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = delegate
			{
				bool result = false;
				if (GameResourcesData.instance.PlayerChaosStone > 0)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__5_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_12", "AddSikaKnightHallDialog_common_11", "AddSikaKnightHallDialog_common_13", "{=strSikaKnightHallDialog1012}I want to exchange for five Sika Knights.", (OnConditionDelegate)obj5, (OnConsequenceDelegate)null, 105, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__5_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_5 = val6;
			obj6 = (object)val6;
		}
		object obj7 = _003C_003Ec._003C_003E9__5_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Expected O, but got Unknown
				GameResourcesData.instance.PlayerChaosStone--;
				CharacterObject val14 = CharacterObject.Find("sty_cav_03");
				MobileParty.MainParty.AddElementToMemberRoster(val14, 5, false);
				TextObject val15 = new TextObject("{=strSikaKnightHallDialog1014}Five Sika Knights joined your party.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val15).ToString(), new Color(0f, 1f, 0f, 1f)));
			};
			_003C_003Ec._003C_003E9__5_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_13", "AddSikaKnightHallDialog_common_13", "close_window", "{=strSikaKnightHallDialog1013}Sure, five Sika Knights joined your party.", (OnConditionDelegate)obj6, (OnConsequenceDelegate)obj7, 101, (OnClickableConditionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__5_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = delegate
			{
				bool result = false;
				if (GameResourcesData.instance.PlayerChaosStone > 0)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__5_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_14", "AddSikaKnightHallDialog_common_11", "AddSikaKnightHallDialog_common_15", "{=strSikaKnightHallDialog1015}I want to exchange for some dinars", (OnConditionDelegate)obj8, (OnConsequenceDelegate)null, 104, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__5_8;
		if (obj9 == null)
		{
			OnConditionDelegate val9 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_8 = val9;
			obj9 = (object)val9;
		}
		object obj10 = _003C_003Ec._003C_003E9__5_9;
		if (obj10 == null)
		{
			OnConsequenceDelegate val10 = delegate
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Expected O, but got Unknown
				GameResourcesData.instance.PlayerChaosStone--;
				Hero mainHero = Hero.MainHero;
				mainHero.Gold += 10000;
				TextObject val14 = new TextObject("{=strSikaKnightHallDialog1017}You get 10000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val14).ToString(), new Color(0f, 1f, 0f, 1f)));
			};
			_003C_003Ec._003C_003E9__5_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_15", "AddSikaKnightHallDialog_common_15", "close_window", "{=strSikaKnightHallDialog1016}Sure, here is 10000 dinars.", (OnConditionDelegate)obj9, (OnConsequenceDelegate)obj10, 101, (OnClickableConditionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__5_10;
		if (obj11 == null)
		{
			OnConditionDelegate val11 = delegate
			{
				bool result = false;
				if (GameResourcesData.instance.PlayerChaosStone > 0)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__5_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightHallDialog_common_16", "AddSikaKnightHallDialog_common_11", "AddSikaKnightHallDialog_common_17", "{=strSikaKnightHallDialog1018}I want to exchange for one item. (Random)", (OnConditionDelegate)obj11, (OnConsequenceDelegate)null, 104, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj12 = _003C_003Ec._003C_003E9__5_11;
		if (obj12 == null)
		{
			OnConditionDelegate val12 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "sika_knighthall_envoy";
			_003C_003Ec._003C_003E9__5_11 = val12;
			obj12 = (object)val12;
		}
		object obj13 = _003C_003Ec._003C_003E9__5_12;
		if (obj13 == null)
		{
			OnConsequenceDelegate val13 = delegate
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Expected O, but got Unknown
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0094: Unknown result type (might be due to invalid IL or missing references)
				//IL_009e: Expected O, but got Unknown
				GameResourcesData.instance.PlayerChaosStone--;
				ItemObject randomElement = Extensions.GetRandomElement<ItemObject>((IReadOnlyList<ItemObject>)((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => (int)x.Type != 0 && (int)x.Type != 11 && (int)x.Type != 11 && (int)x.Type != 16 && (int)x.Type != 17 && (int)x.Type != 18 && (int)x.Type != 19 && (int)x.Type != 20 && (int)x.Type != 24).ToList());
				MobileParty.MainParty.ItemRoster.AddToCounts(randomElement, 1);
				TextObject val14 = new TextObject("{=strSikaKnightHallDialog1020}You get a item: ", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val14).ToString() + ((object)randomElement.Name).ToString(), new Color(0f, 1f, 0f, 1f)));
			};
			_003C_003Ec._003C_003E9__5_12 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightHallDialog_common_17", "AddSikaKnightHallDialog_common_17", "close_window", "{=strSikaKnightHallDialog1019}Sure, here is your item.", (OnConditionDelegate)obj12, (OnConsequenceDelegate)obj13, 101, (OnClickableConditionDelegate)null);
	}
}
