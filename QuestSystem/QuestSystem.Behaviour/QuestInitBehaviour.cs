using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BaseOverhaul.GameData;
using BaseOverhaul.SikaSceneNotificationData;
using BaseOverhaul.Utils;
using Helpers;
using PetSystem.Behaviour;
using PetSystem.PetManagment;
using QuestSystem.QuestManager;
using QuestSystem.QuestMissionLogic;
using SandBox;
using SandBox.Missions.MissionLogics;
using StoryCamera.DialogBox.Core;
using StoryCamera.MistyForest.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Overlay;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.Behaviour;

public class QuestInitBehaviour : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConditionDelegate _003C_003E9__8_0;

		public static OnConditionDelegate _003C_003E9__8_1;

		public static OnConsequenceDelegate _003C_003E9__8_2;

		public static OnConsequenceDelegate _003C_003E9__8_4;

		public static OnConsequenceDelegate _003C_003E9__8_6;

		public static OnConsequenceDelegate _003C_003E9__8_8;

		public static OnConsequenceDelegate _003C_003E9__8_10;

		public static OnConsequenceDelegate _003C_003E9__8_12;

		public static OnConsequenceDelegate _003C_003E9__8_14;

		public static OnConsequenceDelegate _003C_003E9__8_16;

		public static OnConsequenceDelegate _003C_003E9__8_18;

		public static OnConsequenceDelegate _003C_003E9__8_20;

		public static OnConsequenceDelegate _003C_003E9__8_22;

		public static OnConsequenceDelegate _003C_003E9__8_24;

		public static OnConditionDelegate _003C_003E9__8_26;

		public static OnConsequenceDelegate _003C_003E9__8_27;

		public static OnConsequenceDelegate _003C_003E9__8_30;

		public static OnConditionDelegate _003C_003E9__8_32;

		public static OnConsequenceDelegate _003C_003E9__8_33;

		public static OnConsequenceDelegate _003C_003E9__8_35;

		public static OnConsequenceDelegate _003C_003E9__8_37;

		public static OnConsequenceDelegate _003C_003E9__8_39;

		public static OnConsequenceDelegate _003C_003E9__8_41;

		public static OnConsequenceDelegate _003C_003E9__8_43;

		public static Func<Settlement, bool> _003C_003E9__8_71;

		public static Func<Clan, bool> _003C_003E9__8_72;

		public static OnConditionDelegate _003C_003E9__8_45;

		public static OnConsequenceDelegate _003C_003E9__8_46;

		public static OnConsequenceDelegate _003C_003E9__8_48;

		public static OnConsequenceDelegate _003C_003E9__8_51;

		public static OnConsequenceDelegate _003C_003E9__8_53;

		public static OnConsequenceDelegate _003C_003E9__8_55;

		public static OnConditionDelegate _003C_003E9__8_56;

		public static OnConsequenceDelegate _003C_003E9__8_57;

		public static OnConsequenceDelegate _003C_003E9__8_59;

		public static OnConsequenceDelegate _003C_003E9__8_62;

		public static OnConditionDelegate _003C_003E9__8_64;

		public static OnConsequenceDelegate _003C_003E9__8_65;

		public static OnConsequenceDelegate _003C_003E9__8_67;

		public static OnConsequenceDelegate _003C_003E9__8_69;

		public static OnConditionDelegate _003C_003E9__9_0;

		public static OnConditionDelegate _003C_003E9__9_1;

		public static OnConsequenceDelegate _003C_003E9__9_2;

		public static OnConditionDelegate _003C_003E9__9_3;

		public static OnConditionDelegate _003C_003E9__9_4;

		public static OnConsequenceDelegate _003C_003E9__9_5;

		public static OnConditionDelegate _003C_003E9__9_6;

		public static OnConditionDelegate _003C_003E9__9_7;

		public static OnConsequenceDelegate _003C_003E9__9_8;

		public static OnConditionDelegate _003C_003E9__9_9;

		public static OnConditionDelegate _003C_003E9__9_10;

		public static OnConsequenceDelegate _003C_003E9__9_11;

		public static OnConditionDelegate _003C_003E9__11_0;

		public static OnConsequenceDelegate _003C_003E9__11_1;

		public static OnConditionDelegate _003C_003E9__11_3;

		public static OnConsequenceDelegate _003C_003E9__11_4;

		public static OnConsequenceDelegate _003C_003E9__11_7;

		public static OnConsequenceDelegate _003C_003E9__11_9;

		public static OnConditionDelegate _003C_003E9__11_11;

		public static OnConsequenceDelegate _003C_003E9__11_12;

		public static OnConsequenceDelegate _003C_003E9__11_15;

		public static OnConsequenceDelegate _003C_003E9__11_17;

		public static OnConditionDelegate _003C_003E9__11_19;

		public static OnConsequenceDelegate _003C_003E9__11_20;

		public static OnConditionDelegate _003C_003E9__11_21;

		public static OnConsequenceDelegate _003C_003E9__11_24;

		public static OnConsequenceDelegate _003C_003E9__11_26;

		public static OnConditionDelegate _003C_003E9__11_28;

		public static OnConsequenceDelegate _003C_003E9__11_29;

		public static OnConsequenceDelegate _003C_003E9__11_31;

		public static OnConsequenceDelegate _003C_003E9__11_33;

		public static OnConsequenceDelegate _003C_003E9__11_36;

		public static OnConsequenceDelegate _003C_003E9__11_38;

		public static OnConsequenceDelegate _003C_003E9__11_40;

		public static OnConsequenceDelegate _003C_003E9__11_42;

		public static OnConsequenceDelegate _003C_003E9__11_44;

		public static OnConsequenceDelegate _003C_003E9__11_47;

		public static OnConsequenceDelegate _003C_003E9__11_50;

		public static Func<Settlement, bool> _003C_003E9__11_77;

		public static Func<Settlement, bool> _003C_003E9__11_78;

		public static OnConditionDelegate _003C_003E9__11_52;

		public static OnConsequenceDelegate _003C_003E9__11_53;

		public static OnConsequenceDelegate _003C_003E9__11_55;

		public static OnConsequenceDelegate _003C_003E9__11_57;

		public static OnConditionDelegate _003C_003E9__11_59;

		public static OnConsequenceDelegate _003C_003E9__11_60;

		public static OnConsequenceDelegate _003C_003E9__11_62;

		public static OnConsequenceDelegate _003C_003E9__11_64;

		public static OnConditionDelegate _003C_003E9__11_66;

		public static OnConsequenceDelegate _003C_003E9__11_67;

		public static OnConsequenceDelegate _003C_003E9__11_69;

		public static OnConsequenceDelegate _003C_003E9__11_72;

		public static OnConsequenceDelegate _003C_003E9__11_73;

		public static OnConsequenceDelegate _003C_003E9__11_75;

		public static OnConditionDelegate _003C_003E9__12_0;

		public static OnConditionDelegate _003C_003E9__12_1;

		public static Func<Settlement, bool> _003C_003E9__12_15;

		public static OnConsequenceDelegate _003C_003E9__12_2;

		public static OnConditionDelegate _003C_003E9__12_3;

		public static OnConsequenceDelegate _003C_003E9__12_4;

		public static OnConditionDelegate _003C_003E9__12_5;

		public static OnConsequenceDelegate _003C_003E9__12_6;

		public static OnConditionDelegate _003C_003E9__12_7;

		public static OnConsequenceDelegate _003C_003E9__12_8;

		public static OnConditionDelegate _003C_003E9__12_9;

		public static OnConsequenceDelegate _003C_003E9__12_10;

		public static OnConditionDelegate _003C_003E9__12_11;

		public static OnConsequenceDelegate _003C_003E9__12_12;

		public static OnConditionDelegate _003C_003E9__12_13;

		public static OnConsequenceDelegate _003C_003E9__12_14;

		public static OnConditionDelegate _003C_003E9__13_0;

		public static Func<MobileParty, bool> _003C_003E9__13_4;

		public static OnConsequenceDelegate _003C_003E9__13_1;

		public static OnConditionDelegate _003C_003E9__13_2;

		public static OnConsequenceDelegate _003C_003E9__13_3;

		public static OnConditionDelegate _003C_003E9__14_0;

		public static OnConditionDelegate _003C_003E9__15_0;

		public static Func<MobileParty, bool> _003C_003E9__15_2;

		public static OnConsequenceDelegate _003C_003E9__15_1;

		public static OnConditionDelegate _003C_003E9__16_0;

		public static OnConditionDelegate _003C_003E9__16_1;

		public static OnConditionDelegate _003C_003E9__16_2;

		public static OnConditionDelegate _003C_003E9__16_3;

		public static OnConsequenceDelegate _003C_003E9__16_4;

		public static OnConditionDelegate _003C_003E9__16_5;

		public static OnConsequenceDelegate _003C_003E9__16_6;

		public static OnConditionDelegate _003C_003E9__16_7;

		public static OnConsequenceDelegate _003C_003E9__16_8;

		public static OnConditionDelegate _003C_003E9__16_9;

		public static OnConsequenceDelegate _003C_003E9__16_10;

		public static OnConditionDelegate _003C_003E9__16_11;

		public static OnConsequenceDelegate _003C_003E9__16_12;

		public static OnConditionDelegate _003C_003E9__17_0;

		public static OnConditionDelegate _003C_003E9__17_1;

		public static OnConsequenceDelegate _003C_003E9__17_2;

		public static OnConditionDelegate _003C_003E9__18_0;

		public static OnConditionDelegate _003C_003E9__18_1;

		public static OnConsequenceDelegate _003C_003E9__18_2;

		public static OnConditionDelegate _003C_003E9__18_3;

		public static OnConditionDelegate _003C_003E9__19_0;

		public static OnConditionDelegate _003C_003E9__19_1;

		public static OnConsequenceDelegate _003C_003E9__19_2;

		public static OnConditionDelegate _003C_003E9__19_3;

		public static Func<Clan, bool> _003C_003E9__19_11;

		public static OnConsequenceDelegate _003C_003E9__19_4;

		public static OnConditionDelegate _003C_003E9__19_5;

		public static Func<Clan, bool> _003C_003E9__19_12;

		public static OnConsequenceDelegate _003C_003E9__19_6;

		public static OnConditionDelegate _003C_003E9__19_7;

		public static OnConsequenceDelegate _003C_003E9__19_8;

		public static OnConditionDelegate _003C_003E9__19_9;

		public static OnConsequenceDelegate _003C_003E9__19_10;

		public static OnConditionDelegate _003C_003E9__20_0;

		public static Func<Clan, bool> _003C_003E9__20_7;

		public static Func<MobileParty, bool> _003C_003E9__20_8;

		public static OnConsequenceDelegate _003C_003E9__20_1;

		public static OnConditionDelegate _003C_003E9__20_2;

		public static OnConsequenceDelegate _003C_003E9__20_3;

		public static OnConditionDelegate _003C_003E9__20_4;

		public static OnConsequenceDelegate _003C_003E9__20_5;

		public static OnConditionDelegate _003C_003E9__20_6;

		public static OnConditionDelegate _003C_003E9__21_0;

		public static OnConditionDelegate _003C_003E9__22_0;

		public static OnConditionDelegate _003C_003E9__23_0;

		public static OnConditionDelegate _003C_003E9__23_1;

		public static OnConditionDelegate _003C_003E9__23_2;

		public static OnConsequenceDelegate _003C_003E9__23_3;

		public static OnConditionDelegate _003C_003E9__23_4;

		public static OnConsequenceDelegate _003C_003E9__23_5;

		public static OnConditionDelegate _003C_003E9__23_6;

		public static OnConditionDelegate _003C_003E9__24_0;

		public static OnConditionDelegate _003C_003E9__24_1;

		public static OnConsequenceDelegate _003C_003E9__24_2;

		public static OnConditionDelegate _003C_003E9__24_3;

		public static OnConsequenceDelegate _003C_003E9__24_4;

		public static OnConditionDelegate _003C_003E9__24_5;

		public static OnConditionDelegate _003C_003E9__24_6;

		public static OnConsequenceDelegate _003C_003E9__24_7;

		public static OnConditionDelegate _003C_003E9__25_0;

		public static OnConditionDelegate _003C_003E9__26_0;

		public static OnConditionDelegate _003C_003E9__26_1;

		public static OnConditionDelegate _003C_003E9__26_2;

		public static OnConsequenceDelegate _003C_003E9__26_3;

		public static OnConditionDelegate _003C_003E9__26_4;

		public static OnConsequenceDelegate _003C_003E9__26_5;

		public static OnConditionDelegate _003C_003E9__26_6;

		public static OnConsequenceDelegate _003C_003E9__26_7;

		public static OnConditionDelegate _003C_003E9__26_8;

		public static OnConsequenceDelegate _003C_003E9__26_9;

		public static OnConditionDelegate _003C_003E9__27_0;

		public static OnConditionDelegate _003C_003E9__27_1;

		public static OnConsequenceDelegate _003C_003E9__27_2;

		public static OnConditionDelegate _003C_003E9__28_0;

		public static OnConditionDelegate _003C_003E9__28_1;

		public static OnConditionDelegate _003C_003E9__28_2;

		public static OnConditionDelegate _003C_003E9__28_3;

		public static OnConsequenceDelegate _003C_003E9__28_4;

		public static OnConditionDelegate _003C_003E9__29_0;

		public static OnConditionDelegate _003C_003E9__29_1;

		public static Func<Clan, bool> _003C_003E9__29_5;

		public static OnConsequenceDelegate _003C_003E9__29_2;

		public static OnConditionDelegate _003C_003E9__29_3;

		public static OnConsequenceDelegate _003C_003E9__29_4;

		public static OnConditionDelegate _003C_003E9__30_0;

		public static OnConditionDelegate _003C_003E9__30_1;

		public static OnConditionDelegate _003C_003E9__30_2;

		public static OnConditionDelegate _003C_003E9__30_3;

		public static OnConsequenceDelegate _003C_003E9__30_4;

		public static OnConditionDelegate _003C_003E9__31_0;

		public static OnConditionDelegate _003C_003E9__31_1;

		public static OnConsequenceDelegate _003C_003E9__31_2;

		public static OnConditionDelegate _003C_003E9__31_3;

		public static OnConsequenceDelegate _003C_003E9__31_4;

		public static OnConditionDelegate _003C_003E9__32_0;

		public static OnConditionDelegate _003C_003E9__33_0;

		public static OnConditionDelegate _003C_003E9__33_1;

		public static OnConditionDelegate _003C_003E9__33_2;

		public static OnConditionDelegate _003C_003E9__33_3;

		public static OnConditionDelegate _003C_003E9__33_4;

		public static OnConsequenceDelegate _003C_003E9__33_5;

		public static OnConsequenceDelegate _003C_003E9__33_6;

		public static OnConsequenceDelegate _003C_003E9__33_7;

		public static OnConsequenceDelegate _003C_003E9__33_8;

		public static OnConsequenceDelegate _003C_003E9__33_9;

		public static OnConsequenceDelegate _003C_003E9__33_10;

		public static OnConsequenceDelegate _003C_003E9__33_11;

		public static OnConsequenceDelegate _003C_003E9__33_12;

		public static OnConsequenceDelegate _003C_003E9__33_13;

		public static OnConditionDelegate _003C_003E9__33_15;

		public static OnConditionDelegate _003C_003E9__33_16;

		public static OnConsequenceDelegate _003C_003E9__33_17;

		public static Predicate<TroopRosterElement> _003C_003E9__44_0;

		public static Func<Clan, bool> _003C_003E9__46_0;

		public static Func<MobileParty, bool> _003C_003E9__48_0;

		public static Predicate<TroopRosterElement> _003C_003E9__50_0;

		public static Func<Clan, bool> _003C_003E9__51_0;

		internal bool _003CAddTradeLeaderDialog_003Eb__8_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master";
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst == null;
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_2()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con001");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(2f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_4()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con002");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(10f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_6()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con003");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(15f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_8()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con004");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(9f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_10()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con005");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(11f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_12()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con006");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(9f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_14()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con007");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(11f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_16()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con008");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(12f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_18()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con009");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(10f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_20()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con010");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(9f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_22()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk001");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(17f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_24()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk002");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(16f);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_26()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestSecretLetter.sikaQuestSecretLetter != null && SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState == 1;
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_27()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk019");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_30()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk020");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 44f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_32()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestSecretLetter.sikaQuestSecretLetter != null && SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState == 0;
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_33()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk003");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_35()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk004");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_37()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk005");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 9f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_39()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk006");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 20f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_41()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk007");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 19f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_43()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk008");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 22f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_71(Settlement x)
		{
			return x != null && x.IsActive && x.IsVisible && x.IsCastle;
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_72(Clan x)
		{
			return ((MBObjectBase)x).StringId == "slave_clan_mnr_01";
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_45()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 0;
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_46()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk009");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 2f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_48()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk010");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_51()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk011");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 7f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_53()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk012");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 13f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_55()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(1000);
			TextObject val = new TextObject("{=strSikaInformationMessage051}Vilken the merchant master gave you 2000 dinars as a relief for icluding you in a conflict with the slavers.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
			SikaQuestFirst.sikaQuestFirst.OnFirstSikaQuestUpdated();
			CharacterObject val2 = CharacterObject.Find("story_caravan_master");
			val2.HeroObject.ChangeState((CharacterStates)1);
			MobileParty.MainParty.AddElementToMemberRoster(val2, 1, false);
			PlayerEncounter.EncounteredParty.MobileParty.RemoveParty();
			PlayerEncounter.LeaveEncounter = true;
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_56()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 2;
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_57()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk013");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_59()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk014");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_62()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk015");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 10f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal bool _003CAddTradeLeaderDialog_003Eb__8_64()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 8;
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_65()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk016");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_67()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk017");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddTradeLeaderDialog_003Eb__8_69()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk018");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 0;
		}

		internal void _003CAddSettlementGathererDialog_003Eb__9_2()
		{
			QuestResourceTool.questResourceTool.QuestState = 1;
			QuestResourceTool.questResourceTool.OnQuestResourceToolUpdated();
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 1;
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_4()
		{
			bool result = false;
			if (GameResourcesData.instance.PlayerTree > 9)
			{
				result = true;
			}
			return result;
		}

		internal void _003CAddSettlementGathererDialog_003Eb__9_5()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected O, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected O, but got Unknown
			TextObject val = new TextObject("{=strQuestWindow025}Resource And Tools", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strQuestWindow026}You opened the resource and tools menu, you can open it by pressing 'q' key in scence and through camp menu in campaign map.", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestWindow027}Confirm", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strQuestWindow027}Confirm", (Dictionary<string, object>)null);
			InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)null, (Action)null, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val5, true, false);
			ItemObject val6 = MBObjectManager.Instance.GetObject<ItemObject>("fct_gather_pickaxe");
			MobileParty.MainParty.ItemRoster.AddToCounts(val6, 1);
			TextObject val7 = new TextObject("{=strSikaInformationMessage020}You pick up Ardron's pickaxe. Please press I to Equip it.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val7).ToString(), Colors.Green));
			GameResourcesData.instance.PlayerTree -= 10;
			QuestResourceTool.questResourceTool.QuestState = 2;
			QuestResourceTool.questResourceTool.OnQuestResourceToolUpdated();
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_6()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 2;
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_7()
		{
			bool result = false;
			if (GameResourcesData.instance.PlayerRock > 19)
			{
				result = true;
			}
			return result;
		}

		internal void _003CAddSettlementGathererDialog_003Eb__9_8()
		{
			GameResourcesData.instance.PlayerRock -= 20;
			QuestResourceTool.questResourceTool.QuestState = 3;
			QuestResourceTool.questResourceTool.OnQuestResourceToolUpdated();
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_9()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 3;
		}

		internal bool _003CAddSettlementGathererDialog_003Eb__9_10()
		{
			bool result = false;
			if (GameResourcesData.instance.PlayerFood > 9)
			{
				result = true;
			}
			return result;
		}

		internal void _003CAddSettlementGathererDialog_003Eb__9_11()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected O, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			GameResourcesData.instance.PlayerFood -= 10;
			QuestResourceTool.questResourceTool.QuestState = 5;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 1;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
			QuestResourceTool.questResourceTool.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(500);
			TextObject val = new TextObject("{=strSikaInformationMessage1101}Quest completed! You get 500 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			QuestBlueIce.questBlueIce = new QuestBlueIce("SikaSandBoxQuestBlueIce1", null, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestBlueIce.questBlueIce).StartQuest();
			QuestBlueIce.questBlueIce.QuestState = 0;
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_1()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1001");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 0;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_4()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1101");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 11f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_7()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1104");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_9()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1106");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 11f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_11()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 2;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_12()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1201");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_15()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1204");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 5f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_17()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1206");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 19f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_19()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 8;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_20()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1301");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_21()
		{
			bool result = false;
			if (MobileParty.MainParty.ItemRoster.GetItemNumber(DefaultItems.HardWood) > 9)
			{
				result = true;
			}
			return result;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_24()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1304");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_26()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1306");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 16f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_28()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestSaveSlaves.sikaQuestSaveSlaves == null;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_29()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1401");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 7f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_31()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1403");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_33()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1405");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 2f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_36()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1408");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 7f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_38()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1410");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 17f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_40()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1412");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 23f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_42()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1414");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 5f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_44()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1416");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 15f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_47()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1419");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 17f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_50()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1422");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_77(Settlement x)
		{
			return x != null && ((MBObjectBase)x).StringId == "town_EW6";
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_78(Settlement x)
		{
			return x != null && x.IsActive && x.IsVisible && x.IsTown;
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_52()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 1;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_53()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1501");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_55()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1503");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 15f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_57()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1505");
			MapScene val = new MapScene();
			val = (MapScene)Campaign.Current.MapSceneWrapper;
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 2;
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_59()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 14;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_60()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1601");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_62()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1603");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 13f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_64()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1605");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 16f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddSlaveGirlDialog_003Eb__11_66()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 1;
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_67()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1701");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_69()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1703");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 27f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_72()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1706");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_73()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1707");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal void _003CAddSlaveGirlDialog_003Eb__11_75()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1709");
			SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
			SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 37f, true);
			SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 1;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_2()
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			CharacterObject val = CharacterObject.Find("story_sika_leader");
			QuestMeetSikaKnight.questMeetSikaKnight = new QuestMeetSikaKnight("QuestMeetSikaKnight1", val.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestMeetSikaKnight.questMeetSikaKnight).StartQuest();
			QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 0;
			Settlement questSettlement = SettlementHelper.FindNearestSettlementToPoint(SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement = questSettlement;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 2;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_15(Settlement x)
		{
			return x != null && x.IsActive && x.IsVisible && x.IsTown;
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 2;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_4()
		{
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 3;
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_5()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 5;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_6()
		{
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 6;
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_7()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 7;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_8()
		{
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 8;
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_9()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 13;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_10()
		{
			QuestBlueIce.questBlueIce.QuestState = 14;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_11()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 6;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_12()
		{
			QuestWiseSage.questWiseSage.QuestState = 7;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 3;
			QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
		}

		internal bool _003CAddSikaLeaderDialog_003Eb__12_13()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 1;
		}

		internal void _003CAddSikaLeaderDialog_003Eb__12_14()
		{
			QuestMysteriousWitch.questMysteriousWitch.QuestState = 2;
			QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
		}

		internal bool _003CAddSlaveLeaderDialog_003Eb__13_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_slave_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 3;
		}

		internal void _003CAddSlaveLeaderDialog_003Eb__13_1()
		{
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 4;
			MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_")));
			EncounterManager.StartPartyEncounter(MobileParty.MainParty.Party, randomElementInefficiently.Party);
		}

		internal bool _003CAddSlaveLeaderDialog_003Eb__13_4(MobileParty x)
		{
			return ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_");
		}

		internal bool _003CAddSlaveLeaderDialog_003Eb__13_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_slave_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 4;
		}

		internal void _003CAddSlaveLeaderDialog_003Eb__13_3()
		{
			GameMenu.SwitchToMenu("SlaveLeaderAmbush");
		}

		internal bool _003CAddSlaveSendCapDialog_003Eb__14_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_slave_send_cap";
		}

		internal bool _003CAddSikaKnightLeaderDialog_003Eb__15_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_knight_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 7;
		}

		internal void _003CAddSikaKnightLeaderDialog_003Eb__15_1()
		{
			MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_")));
			if (randomElementInefficiently != null)
			{
				randomElementInefficiently.RemoveParty();
			}
		}

		internal bool _003CAddSikaKnightLeaderDialog_003Eb__15_2(MobileParty x)
		{
			return ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_");
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian");
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState < 6;
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && MobileParty.MainParty.CurrentSettlement != null;
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 0;
		}

		internal void _003CAddSikaKnightDerianDialog_003Eb__16_4()
		{
			if (Hero.MainHero.HitPoints < 21)
			{
				Hero.MainHero.HitPoints = 21;
			}
			QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 1;
			QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
			GameMenu.ActivateGameMenu("SikaKnightAccident");
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_5()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 2;
		}

		internal void _003CAddSikaKnightDerianDialog_003Eb__16_6()
		{
			QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 3;
			QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
			GameMenu.ActivateGameMenu("SikaKnightKilling");
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_7()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3;
		}

		internal void _003CAddSikaKnightDerianDialog_003Eb__16_8()
		{
			QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 4;
			QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_9()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 5;
		}

		internal void _003CAddSikaKnightDerianDialog_003Eb__16_10()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected O, but got Unknown
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Expected O, but got Unknown
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Expected O, but got Unknown
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Expected O, but got Unknown
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected O, but got Unknown
			CharacterObject val = CharacterObject.Find("sika_knight_derian");
			if ((int)val.HeroObject.Occupation != 3)
			{
				val.HeroObject.SetNewOccupation((Occupation)3);
			}
			val.HeroObject.ChangeState((CharacterStates)1);
			AddHeroToPartyAction.Apply(val.HeroObject, MobileParty.MainParty, true);
			val.HeroObject.Clan = Clan.PlayerClan;
			TextObject val2 = new TextObject("{=strSikaInformationMessage042}Derian the wander has joined your party. Now you should seek help from the knights of sika.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), new Color(0f, 1f, 0f, 1f)));
			QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 6;
			QuestMeetSikaKnight.questMeetSikaKnight.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(1000);
			TextObject val3 = new TextObject("{=strSikaInformationMessage1102}Quest completed! You get 1000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
			QuestSikaLord.questSikaLord = new QuestSikaLord("QuestSikaLord1", val.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestSikaLord.questSikaLord).StartQuest();
			QuestSikaLord.questSikaLord.QuestState = 0;
			Settlement questVillage = SettlementHelper.FindNearestVillage((Func<Settlement, bool>)null, (IMapPoint)null);
			QuestSikaLord.questSikaLord.QuestVillage = questVillage;
			TextObject val4 = new TextObject("{=strSikaInformationMessage043}Derian the wander found some track in the house, which points to the nearest village: ", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val4).ToString() + (object)QuestSikaLord.questSikaLord.QuestVillage.Name, Colors.Green));
		}

		internal bool _003CAddSikaKnightDerianDialog_003Eb__16_11()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && Mission.Current != null && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 5;
		}

		internal void _003CAddSikaKnightDerianDialog_003Eb__16_12()
		{
			QuestWiseSage.questWiseSage.QuestState = 6;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 2;
			QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
		}

		internal bool _003CAddSikaEnvoyDialog_003Eb__17_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_envoy");
		}

		internal bool _003CAddSikaEnvoyDialog_003Eb__17_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_envoy") && QuestSikaLord.questSikaLord != null && QuestSikaLord.questSikaLord.QuestState == 0;
		}

		internal void _003CAddSikaEnvoyDialog_003Eb__17_2()
		{
			QuestSikaLord.questSikaLord.QuestState = 1;
			QuestSikaLord.questSikaLord.OnQuestSikaLordUpdated();
			SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState = 2;
			SikaQuestSecretLetter.sikaQuestSecretLetter.OnQuestSecretLetterUpdated();
		}

		internal bool _003CAddSikaWiseSagePrison_003Eb__18_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser_prisoner");
		}

		internal bool _003CAddSikaWiseSagePrison_003Eb__18_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser_prisoner") && QuestSikaLord.questSikaLord != null && QuestSikaLord.questSikaLord.QuestState == 2;
		}

		internal void _003CAddSikaWiseSagePrison_003Eb__18_2()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			QuestSikaLord.questSikaLord.QuestState = 3;
			QuestSikaLord.questSikaLord.OnQuestSikaLordUpdated();
			QuestWiseSage.questWiseSage = new QuestWiseSage("QuestWiseSage1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestWiseSage.questWiseSage).StartQuest();
			QuestWiseSage.questWiseSage.QuestState = 0;
			TextObject val = new TextObject("{=strSikaInformationMessage045}Lorin of the Cagie wants you to take him and his people to your camp.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
		}

		internal bool _003CAddSikaWiseSagePrison_003Eb__18_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser_prisoner");
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser");
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 0;
		}

		internal void _003CAddSikaWiseSage_003Eb__19_2()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected O, but got Unknown
			QuestWiseSage.questWiseSage.QuestState = 1;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			TextObject val = new TextObject("{=strSikaInformationMessage046}Lorin of the Cagie told you that Monnai of the sika is waiting for you in the village hall.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 1 && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall";
		}

		internal void _003CAddSikaWiseSage_003Eb__19_4()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Expected O, but got Unknown
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			QuestWiseSage.questWiseSage.QuestState = 2;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			TextObject val = new TextObject("{=strSikaInformationMessage047}Monnai and Lorin swore they will loyal to you, but that doesn't mean anything to your problem. Lorin said you should defeat Xiang Chu Ba, a rogue nearby, and  try to persuade him to join you cause.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
			CharacterObject val2 = CharacterObject.Find("story_army_adviser");
			QuestBanditXiang.questBanditXiang = new QuestBanditXiang("QuestBanditXiang", val2.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestBanditXiang.questBanditXiang).StartQuest();
			QuestBanditXiang.questBanditXiang.QuestState = 0;
			CharacterObject val3 = CharacterObject.Find("story_village_protecter");
			CharacterObject val4 = CharacterObject.Find("jdy_bdt_04");
			CharacterObject val5 = CharacterObject.Find("pru_bdt_07");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "looters"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val6 = SikaPartyComponent.CreateSikaParty("SikaVillageProtecterFirst", randomElementInefficiently);
			TextObject customName = new TextObject("{=strQuestPartyName012}Xiang the Bandit", (Dictionary<string, object>)null);
			val6.InitializeMobilePartyAroundPosition(defaultPartyTemplate, SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, 20f, 30f, -1);
			val6.Party.MemberRoster.Clear();
			val6.Party.AddMember(val3, 1, 0);
			val6.Party.AddMember(val4, 10, 0);
			val6.Party.AddMember(val5, 20, 0);
			val6.SetCustomName(customName);
			val6.Ai.SetDoNotMakeNewDecisions(true);
			val6.SetMoveModeHold();
			val6.SetPartyUsedByQuest(true);
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_11(Clan x)
		{
			return ((MBObjectBase)x).StringId == "looters";
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_5()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 2;
		}

		internal void _003CAddSikaWiseSage_003Eb__19_6()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Expected O, but got Unknown
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			QuestBanditXiang.questBanditXiang.QuestState = 3;
			QuestBanditXiang.questBanditXiang.OnBlueIceQuestUpdated();
			TextObject val = new TextObject("{=strSikaInformationMessage050}Xiang is taunting you with a large force outside your settlement, Lorin told you just act like your plan anyway.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
			CharacterObject val2 = CharacterObject.Find("story_village_protecter");
			CharacterObject val3 = CharacterObject.Find("jdy_bdt_04");
			CharacterObject val4 = CharacterObject.Find("pru_bdt_07");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "looters"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val5 = SikaPartyComponent.CreateSikaParty("SikaBanditXiangFirst01", randomElementInefficiently);
			TextObject customName = new TextObject("{=strQuestPartyName012}Xiang the Bandit", (Dictionary<string, object>)null);
			val5.InitializeMobilePartyAroundPosition(defaultPartyTemplate, SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, 1f, 2f, -1);
			val5.Party.MemberRoster.Clear();
			val5.Party.AddMember(val2, 1, 0);
			val5.Party.AddMember(val3, 200, 0);
			val5.Party.AddMember(val4, 300, 0);
			val5.SetCustomName(customName);
			val5.Ai.SetDoNotMakeNewDecisions(true);
			val5.SetMoveModeHold();
			val5.SetPartyUsedByQuest(true);
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_12(Clan x)
		{
			return ((MBObjectBase)x).StringId == "looters";
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_7()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 4;
		}

		internal void _003CAddSikaWiseSage_003Eb__19_8()
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			QuestWiseSage.questWiseSage.QuestState = 5;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			QuestSikaHistoryKajer.questSikaHistoryKajer = new QuestSikaHistoryKajer("QuestSikaHistoryKajer1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestSikaHistoryKajer.questSikaHistoryKajer).StartQuest();
			QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 1;
			QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
		}

		internal bool _003CAddSikaWiseSage_003Eb__19_9()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 7;
		}

		internal void _003CAddSikaWiseSage_003Eb__19_10()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected O, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			QuestWiseSage.questWiseSage.QuestState = 8;
			QuestWiseSage.questWiseSage.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(2000);
			TextObject val = new TextObject("{=strSikaInformationMessage1103}Quest completed! You get 2000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 4;
			QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
			QuestMysteriousWitch.questMysteriousWitch = new QuestMysteriousWitch("QuestMysteriousWitch1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestMysteriousWitch.questMysteriousWitch).StartQuest();
			QuestMysteriousWitch.questMysteriousWitch.QuestState = 1;
		}

		internal bool _003CAddSikaSettlementTraderDialog_003Eb__20_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 10;
		}

		internal void _003CAddSikaSettlementTraderDialog_003Eb__20_1()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected O, but got Unknown
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 11;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
			Settlement questSettlement = QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement;
			CharacterObject val = CharacterObject.Find("story_slave_bandit_fighter");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val2 = SikaPartyComponent.CreateSikaParty("story_villager_trader_chaser", randomElementInefficiently);
			val2.InitializeMobilePartyAroundPosition(defaultPartyTemplate, questSettlement.GatePosition, 1f, 1f, -1);
			val2.Party.MemberRoster.Clear();
			val2.Party.AddMember(val, 20, 0);
			val2.SetCustomName(new TextObject("{=strQuestPartyName002}Slaver Searchers", (Dictionary<string, object>)null));
			val2.Ai.SetDoNotMakeNewDecisions(true);
			val2.SetMoveEngageParty(MobileParty.MainParty);
			if (PlayerEncounter.EncounteredParty != null)
			{
				PlayerEncounter.EncounteredParty.MobileParty.RemoveParty();
				PlayerEncounter.LeaveEncounter = true;
				return;
			}
			MobileParty randomElementInefficiently2 = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("SikaTrader_")));
			randomElementInefficiently2.RemoveParty();
		}

		internal bool _003CAddSikaSettlementTraderDialog_003Eb__20_7(Clan x)
		{
			return ((MBObjectBase)x).StringId == "slave_clan_mnr_01";
		}

		internal bool _003CAddSikaSettlementTraderDialog_003Eb__20_8(MobileParty x)
		{
			return ((MBObjectBase)x).StringId.Contains("SikaTrader_");
		}

		internal bool _003CAddSikaSettlementTraderDialog_003Eb__20_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 12;
		}

		internal void _003CAddSikaSettlementTraderDialog_003Eb__20_3()
		{
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 13;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
		}

		internal bool _003CAddSikaSettlementTraderDialog_003Eb__20_4()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 13;
		}

		internal void _003CAddSikaSettlementTraderDialog_003Eb__20_5()
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 14;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(1000);
			TextObject val = new TextObject("{=strSikaInformationMessage1104}Quest completed! You get 1000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
		}

		internal bool _003CAddSikaSettlementTraderDialog_003Eb__20_6()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader");
		}

		internal bool _003CAddSikaSettlementVillagerDialog_003Eb__21_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_villager") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaElinVillagerDialog_003Eb__22_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("elin_villager") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("elf");
		}

		internal bool _003CAddSikaSettlementBlueIceDialog_003Eb__23_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaSettlementBlueIceDialog_003Eb__23_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 15;
		}

		internal bool _003CAddSikaSettlementBlueIceDialog_003Eb__23_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 0;
		}

		internal void _003CAddSikaSettlementBlueIceDialog_003Eb__23_3()
		{
			QuestBlueIce.questBlueIce.QuestState = 1;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
		}

		internal bool _003CAddSikaSettlementBlueIceDialog_003Eb__23_4()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 14;
		}

		internal void _003CAddSikaSettlementBlueIceDialog_003Eb__23_5()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			TextObject val = new TextObject("{=strSikaInformationMessage028}It seems Icey's has greatly improved. hope she can recover.", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strSikaInformationMessage029}Ardron sent some resources to you. You gained 200 stone, wood and food for each.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val2).ToString()), Colors.Green));
			GameResourcesData.instance.PlayerRock += 200;
			GameResourcesData.instance.PlayerTree += 200;
			GameResourcesData.instance.PlayerFood += 200;
			QuestBlueIce.questBlueIce.QuestState = 15;
			QuestBlueIce.questBlueIce.SikaCompleteQuest();
		}

		internal bool _003CAddSikaSettlementBlueIceDialog_003Eb__23_6()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_questnight_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 2;
		}

		internal void _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_2()
		{
			QuestBlueIce.questBlueIce.QuestState = 3;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
			SelfSettlementMission.AddSpawnItem3();
		}

		internal bool _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 4;
		}

		internal void _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_4()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			QuestBlueIce.questBlueIce.QuestState = 5;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
			TextObject val = new TextObject("{=strSikaInformationMessage054}Navi asked you to bring the statue over at night, and it seems that the summoning ceremony can only be held at night.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
		}

		internal bool _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_5()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_questnight_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_6()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_questnight_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 5;
		}

		internal void _003CAddSikaSettlementWarmNaiveDialog_003Eb__24_7()
		{
			QuestBlueIce.questBlueIce.QuestState = 6;
		}

		internal bool _003CAddSikaSettlementSikaLeaveDialog_003Eb__25_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_betray") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
		}

		internal bool _003CAddSikaSettlementXiangDialog_003Eb__26_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter");
		}

		internal bool _003CAddSikaSettlementXiangDialog_003Eb__26_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 0;
		}

		internal bool _003CAddSikaSettlementXiangDialog_003Eb__26_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 1;
		}

		internal void _003CAddSikaSettlementXiangDialog_003Eb__26_3()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected O, but got Unknown
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			CharacterObject val = CharacterObject.Find("story_village_protecter");
			if (MobileParty.MainParty.PrisonRoster.Contains(val))
			{
				MobileParty.MainParty.PrisonRoster.RemoveTroop(val, 1, default(UniqueTroopDescriptor), 0);
			}
			QuestBanditXiang.questBanditXiang.QuestState = 2;
			QuestBanditXiang.questBanditXiang.OnBlueIceQuestUpdated();
			TextObject val2 = new TextObject("{=strSikaInformationMessage048}This time you finally defeat Xiang and his army, now you should ask Lorin about your next step.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val2).ToString()), Colors.Green));
		}

		internal bool _003CAddSikaSettlementXiangDialog_003Eb__26_4()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 3;
		}

		internal void _003CAddSikaSettlementXiangDialog_003Eb__26_5()
		{
			if (GameStateManager.Current.ActiveState.IsMenuState)
			{
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu");
			}
			else
			{
				GameMenu.ActivateGameMenu("SikaVillageProtecterMenu");
			}
		}

		internal bool _003CAddSikaSettlementXiangDialog_003Eb__26_6()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 4;
		}

		internal void _003CAddSikaSettlementXiangDialog_003Eb__26_7()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected O, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected O, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected O, but got Unknown
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			QuestBanditXiang.questBanditXiang.QuestState = 5;
			QuestBanditXiang.questBanditXiang.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(2000);
			TextObject val = new TextObject("{=strSikaInformationMessage1105}Quest completed! You get 2000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			QuestWiseSage.questWiseSage.QuestState = 3;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			GameMenu.ExitToLast();
			PlayerEncounter.EncounteredParty.MobileParty.RemoveParty();
			PlayerEncounter.LeaveEncounter = true;
			PlayerEncounter.Finish(true);
			TextObject val2 = new TextObject("{=strSikaInformationMessage049}Now you can make custom troop and troop tree in your settlement menu.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val2).ToString()), Colors.Green));
			CharacterObject val3 = CharacterObject.Find("story_village_protecter");
			if (MobileParty.MainParty.MemberRoster.Contains(val3))
			{
				MobileParty.MainParty.MemberRoster.RemoveTroop(val3, 1, default(UniqueTroopDescriptor), 0);
			}
		}

		internal bool _003CAddSikaSettlementXiangDialog_003Eb__26_8()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 3;
		}

		internal void _003CAddSikaSettlementXiangDialog_003Eb__26_9()
		{
			QuestWiseSage.questWiseSage.QuestState = 4;
			QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
		}

		internal bool _003CAddSikaSpecialWitchDialog_003Eb__27_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch";
		}

		internal bool _003CAddSikaSpecialWitchDialog_003Eb__27_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 2;
		}

		internal void _003CAddSikaSpecialWitchDialog_003Eb__27_2()
		{
			QuestMysteriousWitch.questMysteriousWitch.QuestState = 3;
			QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
		}

		internal bool _003CAddSikaWitchStudentDialog_003Eb__28_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice";
		}

		internal bool _003CAddSikaWitchStudentDialog_003Eb__28_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState < 6;
		}

		internal bool _003CAddSikaWitchStudentDialog_003Eb__28_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice" && MobileParty.MainParty.CurrentSettlement != null;
		}

		internal bool _003CAddSikaWitchStudentDialog_003Eb__28_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 5;
		}

		internal void _003CAddSikaWitchStudentDialog_003Eb__28_4()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected O, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected O, but got Unknown
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Expected O, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Expected O, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			CharacterObject val = CharacterObject.Find("story_witch_apprentice");
			if ((int)val.HeroObject.Occupation != 3)
			{
				val.HeroObject.SetNewOccupation((Occupation)3);
			}
			val.HeroObject.ChangeState((CharacterStates)1);
			AddHeroToPartyAction.Apply(val.HeroObject, MobileParty.MainParty, true);
			val.HeroObject.Clan = Clan.PlayerClan;
			TextObject val2 = new TextObject("{=strSikaInformationMessage056}You see many scenes, although you don't understand their significance, but the last enemy in that dream is unforgettable. Elin? Another strange race. Now you have no other choice, you look at the Bracelet in your hand and think. You can only go to the forests in the northwest of the mainland to find the territory of the Elin race. Maybe you can get some answers there.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val2).ToString()), Colors.Green));
			QuestMysteriousWitch.questMysteriousWitch.QuestState = 6;
			QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
			QuestMysteriousWitch.questMysteriousWitch.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(1000);
			TextObject val3 = new TextObject("{=strSikaInformationMessage1106}Quest completed! You get 1000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
			QuestElinVillage.questElinVillage = new QuestElinVillage("QuestElinVillage1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestElinVillage.questElinVillage).StartQuest();
			QuestElinVillage.questElinVillage.QuestState = 1;
		}

		internal bool _003CAddSikastory_elin_scoutDialog_003Eb__29_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_scout";
		}

		internal bool _003CAddSikastory_elin_scoutDialog_003Eb__29_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_scout" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 2;
		}

		internal void _003CAddSikastory_elin_scoutDialog_003Eb__29_2()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected O, but got Unknown
			QuestElinVillage.questElinVillage.QuestState = 3;
			QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
			GameMenu.ExitToLast();
			CharacterObject val = CharacterObject.Find("story_slave_bandit_fighter");
			CharacterObject val2 = CharacterObject.Find("story_slave_bandit_rider");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val3 = SikaPartyComponent.CreateSikaParty("mobileparty_save_elin", randomElementInefficiently);
			val3.InitializeMobilePartyAtPosition(defaultPartyTemplate, new Vec2(212f, 747f), -1);
			val3.Party.MemberRoster.Clear();
			val3.Party.AddMember(val, 20, 0);
			val3.Party.AddMember(val2, 20, 0);
			val3.SetCustomName(new TextObject("{=strQuestPartyName014}Slaver Invaders", (Dictionary<string, object>)null));
			val3.Ai.SetDoNotMakeNewDecisions(true);
			val3.SetMoveModeHold();
		}

		internal bool _003CAddSikastory_elin_scoutDialog_003Eb__29_5(Clan x)
		{
			return ((MBObjectBase)x).StringId == "slave_clan_mnr_01";
		}

		internal bool _003CAddSikastory_elin_scoutDialog_003Eb__29_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_scout" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 6;
		}

		internal void _003CAddSikastory_elin_scoutDialog_003Eb__29_4()
		{
			QuestElinVillage.questElinVillage.QuestState = 7;
			QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
		}

		internal bool _003CAddSika_elin_leader_daughter_Dialog_003Eb__30_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter";
		}

		internal bool _003CAddSika_elin_leader_daughter_Dialog_003Eb__30_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter" && QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState < 3;
		}

		internal bool _003CAddSika_elin_leader_daughter_Dialog_003Eb__30_2()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter" && MobileParty.MainParty.CurrentSettlement != null;
		}

		internal bool _003CAddSika_elin_leader_daughter_Dialog_003Eb__30_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 4;
		}

		internal void _003CAddSika_elin_leader_daughter_Dialog_003Eb__30_4()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			TextObject val = new TextObject("{=strSikaInformationMessage057}Elin's princess Melethvon decided to take you into the Elin territory, it's time to go to the Elin territory in the northwest forest.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val).ToString()), Colors.Green));
			QuestElinVillage.questElinVillage.QuestState = 5;
			QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
		}

		internal bool _003CAddSika_elin_leaderDialog_003Eb__31_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader";
		}

		internal bool _003CAddSika_elin_leaderDialog_003Eb__31_1()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 7;
		}

		internal void _003CAddSika_elin_leaderDialog_003Eb__31_2()
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			QuestElinVillage.questElinVillage.QuestState = 8;
			QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
			QuestElinVillage.questElinVillage.SikaCompleteQuest();
			Hero.MainHero.ChangeHeroGold(3000);
			TextObject val = new TextObject("{=strSikaInformationMessage1107}Quest completed! You get 3000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			QuestBanishLand.questBanishLand = new QuestBanishLand("QuestBanishLand1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestBanishLand.questBanishLand).StartQuest();
			QuestBanishLand.questBanishLand.QuestState = 1;
		}

		internal bool _003CAddSika_elin_leaderDialog_003Eb__31_3()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader" && QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState == 2;
		}

		internal void _003CAddSika_elin_leaderDialog_003Eb__31_4()
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Invalid comparison between Unknown and I4
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			Mission.Current.EndMission();
			CharacterObject val = CharacterObject.Find("story_elin_leader_daughter");
			if ((int)val.HeroObject.Occupation != 3)
			{
				val.HeroObject.SetNewOccupation((Occupation)3);
			}
			val.HeroObject.ChangeState((CharacterStates)1);
			AddHeroToPartyAction.Apply(val.HeroObject, MobileParty.MainParty, true);
			val.HeroObject.Clan = Clan.PlayerClan;
			TextObject val2 = new TextObject("{=strSikaInformationMessage058}Elin's princess Melethvon was expelled from Elin and officially joined your party. Now, in the menu of any city, the option to enter the State of Banishment is enabled. After Bracelet recovers energy every week, you can enter the State of Banishment.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val2).ToString()), Colors.Green));
			QuestBanishLand.questBanishLand.QuestState = 3;
			QuestBanishLand.questBanishLand.OnSikaQuestUpdated();
		}

		internal bool _003CAddSikaNormalSikaLeaveDialog_003Eb__32_0()
		{
			return CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_slave_send_cap");
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_0(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_1(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_2(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_3(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_4(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			if (QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 6)
			{
				return true;
			}
			return false;
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_5(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu030}As you charged fearlessly, the enemy troops easily surrounded your men. Instead of taking your men's lives, they asked for ransom. Facing the enemy, you could only attack again. Lost 1000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_6(MenuCallbackArgs x)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			TextObject val = new TextObject("{=strQuestMenu032}In the face of a large number of enemies, even if you do not charge in, your attack will not have a good effect.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu2");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_7(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu034}With your unplanned attack, the enemy's large forces easily surrounded your men. Instead of taking your men's lives, they asked for a ransom. Facing the enemy,you could only attack again. Lost 1000 dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_8(MenuCallbackArgs x)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			TextObject val = new TextObject("{=strQuestMenu037}Your retreat immediately provoked their pursuit.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_9(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu039}In this situation, continuing to attack will only lead to your men being captured. You have to pay ransom. Lost 1000 Dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu2");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_10(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu041}In this situation, maintaining  defense  will only lead to your men being captured. You have to pay ransom. Lost 1000 Dinars.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu2");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_11(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu044}There was no supporting force in the direction you fled. You lost 1000 dinars and returned to the starting point.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_12(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu046}There was no supporting force in the direction you fled. You lost 1000 dinars and returned to the starting point.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_13(MenuCallbackArgs x)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			Hero.MainHero.ChangeHeroGold(-1000);
			TextObject val = new TextObject("{=strQuestMenu048}There was no supporting force in the direction you fled. You lost 1000 dinars and returned to the starting point.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_15(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)16;
			return true;
		}

		internal bool _003CAddSlaveLeaderAmbushMenu_003Eb__33_16(MenuCallbackArgs args)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)1;
			bool flag = false;
			if (QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState > 2)
			{
				flag = true;
			}
			return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
		}

		internal void _003CAddSlaveLeaderAmbushMenu_003Eb__33_17(MenuCallbackArgs args)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			if (!CustomGameSetting.customGameSetting.IsAbleBanishLand)
			{
				TextObject val = new TextObject("{=strSikaInformationMessage059}Not enough energy in the Bracelet, it's not the proper time to enter the land of the banished.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			}
			else
			{
				CustomGameSetting.customGameSetting.IsAbleBanishLand = false;
				cs.fb();
			}
		}

		internal bool _003CPlayerEncounterResult_003Eb__44_0(TroopRosterElement t)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return !((BasicCharacterObject)t.Character).IsPlayerCharacter;
		}

		internal bool _003CSikaKnight_encounter_attack_on_consequence_003Eb__46_0(Clan x)
		{
			return ((MBObjectBase)x).StringId == "looters";
		}

		internal bool _003Cgame_menu_encounter_on_init_speicallose_003Eb__48_0(MobileParty x)
		{
			return ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_");
		}

		internal bool _003CDreamBossPlayerEncounterResult_003Eb__50_0(TroopRosterElement t)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return !((BasicCharacterObject)t.Character).IsPlayerCharacter;
		}

		internal bool _003CSikaDreamBoss_encounter_attack_on_consequence_003Eb__51_0(Clan x)
		{
			return ((MBObjectBase)x).StringId == "dark_wave_knight";
		}
	}

	private bool _isInitBattle;

	private MobileParty _tempEnermy;

	private string _tempString;

	private GameEntity gameEntity;

	private Agent agent;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
		CampaignEvents.ConversationEnded.AddNonSerializedListener((object)this, (Action<CharacterObject>)OnConversationEnded);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		AddTradeLeaderDialog(campaignGameStarter);
		AddSettlementGathererDialog(campaignGameStarter);
		AddSlaveGirlDialog(campaignGameStarter);
		AddSikaLeaderDialog(campaignGameStarter);
		AddSlaveLeaderDialog(campaignGameStarter);
		AddSikaKnightLeaderDialog(campaignGameStarter);
		AddSikaKnightDerianDialog(campaignGameStarter);
		AddSikaEnvoyDialog(campaignGameStarter);
		AddSikaSettlementTraderDialog(campaignGameStarter);
		AddSikaSettlementVillagerDialog(campaignGameStarter);
		AddSlaveLeaderAmbushMenu(campaignGameStarter);
		AddSlaveSendCapDialog(campaignGameStarter);
		AddSikaWiseSagePrison(campaignGameStarter);
		AddSikaWiseSage(campaignGameStarter);
		AddSikaSettlementBlueIceDialog(campaignGameStarter);
		AddSikaSettlementWarmNaiveDialog(campaignGameStarter);
		AddSikaSettlementSikaLeaveDialog(campaignGameStarter);
		AddSikaSettlementXiangDialog(campaignGameStarter);
		AddSikaSpecialWitchDialog(campaignGameStarter);
		AddSikaWitchStudentDialog(campaignGameStarter);
		AddSikaElinVillagerDialog(campaignGameStarter);
		AddSikastory_elin_scoutDialog(campaignGameStarter);
		AddSika_elin_leader_daughter_Dialog(campaignGameStarter);
		AddSika_elin_leaderDialog(campaignGameStarter);
		AddSikaNormalSikaLeaveDialog(campaignGameStarter);
	}

	private void missionvoicestop()
	{
		if (SikaExtensionDataMethod.GlobalSoundEvent != null)
		{
			SikaExtensionDataMethod.GlobalSoundEvent.Stop();
			SikaExtensionDataMethod.GlobalSoundEvent = null;
			SikaExtensionDataMethod.GlobalMissionTimer = null;
		}
	}

	private void showLetter()
	{
		MBInformationManager.ShowSceneNotification((SceneNotificationData)(object)new FirstSceneNotificationData(Hero.MainHero));
	}

	private void AddTradeLeaderDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected O, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected O, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected O, but got Unknown
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected O, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Expected O, but got Unknown
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected O, but got Unknown
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Expected O, but got Unknown
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Expected O, but got Unknown
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Expected O, but got Unknown
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Expected O, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected O, but got Unknown
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Expected O, but got Unknown
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Expected O, but got Unknown
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Expected O, but got Unknown
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Expected O, but got Unknown
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Expected O, but got Unknown
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Expected O, but got Unknown
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Expected O, but got Unknown
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Expected O, but got Unknown
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Expected O, but got Unknown
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Expected O, but got Unknown
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Expected O, but got Unknown
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Expected O, but got Unknown
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Expected O, but got Unknown
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Expected O, but got Unknown
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Expected O, but got Unknown
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Expected O, but got Unknown
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Expected O, but got Unknown
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Expected O, but got Unknown
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Expected O, but got Unknown
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Expected O, but got Unknown
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Expected O, but got Unknown
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Expected O, but got Unknown
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Expected O, but got Unknown
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Expected O, but got Unknown
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Expected O, but got Unknown
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Expected O, but got Unknown
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aee: Expected O, but got Unknown
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Expected O, but got Unknown
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Expected O, but got Unknown
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Expected O, but got Unknown
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb5: Expected O, but got Unknown
		//IL_0c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Expected O, but got Unknown
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7f: Expected O, but got Unknown
		//IL_0c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Expected O, but got Unknown
		//IL_0cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Expected O, but got Unknown
		//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Expected O, but got Unknown
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Expected O, but got Unknown
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Expected O, but got Unknown
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Expected O, but got Unknown
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Expected O, but got Unknown
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Expected O, but got Unknown
		//IL_0e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e45: Expected O, but got Unknown
		//IL_0e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e11: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__8_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master";
			_003C_003Ec._003C_003E9__8_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_common_1", "start", "AddTradeLeaderDialog_common_2", "{=strTalkTradeLeader064}If that's all, I think we must go.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_common_2", "AddTradeLeaderDialog_common_2", "close_window", "{=strTalkTradeLeader065}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__8_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst == null;
			_003C_003Ec._003C_003E9__8_1 = val2;
			obj2 = (object)val2;
		}
		object obj3 = _003C_003Ec._003C_003E9__8_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con001");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(2f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_1", "start", "AddTradeLeaderDialog_first_night_2", "{=strTalkTradeLeader001}So, what did we talked about last time?", (OnConditionDelegate)obj2, (OnConsequenceDelegate)obj3, 130, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_2", "AddTradeLeaderDialog_first_night_2", "AddTradeLeaderDialog_first_night_3", "{=strTalkTradeLeader002}Last time we talked about the creation myth of the land of sika.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__8_4;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con002");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(10f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_4 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_3", "AddTradeLeaderDialog_first_night_3", "AddTradeLeaderDialog_first_night_4", "{=strTalkTradeLeader003}Of course, legend says, in the end of the university, there is a place full of chaotic energy, in the ancient times, the great deities,thirsty for such power, start an endless war.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj4, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_4", "AddTradeLeaderDialog_first_night_4", "AddTradeLeaderDialog_first_night_5", "{=strTalkTradeLeader004}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__8_6;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con003");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(15f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_6 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_5", "AddTradeLeaderDialog_first_night_5", "AddTradeLeaderDialog_first_night_6", "{=strTalkTradeLeader005}The war almost destoryed the entire world, until the godess of peace's proposal put an end to it. But, the game of power didn't stop, the gods create the races of our world, and a new war in their gods's name soon erupted between them.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_6", "AddTradeLeaderDialog_first_night_6", "AddTradeLeaderDialog_first_night_7", "{=strTalkTradeLeader006}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__8_8;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con004");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(9f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_8 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_7", "AddTradeLeaderDialog_first_night_7", "AddTradeLeaderDialog_first_night_8", "{=strTalkTradeLeader007}No one knows how long does this war last, the only thing we know is the mankind outlast this onslaught and rule the continent.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_8", "AddTradeLeaderDialog_first_night_8", "AddTradeLeaderDialog_first_night_9", "{=strTalkTradeLeader008}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__8_10;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con005");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(11f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_10 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_9", "AddTradeLeaderDialog_first_night_9", "AddTradeLeaderDialog_first_night_10", "{=strTalkTradeLeader009}In this age of conflict, from the south horizon with endless black land, an otherworldly evil thrive.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj7, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_10", "AddTradeLeaderDialog_first_night_10", "AddTradeLeaderDialog_first_night_11", "{=strTalkTradeLeader010}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__8_12;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con006");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(9f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_12 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_11", "AddTradeLeaderDialog_first_night_11", "AddTradeLeaderDialog_first_night_12", "{=strTalkTradeLeader011}Just when human beings thought that they had stabilized their territory, in the black lands where no one noticed, evil forces pirece the whole continent like arrows.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj8, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_12", "AddTradeLeaderDialog_first_night_12", "AddTradeLeaderDialog_first_night_13", "{=strTalkTradeLeader012}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__8_14;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con007");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(11f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_14 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_13", "AddTradeLeaderDialog_first_night_13", "AddTradeLeaderDialog_first_night_14", "{=strTalkTradeLeader013}The whole continent has once again fallen into endless wars and chaos. Darkness and despair spread to the whole continent. At this time, human beings could barely survive in the shadow.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_14", "AddTradeLeaderDialog_first_night_14", "AddTradeLeaderDialog_first_night_15", "{=strTalkTradeLeader014}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__8_16;
		if (obj10 == null)
		{
			OnConsequenceDelegate val10 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con008");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(12f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_16 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_15", "AddTradeLeaderDialog_first_night_15", "AddTradeLeaderDialog_first_night_16", "{=strTalkTradeLeader015}Just when all hope seems dissipated, mankind finally launched the final decisive battle. The sword of the hero collided with the evil force at the last moment, and with the blood of the hero came the light of tomorrow!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj10, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_16", "AddTradeLeaderDialog_first_night_16", "AddTradeLeaderDialog_first_night_17", "{=strTalkTradeLeader016}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__8_18;
		if (obj11 == null)
		{
			OnConsequenceDelegate val11 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con009");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(10f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_18 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_17", "AddTradeLeaderDialog_first_night_17", "AddTradeLeaderDialog_first_night_18", "{=strTalkTradeLeader017}But peace didn't follow, the insidious conspiracy, the conflict between faith, the mankind struggle against each other.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj11, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_18", "AddTradeLeaderDialog_first_night_18", "AddTradeLeaderDialog_first_night_19", "{=strTalkTradeLeader018}Continue", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj12 = _003C_003Ec._003C_003E9__8_20;
		if (obj12 == null)
		{
			OnConsequenceDelegate val12 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_firstnight_con010");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(9f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_20 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_19", "AddTradeLeaderDialog_first_night_19", "AddTradeLeaderDialog_first_night_20", "{=strTalkTradeLeader019}There is a new tide of war between the human civlization. The path of future is unclear.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj12, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_20", "AddTradeLeaderDialog_first_night_20", "AddTradeLeaderDialog_first_night_21", "{=strTalkTradeLeader020}Interesting story, so who rule the continet in our time?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj13 = _003C_003Ec._003C_003E9__8_22;
		if (obj13 == null)
		{
			OnConsequenceDelegate val13 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk001");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(17f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_22 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_21", "AddTradeLeaderDialog_first_night_21", "AddTradeLeaderDialog_first_night_22", "{=strTalkTradeLeader021}Now there are 8 main factions in the continet, the legions of Wulltes and kingdom of Nekenia in the north, Mogrian tribes and lomoca Shogunate in the center, Emirate of rabblam, Prouen federation, Yan dynasty and Yarian witch kings in the south, they all rule a part of the continet.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj13, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_22", "AddTradeLeaderDialog_first_night_22", "AddTradeLeaderDialog_first_night_23", "{=strTalkTradeLeader022}Sounds like they are very powerful, so, Are there any other factions in this land?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj14 = _003C_003Ec._003C_003E9__8_24;
		if (obj14 == null)
		{
			OnConsequenceDelegate val14 = delegate
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk002");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.GlobalMissionTimer = new MissionTimer(16f);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_24 = val14;
			obj14 = (object)val14;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_first_night_23", "AddTradeLeaderDialog_first_night_23", "AddTradeLeaderDialog_first_night_24", "{=strTalkTradeLeader023}The main territory of this continent is occupied by them, but this continent is said to be the first continent in the world, where many races and factions were born and died. It is said that many factions have disappeared from the public's eyes, but as far as I know, their forces may not be weaker than those of these countries!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj14, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_first_night_24", "AddTradeLeaderDialog_first_night_24", "close_window", "{=strTalkTradeLeader024}I see. no more questions for now.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			missionvoicestop();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj15 = _003C_003Ec._003C_003E9__8_26;
		if (obj15 == null)
		{
			OnConditionDelegate val15 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestSecretLetter.sikaQuestSecretLetter != null && SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState == 1;
			_003C_003Ec._003C_003E9__8_26 = val15;
			obj15 = (object)val15;
		}
		object obj16 = _003C_003Ec._003C_003E9__8_27;
		if (obj16 == null)
		{
			OnConsequenceDelegate val16 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk019");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_27 = val16;
			obj16 = (object)val16;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_left_1", "start", "AddTradeLeaderDialog_Tavern_left_2", "{=strTalkTradeLeader060}I will leave soon, see you next time.", (OnConditionDelegate)obj15, (OnConsequenceDelegate)obj16, 110, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_left_2", "AddTradeLeaderDialog_Tavern_left_2", "AddTradeLeaderDialog_Tavern_left_4", "{=strTalkTradeLeader061}I want to know who the slavers is?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_left_3", "AddTradeLeaderDialog_Tavern_left_2", "close_window", "{=strTalkTradeLeader062}I know, take care!", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj17 = _003C_003Ec._003C_003E9__8_30;
		if (obj17 == null)
		{
			OnConsequenceDelegate val17 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk020");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 44f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_30 = val17;
			obj17 = (object)val17;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_left_4", "AddTradeLeaderDialog_Tavern_left_4", "AddTradeLeaderDialog_Tavern_left_5", "{=strTalkTradeLeader063}Frankly, I don't know who's really behind them either, the only thing I know is the slavers trade slaves all across the continent, no matter war prisoner or debt slave. If you were enslaved by them, you will be a slave for life, and you can only serve the master buy you from the slavers. They will hunt you down if you want to escape or disobey your master. Few can escape from such hunt, maybe they escape to the other continents. Because the slavers reward those who help them generously, and every kingdom's slave trade are count on them. that's all I know about them.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj17, 99, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_left_5", "AddTradeLeaderDialog_Tavern_left_5", "close_window", "{=strTalkTradeLeader062}I know, take care!", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj18 = _003C_003Ec._003C_003E9__8_32;
		if (obj18 == null)
		{
			OnConditionDelegate val18 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestSecretLetter.sikaQuestSecretLetter != null && SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState == 0;
			_003C_003Ec._003C_003E9__8_32 = val18;
			obj18 = (object)val18;
		}
		object obj19 = _003C_003Ec._003C_003E9__8_33;
		if (obj19 == null)
		{
			OnConsequenceDelegate val19 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk003");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_33 = val19;
			obj19 = (object)val19;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_1", "start", "AddTradeLeaderDialog_Tavern_2", "{=strTalkTradeLeader048}Finally, you come, I thought you were escaped.", (OnConditionDelegate)obj18, (OnConsequenceDelegate)obj19, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_2", "AddTradeLeaderDialog_Tavern_2", "AddTradeLeaderDialog_Tavern_3", "{=strTalkTradeLeader049}What happened?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj20 = _003C_003Ec._003C_003E9__8_35;
		if (obj20 == null)
		{
			OnConsequenceDelegate val20 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk004");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_35 = val20;
			obj20 = (object)val20;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_3", "AddTradeLeaderDialog_Tavern_3", "AddTradeLeaderDialog_Tavern_4", "{=strTalkTradeLeader050}What happened? did you know we just attacked the slavers?", (OnConditionDelegate)null, (OnConsequenceDelegate)obj20, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_4", "AddTradeLeaderDialog_Tavern_4", "AddTradeLeaderDialog_Tavern_5", "{=strTalkTradeLeader051}I know, who are they?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj21 = _003C_003Ec._003C_003E9__8_37;
		if (obj21 == null)
		{
			OnConsequenceDelegate val21 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk005");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 9f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_37 = val21;
			obj21 = (object)val21;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_5", "AddTradeLeaderDialog_Tavern_5", "AddTradeLeaderDialog_Tavern_6", "{=strTalkTradeLeader052}And you saved one of their slave? don't you know you are playing with fire? Oh, we are doomed! didn't find out who they are before we act will be our last mistake!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj21, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_6", "AddTradeLeaderDialog_Tavern_6", "AddTradeLeaderDialog_Tavern_7", "{=strTalkTradeLeader053}What happened, you look so scared.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj22 = _003C_003Ec._003C_003E9__8_39;
		if (obj22 == null)
		{
			OnConsequenceDelegate val22 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk006");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 20f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_39 = val22;
			obj22 = (object)val22;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_7", "AddTradeLeaderDialog_Tavern_7", "AddTradeLeaderDialog_Tavern_8", "{=strTalkTradeLeader054}Yes, the slavers, they control all the slave trade in this land, every kingdom support them! There used to be a king of a small kingdom, who fall in love with a slave, and he asked the slavers to set her free, then, you know what happened?", (OnConditionDelegate)null, (OnConsequenceDelegate)obj22, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_8", "AddTradeLeaderDialog_Tavern_8", "AddTradeLeaderDialog_Tavern_9", "{=strTalkTradeLeader055}They free her?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj23 = _003C_003Ec._003C_003E9__8_41;
		if (obj23 == null)
		{
			OnConsequenceDelegate val23 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk007");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 19f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_41 = val23;
			obj23 = (object)val23;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_9", "AddTradeLeaderDialog_Tavern_9", "AddTradeLeaderDialog_Tavern_10", "{=strTalkTradeLeader056}Of course not you idiot, instead, the slavers conquer that country, every single survivor become slave. All the faction in this continent support these bastards, If I were you I'll free that slave and escape as fast as I can.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj23, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_10", "AddTradeLeaderDialog_Tavern_10", "AddTradeLeaderDialog_Tavern_11", "{=strTalkTradeLeader057}I won't escape.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj24 = _003C_003Ec._003C_003E9__8_43;
		if (obj24 == null)
		{
			OnConsequenceDelegate val24 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk008");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 22f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__8_43 = val24;
			obj24 = (object)val24;
		}
		campaignGameStarter.AddDialogLine("AddTradeLeaderDialog_Tavern_11", "AddTradeLeaderDialog_Tavern_11", "AddTradeLeaderDialog_Tavern_12", "{=strTalkTradeLeader058}I have tell you what I must. the slavers won't let us go. Oh, the letter, I think you should take it, I will go to another continent. also here are 2000 dinars, as Compensation, If I know they are the slavers's member, I won't get you involved, farewell.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj24, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddTradeLeaderDialog_Tavern_12", "AddTradeLeaderDialog_Tavern_12", "close_window", "{=strTalkTradeLeader059}(Take the letter and coins.)", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected O, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected O, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected O, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Expected O, but got Unknown
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected O, but got Unknown
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected O, but got Unknown
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Expected O, but got Unknown
			stopvoice();
			SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState = 1;
			Hero.MainHero.ChangeHeroGold(2000);
			TextObject val39 = new TextObject("{=strSikaInformationMessage051}Vilken the merchant master gave you 2000 dinars as a relief for icluding you in a conflict with the slavers.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val39).ToString(), new Color(0f, 1f, 0f, 1f)));
			TextObject val40 = new TextObject("{=strQuestWindow016}A greeting from the Knights of sika", (Dictionary<string, object>)null);
			TextObject val41 = new TextObject("{=strQuestWindow017}Dear traveler: Knights of Sika sincere greetings you. We welcome friends from all over the world to visit us. We the Lnights of Sika have been guarding countless people when the continent was in chaos. If you have the same vision as us, we look forward to your meeting with us. This letter is a proof for you when you meet our messenger. We look forward to communicating with you. Greetings from {newline} {newline}Knights of sika.", (Dictionary<string, object>)null);
			TextObject val42 = new TextObject("{=strQuestWindow018}Put the letter back into your bag.", (Dictionary<string, object>)null);
			TextObject val43 = new TextObject("{=strQuestWindow018}Put the letter back into your bag.", (Dictionary<string, object>)null);
			InquiryData val44 = new InquiryData(((object)val40).ToString(), ((object)val41).ToString(), true, false, ((object)val42).ToString(), ((object)val43).ToString(), (Action)showLetter, (Action)showLetter, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val44, true, false);
			TextObject val45 = new TextObject("{=strSikaInformationMessage052}You take the strange letter from Vilken, maybe you will need it in the future.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val45).ToString(), new Color(0f, 1f, 0f, 1f)));
			SikaQuestSecretLetter.sikaQuestSecretLetter.OnQuestSecretLetterUpdated();
			CharacterObject val46 = CharacterObject.Find("story_caravan_master");
			val46.HeroObject.ChangeState((CharacterStates)6);
			if (MobileParty.MainParty.MemberRoster.Contains(val46))
			{
				MobileParty.MainParty.MemberRoster.RemoveTroop(val46, 1, default(UniqueTroopDescriptor), 0);
			}
			Hero.MainHero.CurrentSettlement.LocationComplex.RemoveCharacterIfExists(val46.HeroObject);
			Settlement val47 = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsCastle));
			CharacterObject val48 = CharacterObject.Find("story_slave_bandit_fighter");
			Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
			PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
			MobileParty val49 = SikaPartyComponent.CreateSikaParty("story_slave_bandit_fighter_", randomElementInefficiently);
			val49.InitializeMobilePartyAroundPosition(defaultPartyTemplate, val47.GatePosition, 8f, 8f, -1);
			val49.Party.MemberRoster.Clear();
			val49.Party.AddMember(val48, 30, 0);
			val49.SetCustomName(new TextObject("{=strQuestPartyName001}Slaver Warriors", (Dictionary<string, object>)null));
			val49.Ai.SetDoNotMakeNewDecisions(true);
			val49.SetMoveModeHold();
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.OnSaveSlavesQuestUpdated();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj25 = _003C_003Ec._003C_003E9__8_45;
		if (obj25 == null)
		{
			OnConditionDelegate val25 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 0;
			_003C_003Ec._003C_003E9__8_45 = val25;
			obj25 = (object)val25;
		}
		object obj26 = _003C_003Ec._003C_003E9__8_46;
		if (obj26 == null)
		{
			OnConsequenceDelegate val26 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk009");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 2f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_46 = val26;
			obj26 = (object)val26;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_1", "start", "AddFirstDialog_start_1", "{=strTalkTradeLeader025}{PLAYER.NAME}, are you still alive?", (OnConditionDelegate)obj25, (OnConsequenceDelegate)obj26, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_2", "AddFirstDialog_start_1", "AddFirstDialog_start_2", "{=strTalkTradeLeader026}I guess I survived the onslaught, and how did you survived that?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj27 = _003C_003Ec._003C_003E9__8_48;
		if (obj27 == null)
		{
			OnConsequenceDelegate val27 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk010");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_48 = val27;
			obj27 = (object)val27;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_3", "AddFirstDialog_start_2", "AddFirstDialog_start_3", "{=strTalkTradeLeader027}I am a merchant, I found a place to hide last night.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj27, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_4", "AddFirstDialog_start_3", "AddFirstDialog_start_4", "{=strTalkTradeLeader028}Ha, I guess that means you run for your life! Then why are you coming back?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_5", "AddFirstDialog_start_3", "AddFirstDialog_start_4", "{=strTalkTradeLeader029}I understand, Then why are you coming back?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj28 = _003C_003Ec._003C_003E9__8_51;
		if (obj28 == null)
		{
			OnConsequenceDelegate val28 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk011");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 7f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_51 = val28;
			obj28 = (object)val28;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_6", "AddFirstDialog_start_4", "AddFirstDialog_start_5", "{=strTalkTradeLeader030}There's an important letter in my cargo. I must recover it from those bandits.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj28, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_7", "AddFirstDialog_start_5", "AddFirstDialog_start_6", "{=strTalkTradeLeader031}What's your plan?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj29 = _003C_003Ec._003C_003E9__8_53;
		if (obj29 == null)
		{
			OnConsequenceDelegate val29 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk012");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 13f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_53 = val29;
			obj29 = (object)val29;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_8", "AddFirstDialog_start_6", "AddFirstDialog_start_7", "{=strTalkTradeLeader032}I guess you will have a chance if last night they didn't launch a suprise attack. I have some money left in my pocket. You can recruit some soldiers in the nearby villages, and I know their direction. If you can defeat those bandits, half of my cargo will be yours.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj29, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_9", "AddFirstDialog_start_7", "AddFirstDialog_start_8", "{=strTalkTradeLeader033}I'll try.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj30 = _003C_003Ec._003C_003E9__8_55;
		if (obj30 == null)
		{
			OnConsequenceDelegate val30 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(1000);
				TextObject val39 = new TextObject("{=strSikaInformationMessage051}Vilken the merchant master gave you 2000 dinars as a relief for icluding you in a conflict with the slavers.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val39).ToString(), new Color(0f, 1f, 0f, 1f)));
				SikaQuestFirst.sikaQuestFirst.OnFirstSikaQuestUpdated();
				CharacterObject val40 = CharacterObject.Find("story_caravan_master");
				val40.HeroObject.ChangeState((CharacterStates)1);
				MobileParty.MainParty.AddElementToMemberRoster(val40, 1, false);
				PlayerEncounter.EncounteredParty.MobileParty.RemoveParty();
				PlayerEncounter.LeaveEncounter = true;
			};
			_003C_003Ec._003C_003E9__8_55 = val30;
			obj30 = (object)val30;
		}
		campaignGameStarter.AddPlayerLine("AddFirstDialog_10", "AddFirstDialog_start_8", "close_window", "{=strTalkTradeLeader034}Of course, let's begin.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj30, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj31 = _003C_003Ec._003C_003E9__8_56;
		if (obj31 == null)
		{
			OnConditionDelegate val31 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 2;
			_003C_003Ec._003C_003E9__8_56 = val31;
			obj31 = (object)val31;
		}
		object obj32 = _003C_003Ec._003C_003E9__8_57;
		if (obj32 == null)
		{
			OnConsequenceDelegate val32 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk013");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_57 = val32;
			obj32 = (object)val32;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_second_1", "start", "AddFirstDialog_second_1", "{=strTalkTradeLeader035}{PLAYER.NAME}, looks like we now have enough troop to strike them.", (OnConditionDelegate)obj31, (OnConsequenceDelegate)obj32, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_second_2", "AddFirstDialog_second_1", "AddFirstDialog_second_2", "{=strTalkTradeLeader036}What should I do for now?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj33 = _003C_003Ec._003C_003E9__8_59;
		if (obj33 == null)
		{
			OnConsequenceDelegate val33 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk014");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_59 = val33;
			obj33 = (object)val33;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_second_3", "AddFirstDialog_second_2", "AddFirstDialog_second_3", "{=strTalkTradeLeader037}They should be near the village they attacked us.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj33, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_second_4", "AddFirstDialog_second_3", "AddFirstDialog_second_5", "{=strTalkTradeLeader038}Ok, let's go.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_second_5", "AddFirstDialog_second_3", "AddFirstDialog_second_5", "{=strTalkTradeLeader039}I know, wait for me.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj34 = _003C_003Ec._003C_003E9__8_62;
		if (obj34 == null)
		{
			OnConsequenceDelegate val34 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk015");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 10f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_62 = val34;
			obj34 = (object)val34;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_second_6", "AddFirstDialog_second_5", "AddFirstDialog_second_6", "{=strTalkTradeLeader040}My intel suggest they scattered around the village, we can sneak around them and use suprise element to divide and conquer.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj34, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_second_7", "AddFirstDialog_second_6", "close_window", "{=strTalkTradeLeader041}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
			SikaQuestFirst.sikaQuestFirst.QuestState = 3;
			SikaQuestFirst.sikaQuestFirst.OnFirstSikaQuestUpdated();
			if (PlayerEncounter.InsideSettlement)
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
			}
			else if (PlayerEncounter.Current != null)
			{
				PlayerEncounter.LeaveEncounter = true;
			}
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj35 = _003C_003Ec._003C_003E9__8_64;
		if (obj35 == null)
		{
			OnConditionDelegate val35 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_caravan_master" && SikaQuestFirst.sikaQuestFirst != null && SikaQuestFirst.sikaQuestFirst.QuestState == 8;
			_003C_003Ec._003C_003E9__8_64 = val35;
			obj35 = (object)val35;
		}
		object obj36 = _003C_003Ec._003C_003E9__8_65;
		if (obj36 == null)
		{
			OnConsequenceDelegate val36 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk016");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_65 = val36;
			obj36 = (object)val36;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_third_1", "start", "AddFirstDialog_third_1", "{=strTalkTradeLeader042}Thank you,{PLAYER.NAME}, here are the cargo I promised you.", (OnConditionDelegate)obj35, (OnConsequenceDelegate)obj36, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_third_2", "AddFirstDialog_third_1", "AddFirstDialog_third_2", "{=strTalkTradeLeader043}So, what's next?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj37 = _003C_003Ec._003C_003E9__8_67;
		if (obj37 == null)
		{
			OnConsequenceDelegate val37 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk017");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_67 = val37;
			obj37 = (object)val37;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_third_3", "AddFirstDialog_third_2", "AddFirstDialog_third_3", "{=strTalkTradeLeader044}I think I will sell the remaining cargo in the town.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj37, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_third_4", "AddFirstDialog_third_3", "AddFirstDialog_third_4", "{=strTalkTradeLeader045}Did you find that letter?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj38 = _003C_003Ec._003C_003E9__8_69;
		if (obj38 == null)
		{
			OnConsequenceDelegate val38 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_Vilken_talk018");
				MapScene val39 = new MapScene();
				val39 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val39.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__8_69 = val38;
			obj38 = (object)val38;
		}
		campaignGameStarter.AddDialogLine("AddFirstDialog_third_5", "AddFirstDialog_third_4", "AddFirstDialog_third_5", "{=strTalkTradeLeader046}Of course, now I must heading to the nearest town and sell the cargo, you will find me in the tavern.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj38, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddFirstDialog_third_6", "AddFirstDialog_third_5", "close_window", "{=strTalkTradeLeader047}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Expected O, but got Unknown
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Expected O, but got Unknown
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected O, but got Unknown
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Expected O, but got Unknown
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected O, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected O, but got Unknown
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Expected O, but got Unknown
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Expected O, but got Unknown
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Expected O, but got Unknown
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Expected O, but got Unknown
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Expected O, but got Unknown
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Expected O, but got Unknown
			stopvoice();
			CharacterObject val39 = CharacterObject.Find("story_caravan_master");
			while (MobileParty.MainParty.MemberRoster.Contains(val39))
			{
				MobileParty.MainParty.MemberRoster.RemoveTroop(val39, 1, default(UniqueTroopDescriptor), 0);
				val39.HeroObject.ChangeState((CharacterStates)6);
			}
			ItemObject val40 = MBObjectManager.Instance.GetObject<ItemObject>("mule");
			ItemObject val41 = MBObjectManager.Instance.GetObject<ItemObject>("oil");
			ItemObject val42 = MBObjectManager.Instance.GetObject<ItemObject>("fur");
			MobileParty.MainParty.ItemRoster.AddToCounts(DefaultItems.Grain, 10);
			MobileParty.MainParty.ItemRoster.AddToCounts(DefaultItems.Meat, 5);
			MobileParty.MainParty.ItemRoster.AddToCounts(val40, 3);
			MobileParty.MainParty.ItemRoster.AddToCounts(val41, 3);
			MobileParty.MainParty.ItemRoster.AddToCounts(val42, 3);
			TextObject val43 = new TextObject("{=strSikaInformationMessage004}You pick up the merchant master's cargo.", (Dictionary<string, object>)null);
			TextObject val44 = new TextObject("{=strSikaInformationMessage005}You pick up some grain.", (Dictionary<string, object>)null);
			TextObject val45 = new TextObject("{=strSikaInformationMessage006}You pick up some meat.", (Dictionary<string, object>)null);
			TextObject val46 = new TextObject("{=strSikaInformationMessage007}You pick up some fur.", (Dictionary<string, object>)null);
			TextObject val47 = new TextObject("{=strSikaInformationMessage008}You pick up some oil.", (Dictionary<string, object>)null);
			TextObject val48 = new TextObject("{=strSikaInformationMessage009}You get a donkey.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val43).ToString(), new Color(0f, 1f, 0f, 1f)));
			InformationManager.DisplayMessage(new InformationMessage(((object)val44).ToString(), new Color(0f, 1f, 0f, 1f)));
			InformationManager.DisplayMessage(new InformationMessage(((object)val45).ToString(), new Color(0f, 1f, 0f, 1f)));
			InformationManager.DisplayMessage(new InformationMessage(((object)val46).ToString(), new Color(0f, 1f, 0f, 1f)));
			InformationManager.DisplayMessage(new InformationMessage(((object)val47).ToString(), new Color(0f, 1f, 0f, 1f)));
			InformationManager.DisplayMessage(new InformationMessage(((object)val48).ToString(), new Color(0f, 1f, 0f, 1f)));
			SikaQuestFirst.sikaQuestFirst.QuestState = 9;
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSettlementGathererDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Expected O, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__9_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__9_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_1", "start", "AddSettlementGathererDialog_2", "{=strTalkSettlementGatherer025}Hello, my master.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_2", "AddSettlementGathererDialog_2", "close_window", "{=strTalkSettlementGatherer026}Bye.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__9_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 0;
			_003C_003Ec._003C_003E9__9_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_first_1", "start", "AddSettlementGathererDialog_first_2", "{=strTalkSettlementGatherer001}Here comes my master! Master, lots of resource here, enough for the construction of our village.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_first_2", "AddSettlementGathererDialog_first_2", "AddSettlementGathererDialog_first_3", "{=strTalkSettlementGatherer002}Something I can help?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_first_3", "AddSettlementGathererDialog_first_3", "AddSettlementGathererDialog_first_4", "{=strTalkSettlementGatherer003}Ah, master offer help to Ardron, Ardron feel tired, Ardron hope master go to the forest ahead and bring 10 hardwood here.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__9_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				QuestResourceTool.questResourceTool.QuestState = 1;
				QuestResourceTool.questResourceTool.OnQuestResourceToolUpdated();
			};
			_003C_003Ec._003C_003E9__9_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_first_4", "AddSettlementGathererDialog_first_4", "close_window", "{=strTalkSettlementGatherer004}Of course, I'll collect those hardwood for you.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__9_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 1;
			_003C_003Ec._003C_003E9__9_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_second_1", "start", "AddSettlementGathererDialog_second_2", "{=strTalkSettlementGatherer005}Ardron feel tired, have master already collected the hardwood?", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__9_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = delegate
			{
				bool result = false;
				if (GameResourcesData.instance.PlayerTree > 9)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__9_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_second_2", "AddSettlementGathererDialog_second_2", "AddSettlementGathererDialog_second_4", "{=strTalkSettlementGatherer006}Of course, here you are, anything else?", (OnConditionDelegate)obj5, (OnConsequenceDelegate)null, 102, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_second_3", "AddSettlementGathererDialog_second_2", "close_window", "{=strTalkSettlementGatherer007}I haven't finished yet.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_second_4", "AddSettlementGathererDialog_second_4", "AddSettlementGathererDialog_second_5", "{=strTalkSettlementGatherer008}Perfect, and Ardron can tell master how to craft tools, with tools master can collect resource faster. Ardron want master to mine some stone, 20 unit. Master can use Ardron's pickaxe.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__9_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Expected O, but got Unknown
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Expected O, but got Unknown
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Expected O, but got Unknown
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Expected O, but got Unknown
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Expected O, but got Unknown
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b0: Expected O, but got Unknown
				TextObject val13 = new TextObject("{=strQuestWindow025}Resource And Tools", (Dictionary<string, object>)null);
				TextObject val14 = new TextObject("{=strQuestWindow026}You opened the resource and tools menu, you can open it by pressing 'q' key in scence and through camp menu in campaign map.", (Dictionary<string, object>)null);
				TextObject val15 = new TextObject("{=strQuestWindow027}Confirm", (Dictionary<string, object>)null);
				TextObject val16 = new TextObject("{=strQuestWindow027}Confirm", (Dictionary<string, object>)null);
				InquiryData val17 = new InquiryData(((object)val13).ToString(), ((object)val14).ToString(), true, false, ((object)val15).ToString(), ((object)val16).ToString(), (Action)null, (Action)null, "", 0f, (Action)null);
				InformationManager.ShowInquiry(val17, true, false);
				ItemObject val18 = MBObjectManager.Instance.GetObject<ItemObject>("fct_gather_pickaxe");
				MobileParty.MainParty.ItemRoster.AddToCounts(val18, 1);
				TextObject val19 = new TextObject("{=strSikaInformationMessage020}You pick up Ardron's pickaxe. Please press I to Equip it.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val19).ToString(), Colors.Green));
				GameResourcesData.instance.PlayerTree -= 10;
				QuestResourceTool.questResourceTool.QuestState = 2;
				QuestResourceTool.questResourceTool.OnQuestResourceToolUpdated();
			};
			_003C_003Ec._003C_003E9__9_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_second_5", "AddSettlementGathererDialog_second_5", "close_window", "{=strTalkSettlementGatherer009}Of course.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__9_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 2;
			_003C_003Ec._003C_003E9__9_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_third_1", "start", "AddSettlementGathererDialog_third_2", "{=strTalkSettlementGatherer010}Have master finished yet?", (OnConditionDelegate)obj7, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__9_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = delegate
			{
				bool result = false;
				if (GameResourcesData.instance.PlayerRock > 19)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__9_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_third_2", "AddSettlementGathererDialog_third_2", "AddSettlementGathererDialog_third_4", "{=strTalkSettlementGatherer011}I have collected 20 units of stone, anything else?", (OnConditionDelegate)obj8, (OnConsequenceDelegate)null, 102, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_third_3", "AddSettlementGathererDialog_third_2", "close_window", "{=strTalkSettlementGatherer012}I haven't finished it yet.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_third_4", "AddSettlementGathererDialog_third_4", "AddSettlementGathererDialog_third_5", "{=strTalkSettlementGatherer013}Looks like master finished the his work, Ardron already feel hungry. Master, lots of boar live in the forest ahead, can master catch some for Ardron and village? Ardron need ten boars.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__9_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				GameResourcesData.instance.PlayerRock -= 20;
				QuestResourceTool.questResourceTool.QuestState = 3;
				QuestResourceTool.questResourceTool.OnQuestResourceToolUpdated();
			};
			_003C_003Ec._003C_003E9__9_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_third_5", "AddSettlementGathererDialog_third_5", "close_window", "{=strTalkSettlementGatherer014}No problem.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__9_9;
		if (obj10 == null)
		{
			OnConditionDelegate val10 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_gatherer" && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState == 3;
			_003C_003Ec._003C_003E9__9_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_fourth_1", "start", "AddSettlementGathererDialog_fourth_2", "{=strTalkSettlementGatherer015}Have msater catched the boars?", (OnConditionDelegate)obj10, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__9_10;
		if (obj11 == null)
		{
			OnConditionDelegate val11 = delegate
			{
				bool result = false;
				if (GameResourcesData.instance.PlayerFood > 9)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__9_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_fourth_2", "AddSettlementGathererDialog_fourth_2", "AddSettlementGathererDialog_fourth_4", "{=strTalkSettlementGatherer016}Yes, we have enough food to feed your people, I think you should bring them to the village soon. And do you need anything else?", (OnConditionDelegate)obj11, (OnConsequenceDelegate)null, 102, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_fourth_3", "AddSettlementGathererDialog_fourth_2", "close_window", "{=strTalkSettlementGatherer017}Not yet.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSettlementGathererDialog_fourth_4", "AddSettlementGathererDialog_fourth_4", "AddSettlementGathererDialog_fourth_5", "{=strTalkSettlementGatherer018a}Now, Ardron can eat some pork, Ahh, master, Ardron means now we have pork to eat. Ardron want to say thank you to master, Ardron told the elder master's deed, Master punished Ardron, did Armstorng done something wrong? Oh, looks like we got everything needed, Ardron will took those supply to the village. And, master, Ardron want master do Ardron a favor. Little Icey looks wrong, can master pay her a visit?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj12 = _003C_003Ec._003C_003E9__9_11;
		if (obj12 == null)
		{
			OnConsequenceDelegate val12 = delegate
			{
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Expected O, but got Unknown
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Expected O, but got Unknown
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				GameResourcesData.instance.PlayerFood -= 10;
				QuestResourceTool.questResourceTool.QuestState = 5;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 1;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
				QuestResourceTool.questResourceTool.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(500);
				TextObject val13 = new TextObject("{=strSikaInformationMessage1101}Quest completed! You get 500 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val13).ToString(), Colors.Green));
				QuestBlueIce.questBlueIce = new QuestBlueIce("SikaSandBoxQuestBlueIce1", null, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestBlueIce.questBlueIce).StartQuest();
				QuestBlueIce.questBlueIce.QuestState = 0;
			};
			_003C_003Ec._003C_003E9__9_11 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddPlayerLine("AddSettlementGathererDialog_fourth_5", "AddSettlementGathererDialog_fourth_5", "close_window", "{=strTalkSettlementGatherer019}I know.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj12, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void stopvoice()
	{
		if (SikaExtensionDataMethod.GlobalSoundEvent != null)
		{
			SikaExtensionDataMethod.GlobalSoundEvent.Stop();
			SikaExtensionDataMethod.GlobalSoundEvent = null;
			SikaExtensionDataMethod.TempTime = null;
		}
	}

	private void AddSlaveGirlDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected O, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected O, but got Unknown
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected O, but got Unknown
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Expected O, but got Unknown
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Expected O, but got Unknown
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Expected O, but got Unknown
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Expected O, but got Unknown
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Expected O, but got Unknown
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Expected O, but got Unknown
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Expected O, but got Unknown
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Expected O, but got Unknown
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected O, but got Unknown
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Expected O, but got Unknown
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Expected O, but got Unknown
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Expected O, but got Unknown
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected O, but got Unknown
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected O, but got Unknown
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Expected O, but got Unknown
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Expected O, but got Unknown
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Expected O, but got Unknown
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Expected O, but got Unknown
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Expected O, but got Unknown
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Expected O, but got Unknown
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Expected O, but got Unknown
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Expected O, but got Unknown
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Expected O, but got Unknown
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Expected O, but got Unknown
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Expected O, but got Unknown
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Expected O, but got Unknown
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Expected O, but got Unknown
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Expected O, but got Unknown
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Expected O, but got Unknown
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Expected O, but got Unknown
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Expected O, but got Unknown
		//IL_0a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Expected O, but got Unknown
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Expected O, but got Unknown
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Expected O, but got Unknown
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Expected O, but got Unknown
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Expected O, but got Unknown
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b95: Expected O, but got Unknown
		//IL_0bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Expected O, but got Unknown
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Expected O, but got Unknown
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Expected O, but got Unknown
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Expected O, but got Unknown
		//IL_0cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbf: Expected O, but got Unknown
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8b: Expected O, but got Unknown
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Expected O, but got Unknown
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4a: Expected O, but got Unknown
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Expected O, but got Unknown
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Expected O, but got Unknown
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Expected O, but got Unknown
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d80: Expected O, but got Unknown
		//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e16: Expected O, but got Unknown
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Expected O, but got Unknown
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e54: Expected O, but got Unknown
		//IL_0ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Expected O, but got Unknown
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__11_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__11_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__11_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1001");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_MainVillage_1", "start", "AddSlaveGirlDialog_MainVillage_2", "{=strTalkSlaveGirl1001}My dear master, sally will be your servant forever.", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_MainVillage_2", "AddSlaveGirlDialog_MainVillage_2", "close_window", "{=strTalkSlaveGirl1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__11_3;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 0;
			_003C_003Ec._003C_003E9__11_3 = val3;
			obj3 = (object)val3;
		}
		object obj4 = _003C_003Ec._003C_003E9__11_4;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1101");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 11f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_4 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_VillageResource_1", "start", "AddSlaveGirlDialog_VillageResource_2", "{=strTalkSlaveGirl1101}Master, you choose a good place for us for sure! Our elder has begun to overseeing the construction of our village, just be patient, my master.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)obj4, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageResource_2", "AddSlaveGirlDialog_VillageResource_2", "AddSlaveGirlDialog_VillageResource_4", "{=strTalkSlaveGirl1102}Glad to see that, and you could use my help.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageResource_3", "AddSlaveGirlDialog_VillageResource_3", "AddSlaveGirlDialog_VillageResource_4", "{=strTalkSlaveGirl1103}Then you should never foget my grace.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__11_7;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1104");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_7 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_VillageResource_4", "AddSlaveGirlDialog_VillageResource_4", "AddSlaveGirlDialog_VillageResource_5", "{=strTalkSlaveGirl1104}Thank you.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageResource_5", "AddSlaveGirlDialog_VillageResource_5", "AddSlaveGirlDialog_VillageResource_6", "{=strTalkSlaveGirl1105}Can I help you? I wish we can finish the construciotn soon.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__11_9;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1106");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 11f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_9 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_VillageResource_6", "AddSlaveGirlDialog_VillageResource_6", "AddSlaveGirlDialog_VillageResource_7", "{=strTalkSlaveGirl1106}Don't worry, we will finish it for you as soon as possible. If you feel uncertain, you can go to the wilds nearby, my people are gathering resource there.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageResource_7", "AddSlaveGirlDialog_VillageResource_7", "close_window", "{=strTalkSlaveGirl1107}Ok, I'll pay them a visit.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			stopvoice();
			CharacterObject val41 = CharacterObject.Find("slave_sally");
			QuestResourceTool.questResourceTool = new QuestResourceTool("QuestResourceTool1", val41.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
			((QuestBase)QuestResourceTool.questResourceTool).StartQuest();
			QuestResourceTool.questResourceTool.QuestState = 0;
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__11_11;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 2;
			_003C_003Ec._003C_003E9__11_11 = val7;
			obj7 = (object)val7;
		}
		object obj8 = _003C_003Ec._003C_003E9__11_12;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1201");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_12 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_VillageSettlement_1", "start", "AddSlaveGirlDialog_VillageSettlement_2", "{=strTalkSlaveGirl1201}Master thank you for the settlement for us.", (OnConditionDelegate)obj7, (OnConsequenceDelegate)obj8, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageSettlement_2", "AddSlaveGirlDialog_VillageSettlement_2", "AddSlaveGirlDialog_VillageSettlement_4", "{=strTalkSlaveGirl1202}You are welcome.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageSettlement_3", "AddSlaveGirlDialog_VillageSettlement_2", "AddSlaveGirlDialog_VillageSettlement_4", "{=strTalkSlaveGirl1203}So, get back to work and be quick.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__11_15;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1204");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 5f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_15 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_VillageSettlement_4", "AddSlaveGirlDialog_VillageSettlement_4", "AddSlaveGirlDialog_VillageSettlement_5", "{=strTalkSlaveGirl1204}Yes, master, are you come to help us?", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageSettlement_5", "AddSlaveGirlDialog_VillageSettlement_5", "AddSlaveGirlDialog_VillageSettlement_6", "{=strTalkSlaveGirl1205}Yes, how can I help?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__11_17;
		if (obj10 == null)
		{
			OnConsequenceDelegate val10 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1206");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 19f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_17 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_VillageSettlement_6", "AddSlaveGirlDialog_VillageSettlement_6", "AddSlaveGirlDialog_VillageSettlement_7", "{=strTalkSlaveGirl1206}Hmmm, let's see, we need hardwoods to bulid houses, but we can't trade in the market because we have the mark of slave, can you help us? you can bring some grains from those grain piles between me and our elder before you go, sorry, but that's all we have for now.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj10, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_VillageSettlement_7", "AddSlaveGirlDialog_VillageSettlement_7", "close_window", "{=strTalkSlaveGirl1207}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 3;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__11_19;
		if (obj11 == null)
		{
			OnConditionDelegate val11 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 8;
			_003C_003Ec._003C_003E9__11_19 = val11;
			obj11 = (object)val11;
		}
		object obj12 = _003C_003Ec._003C_003E9__11_20;
		if (obj12 == null)
		{
			OnConsequenceDelegate val12 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1301");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_20 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_buildSettlmentHome_1", "start", "AddSlaveGirlDialog_buildSettlmentHome_2", "{=strTalkSlaveGirl1301}Master, have you got the hardwoods we need?", (OnConditionDelegate)obj11, (OnConsequenceDelegate)obj12, 120, (OnClickableConditionDelegate)null);
		object obj13 = _003C_003Ec._003C_003E9__11_21;
		if (obj13 == null)
		{
			OnConditionDelegate val13 = delegate
			{
				bool result = false;
				if (MobileParty.MainParty.ItemRoster.GetItemNumber(DefaultItems.HardWood) > 9)
				{
					result = true;
				}
				return result;
			};
			_003C_003Ec._003C_003E9__11_21 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_buildSettlmentHome_2", "AddSlaveGirlDialog_buildSettlmentHome_2", "AddSlaveGirlDialog_buildSettlmentHome_4", "{=strTalkSlaveGirl1302}Here you are, 10 unit of hardwoods, is that enough?", (OnConditionDelegate)obj13, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 102, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_buildSettlmentHome_3", "AddSlaveGirlDialog_buildSettlmentHome_2", "close_window", "{=strTalkSlaveGirl1303}I haven't finished it yet.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj14 = _003C_003Ec._003C_003E9__11_24;
		if (obj14 == null)
		{
			OnConsequenceDelegate val14 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1304");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_24 = val14;
			obj14 = (object)val14;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_buildSettlmentHome_4", "AddSlaveGirlDialog_buildSettlmentHome_4", "AddSlaveGirlDialog_buildSettlmentHome_5", "{=strTalkSlaveGirl1304}Of course, thank you my master.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj14, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_buildSettlmentHome_5", "AddSlaveGirlDialog_buildSettlmentHome_5", "AddSlaveGirlDialog_buildSettlmentHome_6", "{=strTalkSlaveGirl1305}Anything else I can help?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj15 = _003C_003Ec._003C_003E9__11_26;
		if (obj15 == null)
		{
			OnConsequenceDelegate val15 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1306");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 16f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_26 = val15;
			obj15 = (object)val15;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_buildSettlmentHome_6", "AddSlaveGirlDialog_buildSettlmentHome_6", "AddSlaveGirlDialog_buildSettlmentHome_7", "{=strTalkSlaveGirl1306}Yes, my master, we are slave, so we can't trade in towns, I hope you can buy some supply for us in the nearby market. Also, I want to tell you we have finish the construction of your mansion.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj15, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_buildSettlmentHome_7", "AddSlaveGirlDialog_buildSettlmentHome_7", "close_window", "{=strTalkSlaveGirl1307}Okey. I know.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			stopvoice();
			GameSelfSettlementData.instance.PlayerSettlementPlayerHouseLevel = 1;
			TextObject val41 = new TextObject("{=strSikaInformationMessage053}You have your own home. You can enter your home in the Settlement menu; at the same time, the Settlement Construction 'Player Home' project starts. You can upgrade the 'Player Home' in the Settlement Construction menu.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val41).ToString(), Colors.Green));
			ItemRosterElement val42 = default(ItemRosterElement);
			((ItemRosterElement)(ref val42))._002Ector(DefaultItems.HardWood, 10, (ItemModifier)null);
			MobileParty.MainParty.ItemRoster.Remove(val42);
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 9;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj16 = _003C_003Ec._003C_003E9__11_28;
		if (obj16 == null)
		{
			OnConditionDelegate val16 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestSaveSlaves.sikaQuestSaveSlaves == null;
			_003C_003Ec._003C_003E9__11_28 = val16;
			obj16 = (object)val16;
		}
		object obj17 = _003C_003Ec._003C_003E9__11_29;
		if (obj17 == null)
		{
			OnConsequenceDelegate val17 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1401");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 7f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_29 = val17;
			obj17 = (object)val17;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_1", "start", "AddSaveSlavesDialog_start_1", "{=strTalkSlaveGirl1401}Thank you for saving me, I am your servant, what is your order?", (OnConditionDelegate)obj16, (OnConsequenceDelegate)obj17, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_2", "AddSaveSlavesDialog_start_1", "AddSaveSlavesDialog_start_2", "{=strTalkSlaveGirl1402}I am no slave master, don't call me master.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj18 = _003C_003Ec._003C_003E9__11_31;
		if (obj18 == null)
		{
			OnConsequenceDelegate val18 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1403");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_31 = val18;
			obj18 = (object)val18;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_3", "AddSaveSlavesDialog_start_2", "AddSaveSlavesDialog_start_3", "{=strTalkSlaveGirl1403}You saved me, and you will be my master (one of your solider tell you prisoner like her will be marked with the 'mark of slave' on their hands, that means they are slave for life.) ", (OnConditionDelegate)null, (OnConsequenceDelegate)obj18, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_4", "AddSaveSlavesDialog_start_3", "AddSaveSlavesDialog_start_4", "{=strTalkSlaveGirl1404}Do you have such mark ? ", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj19 = _003C_003Ec._003C_003E9__11_33;
		if (obj19 == null)
		{
			OnConsequenceDelegate val19 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1405");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 2f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_33 = val19;
			obj19 = (object)val19;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_5", "AddSaveSlavesDialog_start_4", "AddSaveSlavesDialog_start_5", "{=strTalkSlaveGirl1405}Yes, my master.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj19, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_7", "AddSaveSlavesDialog_start_5", "AddSaveSlavesDialog_start_7", "{=strTalkSlaveGirl1406}Forget about that 'mark', I set you free in the name of your master.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_8", "AddSaveSlavesDialog_start_5", "AddSaveSlavesDialog_start_7", "{=strTalkSlaveGirl1407}Is that mark so powerful?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj20 = _003C_003Ec._003C_003E9__11_36;
		if (obj20 == null)
		{
			OnConsequenceDelegate val20 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1408");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 7f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_36 = val20;
			obj20 = (object)val20;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_9", "AddSaveSlavesDialog_start_7", "AddSaveSlavesDialog_start_8", "{=strTalkSlaveGirl1408}I am afraid you don't know the slavers at all.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj20, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_10", "AddSaveSlavesDialog_start_8", "AddSaveSlavesDialog_start_9", "{=strTalkSlaveGirl1409}Well. What kind of force are they?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj21 = _003C_003Ec._003C_003E9__11_38;
		if (obj21 == null)
		{
			OnConsequenceDelegate val21 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1410");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 17f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_38 = val21;
			obj21 = (object)val21;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_11", "AddSaveSlavesDialog_start_9", "AddSaveSlavesDialog_start_10", "{=strTalkSlaveGirl1410}Those bastard, they are a group of slave trader, they trade slaves all across the land, even the great kingdoms don't want to enrage them, I guess you are not born in this continent, or you will know them.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj21, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_12", "AddSaveSlavesDialog_start_10", "AddSaveSlavesDialog_start_11", "{=strTalkSlaveGirl1411}So, you are still a slave even if I saved you from those slavers?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj22 = _003C_003Ec._003C_003E9__11_40;
		if (obj22 == null)
		{
			OnConsequenceDelegate val22 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1412");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 23f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_40 = val22;
			obj22 = (object)val22;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_13", "AddSaveSlavesDialog_start_11", "AddSaveSlavesDialog_start_12", "{=strTalkSlaveGirl1412}Yes, I got the mark of slave on my hand and neck, that means I am a slave for life, and I must serve a master, or the slavers will hunt me down and sell me to a new master.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj22, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_14", "AddSaveSlavesDialog_start_12", "AddSaveSlavesDialog_start_13", "{=strTalkSlaveGirl1413}No other solution?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj23 = _003C_003Ec._003C_003E9__11_42;
		if (obj23 == null)
		{
			OnConsequenceDelegate val23 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1414");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 5f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_42 = val23;
			obj23 = (object)val23;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_15", "AddSaveSlavesDialog_start_13", "AddSaveSlavesDialog_start_14", "{=strTalkSlaveGirl1414}Yes, we have an option, destory the slavers! (You can feel the anger in her eyes)", (OnConditionDelegate)null, (OnConsequenceDelegate)obj23, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_16", "AddSaveSlavesDialog_start_14", "AddSaveSlavesDialog_start_15", "{=strTalkSlaveGirl1415}So, what's you story? why you become their slave?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj24 = _003C_003Ec._003C_003E9__11_44;
		if (obj24 == null)
		{
			OnConsequenceDelegate val24 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1416");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 15f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_44 = val24;
			obj24 = (object)val24;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_17", "AddSaveSlavesDialog_start_15", "AddSaveSlavesDialog_start_16", "{=strTalkSlaveGirl1416}They attacked our village, take us as slaves. My mother, father, grandfather and grandmother, All killed in the raid.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj24, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_18", "AddSaveSlavesDialog_start_16", "AddSaveSlavesDialog_start_17", "{=strTalkSlaveGirl1417}You can follow my party.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_19", "AddSaveSlavesDialog_start_16", "AddSaveSlavesDialog_start_17", "{=strTalkSlaveGirl1418}I think you should find a new master.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj25 = _003C_003Ec._003C_003E9__11_47;
		if (obj25 == null)
		{
			OnConsequenceDelegate val25 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1419");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 17f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_47 = val25;
			obj25 = (object)val25;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_20", "AddSaveSlavesDialog_start_17", "AddSaveSlavesDialog_start_18", "{=strTalkSlaveGirl1419}You already make slavers your enemy, they won't let you go. My people, they are still hold by the slavers, but they know how to destory the slavers. If you save my people, we will be your servant.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj25, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_21", "AddSaveSlavesDialog_start_18", "AddSaveSlavesDialog_start_19", "{=strTalkSlaveGirl1420}Where are they, I'll try.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_22", "AddSaveSlavesDialog_start_18", "AddSaveSlavesDialog_start_19", "{=strTalkSlaveGirl1421}Wish your people won't let me down.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj26 = _003C_003Ec._003C_003E9__11_50;
		if (obj26 == null)
		{
			OnConsequenceDelegate val26 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1422");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_50 = val26;
			obj26 = (object)val26;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_start_23", "AddSaveSlavesDialog_start_19", "AddSaveSlavesDialog_start_20", "{=strTalkSlaveGirl1422}They are hold as prisoner in the slaver outpost nearby, If you are ready, I can lead the way.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj26, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_start_24", "AddSaveSlavesDialog_start_20", "close_window", "{=strTalkSlaveGirl1423}Let's go.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			stopvoice();
			CharacterObject val41 = CharacterObject.Find("slave_sally");
			Settlement randomElement = Extensions.GetRandomElement<Settlement>((IReadOnlyList<Settlement>)((IEnumerable<Settlement>)Settlement.All).Where((Settlement x) => x != null && ((MBObjectBase)x).StringId == "town_EW6").ToList());
			SikaQuestSaveSlaves.sikaQuestSaveSlaves = new SikaQuestSaveSlaves("SikaSaveSlavesQuestFirst1", val41.HeroObject, CampaignTime.YearsFromNow(100f), 2000, randomElement);
			((QuestBase)SikaQuestSaveSlaves.sikaQuestSaveSlaves).StartQuest();
			SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 0;
			CharacterObject val42 = CharacterObject.Find("story_caravan_master");
			SikaQuestSecretLetter.sikaQuestSecretLetter = new SikaQuestSecretLetter("SikaSaveSlavesSecretLetter1", val42.HeroObject, CampaignTime.YearsFromNow(100f), 2000, randomElement);
			((QuestBase)SikaQuestSecretLetter.sikaQuestSecretLetter).StartQuest();
			SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState = 0;
			Settlement questSettlement = SettlementHelper.FindNearestSettlementToPoint(QuestMainBehaviour.playerBeginPosition, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
			SikaQuestSecretLetter.sikaQuestSecretLetter.QuestSettlement = questSettlement;
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj27 = _003C_003Ec._003C_003E9__11_52;
		if (obj27 == null)
		{
			OnConditionDelegate val27 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 1;
			_003C_003Ec._003C_003E9__11_52 = val27;
			obj27 = (object)val27;
		}
		object obj28 = _003C_003Ec._003C_003E9__11_53;
		if (obj28 == null)
		{
			OnConsequenceDelegate val28 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1501");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_53 = val28;
			obj28 = (object)val28;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_second_1", "start", "AddSaveSlavesDialog_second_2", "{=strTalkSlaveGirl1501}Thank you for saving my people, master.", (OnConditionDelegate)obj27, (OnConsequenceDelegate)obj28, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_second_2", "AddSaveSlavesDialog_second_2", "AddSaveSlavesDialog_second_3", "{=strTalkSlaveGirl1502}I told you no need to call me master, I have saved your people, so what shall we do next? we got some many slavers to fight.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj29 = _003C_003Ec._003C_003E9__11_55;
		if (obj29 == null)
		{
			OnConsequenceDelegate val29 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1503");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 15f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
			};
			_003C_003Ec._003C_003E9__11_55 = val29;
			obj29 = (object)val29;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_second_3", "AddSaveSlavesDialog_second_3", "AddSaveSlavesDialog_second_4", "{=strTalkSlaveGirl1503}Don't worry my master, the slavers destoryed my people's home. Master is our only hope, we will help you, I promise. Our elder know how to deal with the slavers.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj29, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_second_4", "AddSaveSlavesDialog_second_4", "AddSaveSlavesDialog_second_5", "{=strTalkSlaveGirl1504}Where is the your elder?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj30 = _003C_003Ec._003C_003E9__11_57;
		if (obj30 == null)
		{
			OnConsequenceDelegate val30 = delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1505");
				MapScene val41 = new MapScene();
				val41 = (MapScene)Campaign.Current.MapSceneWrapper;
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, val41.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(MobileParty.MainParty.GetPosition());
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 2;
			};
			_003C_003Ec._003C_003E9__11_57 = val30;
			obj30 = (object)val30;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_second_5", "AddSaveSlavesDialog_second_5", "AddSaveSlavesDialog_second_6", "{=strTalkSlaveGirl1505}I'll tell him come here, wait a minute.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj30, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_second_6", "AddSaveSlavesDialog_second_6", "close_window", "{=strTalkSlaveGirl1506}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj31 = _003C_003Ec._003C_003E9__11_59;
		if (obj31 == null)
		{
			OnConditionDelegate val31 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 14;
			_003C_003Ec._003C_003E9__11_59 = val31;
			obj31 = (object)val31;
		}
		object obj32 = _003C_003Ec._003C_003E9__11_60;
		if (obj32 == null)
		{
			OnConsequenceDelegate val32 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1601");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 3f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_60 = val32;
			obj32 = (object)val32;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_pet_1", "start", "AddSaveSlavesDialog_pet_2", "{=strTalkSlaveGirl1601}Welcome back, master.", (OnConditionDelegate)obj31, (OnConsequenceDelegate)obj32, 210, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_pet_2", "AddSaveSlavesDialog_pet_2", "AddSaveSlavesDialog_pet_3", "{=strTalkSlaveGirl1602}Anything I can do for you? do you have enough supply now?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj33 = _003C_003Ec._003C_003E9__11_62;
		if (obj33 == null)
		{
			OnConsequenceDelegate val33 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1603");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 13f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_62 = val33;
			obj33 = (object)val33;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_pet_3", "AddSaveSlavesDialog_pet_3", "AddSaveSlavesDialog_pet_4", "{=strTalkSlaveGirl1603}Yes, we now have enough supply. Also, a man who claim he is a member of the knights of sika offered his help, he give us two Spiritual beasts.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj33, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_pet_4", "AddSaveSlavesDialog_pet_4", "AddSaveSlavesDialog_pet_5", "{=strTalkSlaveGirl1604}Spiritual beasts?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj34 = _003C_003Ec._003C_003E9__11_64;
		if (obj34 == null)
		{
			OnConsequenceDelegate val34 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1605");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 16f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_64 = val34;
			obj34 = (object)val34;
		}
		campaignGameStarter.AddDialogLine("AddSaveSlavesDialog_pet_5", "AddSaveSlavesDialog_pet_5", "AddSaveSlavesDialog_pet_6", "{=strTalkSlaveGirl1605}Yes, master, those creatures was breed by the knights of sika, they can help you party in the battle, the knight bring us a spiritual cat and spiritual dog, you can choose one.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj34, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSaveSlavesDialog_pet_6", "AddSaveSlavesDialog_pet_6", "close_window", "{=strTalkSlaveGirl1606}Okey, let me see.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected O, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected O, but got Unknown
			stopvoice();
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 15;
			TextObject val41 = new TextObject("{=strQuestWindow028}Spiritual Beasts", (Dictionary<string, object>)null);
			TextObject val42 = new TextObject("{=strQuestWindow029}The knights of sika send you two spiritual beasts, It's said those beast can provide benefits for your party. You can choose one from spiritual dog and spiritual cat. Remember, The choice cannot be changed:", (Dictionary<string, object>)null);
			TextObject val43 = new TextObject("{=strQuestWindow030}Choose Spiritual Dog", (Dictionary<string, object>)null);
			TextObject val44 = new TextObject("{=strQuestWindow031}Choose Spiritual Cat", (Dictionary<string, object>)null);
			InquiryData val45 = new InquiryData(((object)val41).ToString(), ((object)val42).ToString(), true, true, ((object)val43).ToString(), ((object)val44).ToString(), (Action)petChooseDog, (Action)petChooseCat, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val45, true, false);
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj35 = _003C_003Ec._003C_003E9__11_66;
		if (obj35 == null)
		{
			OnConditionDelegate val35 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "slave_sally" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 1;
			_003C_003Ec._003C_003E9__11_66 = val35;
			obj35 = (object)val35;
		}
		object obj36 = _003C_003Ec._003C_003E9__11_67;
		if (obj36 == null)
		{
			OnConsequenceDelegate val36 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1701");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 4f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_67 = val36;
			obj36 = (object)val36;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_BlueIce_1", "start", "AddSlaveGirlDialog_BlueIce_2", "{=strTalkSlaveGirl1701}Master, something I can help?", (OnConditionDelegate)obj35, (OnConsequenceDelegate)obj36, 130, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_BlueIce_2", "AddSlaveGirlDialog_BlueIce_2", "AddSlaveGirlDialog_BlueIce_3", "{=strTalkSlaveGirl1702}Can you tell me what's wrong with Icey? Ardron asked me to look after her, but she just tell me she doesn't want to talk with anyone.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj37 = _003C_003Ec._003C_003E9__11_69;
		if (obj37 == null)
		{
			OnConsequenceDelegate val37 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1703");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 27f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_69 = val37;
			obj37 = (object)val37;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_BlueIce_3", "AddSlaveGirlDialog_BlueIce_3", "AddSlaveGirlDialog_BlueIce_4", "{=strTalkSlaveGirl1703}That armstong, how dare is he, ask master to do such thing, I think our elder will punish him again. Master… you saved us from the slavers, but Icey… poor Icey, her parents and her brothers, they return to the arms of the gods. in front of her eyes, in the day the slavers attacked our village, I think that makes her sunk in the sea of sadness, but after we settled her, she looks better.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj37, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_BlueIce_4", "AddSlaveGirlDialog_BlueIce_4", "AddSlaveGirlDialog_BlueIce_6", "{=strTalkSlaveGirl1704}I understand, tell the elder don't punish him, I just want to help you.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_BlueIce_5", "AddSlaveGirlDialog_BlueIce_4", "AddSlaveGirlDialog_BlueIce_7", "{=strTalkSlaveGirl1705}I know it, and I am your master, tell Ardron don't bother me with such matter again.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj38 = _003C_003Ec._003C_003E9__11_72;
		if (obj38 == null)
		{
			OnConsequenceDelegate val38 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1706");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_72 = val38;
			obj38 = (object)val38;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_BlueIce_6", "AddSlaveGirlDialog_BlueIce_6", "AddSlaveGirlDialog_BlueIce_8", "{=strTalkSlaveGirl1706}Yes, my master, as our elder say, you have a heart of gold.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj38, 120, (OnClickableConditionDelegate)null);
		object obj39 = _003C_003Ec._003C_003E9__11_73;
		if (obj39 == null)
		{
			OnConsequenceDelegate val39 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1707");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 6f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_73 = val39;
			obj39 = (object)val39;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_BlueIce_7", "AddSlaveGirlDialog_BlueIce_7", "AddSlaveGirlDialog_BlueIce_8", "{=strTalkSlaveGirl1707}Sorry, master. We won't bother you with such matter.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj39, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_BlueIce_8", "AddSlaveGirlDialog_BlueIce_8", "AddSlaveGirlDialog_BlueIce_9", "{=strTalkSlaveGirl1708}Do you think we can help her?", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj40 = _003C_003Ec._003C_003E9__11_75;
		if (obj40 == null)
		{
			OnConsequenceDelegate val40 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int eventIdFromString = SoundEvent.GetEventIdFromString("sika_talk_slavegirl_1709");
				SikaExtensionDataMethod.GlobalSoundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
				SikaExtensionDataMethod.TempTime = new Timer(MBCommon.GetApplicationTime(), 37f, true);
				SikaExtensionDataMethod.GlobalSoundEvent.PlayInPosition(Agent.Main.Position);
			};
			_003C_003Ec._003C_003E9__11_75 = val40;
			obj40 = (object)val40;
		}
		campaignGameStarter.AddDialogLine("AddSlaveGirlDialog_BlueIce_9", "AddSlaveGirlDialog_BlueIce_9", "AddSlaveGirlDialog_BlueIce_10", "{=strTalkSlaveGirl1709}Sorry, I don't know, but I think you can ask Navi, the bravest boy of the village, he is younger than Icey, and his parents returned to the gods too. He succeed his father's position as our oracle, other children say he possess the ability as an oracle, but he refuse to show it to others. His father failed to foreseen the attack of the slavers, so nobody believes the oracle after that. But I think he can help Icey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj40, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveGirlDialog_BlueIce_10", "AddSlaveGirlDialog_BlueIce_10", "close_window", "{=strTalkSlaveGirl1710}Okey, I'll ask him.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			stopvoice();
			QuestBlueIce.questBlueIce.QuestState = 2;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
		}, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaLeaderDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected O, but got Unknown
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected O, but got Unknown
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Expected O, but got Unknown
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Expected O, but got Unknown
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Expected O, but got Unknown
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Expected O, but got Unknown
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Expected O, but got Unknown
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Expected O, but got Unknown
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a45: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__12_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__12_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_MainVillage_1", "start", "AddSikaLeaderDialog_MainVillage_2", "{=strTalkSikaLeader044}Master, anything I can help?", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_MainVillage_2", "AddSikaLeaderDialog_MainVillage_2", "close_window", "{=strTalkSikaLeader045}Nothing.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__12_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement != null && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 1;
			_003C_003Ec._003C_003E9__12_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_PlayerSettlement_1", "start", "AddSikaLeaderDialog_PlayerSettlement_2", "{=strTalkSikaLeader025}My dear master, I, Monnai, want to say 'thanks' to you in the name of the sikans, and we swear we will be your servant, forever.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_PlayerSettlement_2", "AddSikaLeaderDialog_PlayerSettlement_2", "AddSikaLeaderDialog_PlayerSettlement_3", "{=strTalkSikaLeader026}I still don't want you be my slave, I hope I can free you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_PlayerSettlement_3", "AddSikaLeaderDialog_PlayerSettlement_2", "AddSikaLeaderDialog_PlayerSettlement_4", "{=strTalkSikaLeader027}Then so be it, I will be your new master, and you must stay loyal to me, forever.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_PlayerSettlement_4", "AddSikaLeaderDialog_PlayerSettlement_3", "AddSikaLeaderDialog_PlayerSettlement_5", "{=strTalkSikaLeader028}It's our honor to be your slave, some of us may choose to leave, but the rest will serve you till their very end. With the mark of slave on our flesh, we don't have any choice, we must be someone's slave unless someone can destory the slavers once and for all. And you are a good master.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_PlayerSettlement_5", "AddSikaLeaderDialog_PlayerSettlement_4", "AddSikaLeaderDialog_PlayerSettlement_5", "{=strTalkSikaLeader029}Yes, master, some of us may choose to leave, but the rest will serve you till their very end.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_PlayerSettlement_6", "AddSikaLeaderDialog_PlayerSettlement_5", "AddSikaLeaderDialog_PlayerSettlement_6", "{=strTalkSikaLeader030}Understood, now we have a base of operation, so what's next? how can we fight the slavers?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_PlayerSettlement_7", "AddSikaLeaderDialog_PlayerSettlement_6", "AddSikaLeaderDialog_PlayerSettlement_7", "{=strTalkSikaLeader031}Master, we don't have any chance to defeat the slavers if we don't expand our influence and power.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_PlayerSettlement_8", "AddSikaLeaderDialog_PlayerSettlement_7", "AddSikaLeaderDialog_PlayerSettlement_8", "{=strTalkSikaLeader032}So, what should I do?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_PlayerSettlement_9", "AddSikaLeaderDialog_PlayerSettlement_8", "AddSikaLeaderDialog_PlayerSettlement_9", "{=strTalkSikaLeader033}We, the sikan, are protected by numerous factions in the continent since the ancient times. If no one come to protect us this time, then… maybe fall is our unavoidable fate. For now, I suggest we should contact the knights of sika, they can protect us… for now.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_PlayerSettlement_10", "AddSikaLeaderDialog_PlayerSettlement_9", "AddSikaLeaderDialog_PlayerSettlement_10", "{=strTalkSikaLeader034}Where shall I go to find them? ah, yes, I have a letter from them. (you show Monnai the letter from the knights of sika.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_PlayerSettlement_11", "AddSikaLeaderDialog_PlayerSettlement_10", "AddSikaLeaderDialog_PlayerSettlement_11", "{=strTalkSikaLeader035}A letter from the knights of sika? This will surely make things easier, you can find their messager in the nearby tavern. Just told them you are representing Sikans. We will continue the construction while you are searching The knights of sika. You can ask Sally to see what you can do if you want to help the construction work, master.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__12_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				CharacterObject val16 = CharacterObject.Find("story_sika_leader");
				QuestMeetSikaKnight.questMeetSikaKnight = new QuestMeetSikaKnight("QuestMeetSikaKnight1", val16.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestMeetSikaKnight.questMeetSikaKnight).StartQuest();
				QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 0;
				Settlement questSettlement = SettlementHelper.FindNearestSettlementToPoint(SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, (Func<Settlement, bool>)((Settlement x) => x != null && x.IsActive && x.IsVisible && x.IsTown));
				QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement = questSettlement;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 2;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
			};
			_003C_003Ec._003C_003E9__12_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_PlayerSettlement_12", "AddSikaLeaderDialog_PlayerSettlement_11", "close_window", "{=strTalkSikaLeader036}Understood.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__12_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 2;
			_003C_003Ec._003C_003E9__12_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_start_1", "start", "AddSikaLeaderDialog_start_2", "{=strTalkSikaLeader001}Dear master, Sally has told us your deeds, I, in the name of all the sikans, would like to express our thanks to you.", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_start_2", "AddSikaLeaderDialog_start_2", "AddSikaLeaderDialog_start_3", "{=strTalkSikaLeader002}Of course, destory the slavers and save the slaves like you is my goal.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_start_2", "AddSikaLeaderDialog_start_2", "AddSikaLeaderDialog_start_3", "{=strTalkSikaLeader003}You are welcome, I just do what I must.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_start_2", "AddSikaLeaderDialog_start_2", "AddSikaLeaderDialog_start_3", "{=strTalkSikaLeader004}Ha, I guess without me you will be slave for life!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_start_3", "AddSikaLeaderDialog_start_3", "AddSikaLeaderDialog_start_4", "{=strTalkSikaLeader005}Your purpose and attitude doesn't matter, the important thing is you have done a deed no one dare to do. And we, the sikan, will serve you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_start_4", "AddSikaLeaderDialog_start_4", "AddSikaLeaderDialog_start_5", "{=strTalkSikaLeader006}Sally, what's your plan against the slavers?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__12_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 3;
			};
			_003C_003Ec._003C_003E9__12_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_start_5", "AddSikaLeaderDialog_start_5", "close_window", "{=strTalkSikaLeader007}The slavers are powerful, but, I'm sure we have a way to destory them.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__12_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 5;
			_003C_003Ec._003C_003E9__12_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_second_1", "start", "AddSikaLeaderDialog_second_2", "{=strTalkSikaLeader008}So, at last we can't escape our fate, I'm sorry master, I shouldn't get you involved…", (OnConditionDelegate)obj6, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_2", "AddSikaLeaderDialog_second_2", "AddSikaLeaderDialog_second_3", "{=strTalkSikaLeader009}No, I will try to save you either if I have a second chance. The only difference is I will get well prepared.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_3", "AddSikaLeaderDialog_second_2", "AddSikaLeaderDialog_second_3", "{=strTalkSikaLeader010}I shouldn't come to save you if I can foresee the situation, threre's no hope.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_second_4", "AddSikaLeaderDialog_second_3", "AddSikaLeaderDialog_second_5", "{=strTalkSikaLeader011}Master, I think you can try to escape with sally, she will be honored if she can protect master from some arrows, then master will have a better chance to survive, If you managed to escape with sally alive, then the sikans will live on.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_5", "AddSikaLeaderDialog_second_5", "AddSikaLeaderDialog_second_6", "{=strTalkSikaLeader012}I hope so, but we are surrounded and outnumbered, I'm afraid I can't make it in such circumstances.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_6", "AddSikaLeaderDialog_second_5", "AddSikaLeaderDialog_second_6", "{=strTalkSikaLeader013}I won't escape, because I choose to fight, then I will fight to the very last moment.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_7", "AddSikaLeaderDialog_second_5", "AddSikaLeaderDialog_second_6", "{=strTalkSikaLeader014}I can't left you to dead, maybe there's still hope!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_8", "AddSikaLeaderDialog_second_5", "AddSikaLeaderDialog_second_6", "{=strTalkSikaLeader015}No, I will esacpe myself, goodluck!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_second_9", "AddSikaLeaderDialog_second_5", "AddSikaLeaderDialog_second_6", "{=strTalkSikaLeader016}Ok, I will escape with sally, and I will be back soon.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__12_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 6;
			};
			_003C_003Ec._003C_003E9__12_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_second_10", "AddSikaLeaderDialog_second_6", "close_window", "{=strTalkSikaLeader017}(As soon as you decide, you saw Sally and some of the captives looking up at the hillside in the distance, the ground is shaking, Sally looked back at you and said: Something seems to be coming from over there!)", (OnConditionDelegate)null, (OnConsequenceDelegate)obj7, 101, (OnClickableConditionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__12_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 7;
			_003C_003Ec._003C_003E9__12_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_third_1", "start", "AddSikaLeaderDialog_third_2", "{=strTalkSikaLeader018}My dear master, we, the sikan thank you for saving us. Without you we will surely face a gloom fate. We, the sikans, will be your servant forever.", (OnConditionDelegate)obj8, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_third_2", "AddSikaLeaderDialog_third_2", "AddSikaLeaderDialog_third_3", "{=strTalkSikaLeader019}No, without those knights of sika, I'm sure no one can survive this day.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_third_3", "AddSikaLeaderDialog_third_3", "AddSikaLeaderDialog_third_4", "{=strTalkSikaLeader020}Sure, but without you, we will never have a chance to be saved by the knights. I must say we will never forgot your deed and goodness.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_third_4", "AddSikaLeaderDialog_third_4", "AddSikaLeaderDialog_third_5", "{=strTalkSikaLeader021}No, I don't want to enslave you forever, and you took an arrow because of me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_third_5", "AddSikaLeaderDialog_third_5", "AddSikaLeaderDialog_third_6", "{=strTalkSikaLeader022}No, I'm glade to get hurt if that means master can be safer. I'm an old man, I guess that can be my last bit of value. Now, master, you know who are the Slavers, and the sikans are counting on you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_third_6", "AddSikaLeaderDialog_third_6", "AddSikaLeaderDialog_third_7", "{=strTalkSikaLeader023}But how can I fight these Slavers? We are too weak.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__12_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 8;
			};
			_003C_003Ec._003C_003E9__12_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_third_7", "AddSikaLeaderDialog_third_7", "close_window", "{=strTalkSikaLeader024}Don't worry master, I got a plan and we won't fail you. we must leave and find a suitable place to build a base for you. The sikans are the first race of the continet, there are still many factions in the continet will protect us. If we eastablish a base, those factions will surely offer their help, and the Slavers will think twice before launching attack. Now, we must hurry, this is not the place to talk. We can discuss it later.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, 101, (OnClickableConditionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__12_9;
		if (obj10 == null)
		{
			OnConditionDelegate val10 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 13;
			_003C_003Ec._003C_003E9__12_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_blueice_1", "start", "AddSikaLeaderDialog_blueice_2", "{=strTalkSikaLeader037}My dear master, how can I help?", (OnConditionDelegate)obj10, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_blueice_2", "AddSikaLeaderDialog_blueice_2", "AddSikaLeaderDialog_blueice_3", "{=strTalkSikaLeader038}Yes, tell me about that ritual, I mean, can you explain Navi's power?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_blueice_3", "AddSikaLeaderDialog_blueice_3", "AddSikaLeaderDialog_blueice_4", "{=strTalkSikaLeader039}Yes, this is the power of the sikan oracles, through the right ritual, they can call on the power of the mother god.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_blueice_4", "AddSikaLeaderDialog_blueice_4", "AddSikaLeaderDialog_blueice_5", "{=strTalkSikaLeader040}You mean that 'Ryenus'? the name Navi called on the ritual?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_blueice_5", "AddSikaLeaderDialog_blueice_5", "AddSikaLeaderDialog_blueice_6", "{=strTalkSikaLeader041}Yes, master, but please don't call her name directly. This is our taoo. The mother god haven't respond to our ritual for a long time, this is truly a miracle, please, keep what just happened a secret. If others know it, I'm afraid other factions will do harm to us.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_blueice_6", "AddSikaLeaderDialog_blueice_6", "AddSikaLeaderDialog_blueice_7", "{=strTalkSikaLeader042}Understand.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__12_10;
		if (obj11 == null)
		{
			OnConsequenceDelegate val11 = delegate
			{
				QuestBlueIce.questBlueIce.QuestState = 14;
				QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
			};
			_003C_003Ec._003C_003E9__12_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_blueice_7", "AddSikaLeaderDialog_blueice_7", "close_window", "{=strTalkSikaLeader043}The mother god have no malicious will to master, or she won't manifest her power. And thank you for helping Icey, looks like you truly improved her condition. She told me she want to thanky you, master, you can pay her a visit.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj11, 101, (OnClickableConditionDelegate)null);
		object obj12 = _003C_003Ec._003C_003E9__12_11;
		if (obj12 == null)
		{
			OnConditionDelegate val12 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 6;
			_003C_003Ec._003C_003E9__12_11 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_1", "start", "AddSikaLeaderDialog_luolin_2", "{=strTalkSikaLeader1001}Dear master, you are back. Patriarch Lorin has told me the current situation. With Xiang Chuba to protect the village, you can find other power to resist the slaver group with us.", (OnConditionDelegate)obj12, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_2", "AddSikaLeaderDialog_luolin_2", "AddSikaLeaderDialog_luolin_3", "{=strTalkSikaLeader1002}Well, I heard that Sika and Cagie have a long history? Can they protect the village?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_3", "AddSikaLeaderDialog_luolin_3", "AddSikaLeaderDialog_luolin_4", "{=strTalkSikaLeader1003}Master, please rest assured that the Cagie people, like us, may not have much shelter in the mainland except you my master. They will protect this village to the death. We have started training, and this time we will fight to protect our homeland.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_4", "AddSikaLeaderDialog_luolin_4", "AddSikaLeaderDialog_luolin_5", "{=strTalkSikaLeader1004}Well, I'm relieved that you said so. So did you know them very early?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_5", "AddSikaLeaderDialog_luolin_5", "AddSikaLeaderDialog_luolin_6", "{=strTalkSikaLeader1005}We have never seen them, but the Cagie have been in contact with us for a long time. In our historical records, it is said that there was once a generation of leaders of the Cagie nationality and our Sika nationality, who became very close friends. Since then, they have been one of the few forces on the mainland that have not been hostile to our Sika nationality.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_6", "AddSikaLeaderDialog_luolin_6", "AddSikaLeaderDialog_luolin_7", "{=strTalkSikaLeader1006}So what happened then?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_7", "AddSikaLeaderDialog_luolin_7", "AddSikaLeaderDialog_luolin_8", "{=strTalkSikaLeader1007}Later, our Sika nationality gradually declined and lost contact with the Cagie nationality. But unlike us, they always guarded their land until the emergence of the slaver group.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_8", "AddSikaLeaderDialog_luolin_8", "AddSikaLeaderDialog_luolin_9", "{=strTalkSikaLeader1008}Did the slaver group destroy them? What happened?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_9", "AddSikaLeaderDialog_luolin_9", "AddSikaLeaderDialog_luolin_10", "{=strTalkSikaLeader1009}It is said on the mainland that about 100 years ago, the king of the Cagie nationality married a slave, which caused the siege of the slaver group. Finally, the forces of the Cagie nationality were annihilated by the slaver group. Since then, few people on the mainland know about them.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_10", "AddSikaLeaderDialog_luolin_10", "AddSikaLeaderDialog_luolin_11", "{=strTalkSikaLeader1010}So Lorin, who are they?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_11", "AddSikaLeaderDialog_luolin_11", "AddSikaLeaderDialog_luolin_12", "{=strTalkSikaLeader1011}They are descendants of the remaining Cagie people who fled after the attack, because there are few remaining people, few people know, and there is no news on the mainland. Until about a few years ago, we got the news that the territory of the Cagie nationality was attacked by the slave group again. This time, it is said that only a few people survived.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_12", "AddSikaLeaderDialog_luolin_12", "AddSikaLeaderDialog_luolin_13", "{=strTalkSikaLeader1012}The slaver group attacked them again. What's the reason this time? Isn't the slave who married to the king already dead for a long time?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_13", "AddSikaLeaderDialog_luolin_13", "AddSikaLeaderDialog_luolin_14", "{=strTalkSikaLeader1013}The attack was too small, and no one explained the specific reason. I asked Lorin, and he said he didn't know why. The specific reason might have to ask the slaver group, but the Sika knight was also interested in them, so I didn't know why.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_14", "AddSikaLeaderDialog_luolin_14", "AddSikaLeaderDialog_luolin_15", "{=strTalkSikaLeader1014}Thank you, I know.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_luolin_15", "AddSikaLeaderDialog_luolin_15", "AddSikaLeaderDialog_luolin_16", "{=strTalkSikaLeader1015}Thank you master for saving them, otherwise I'm afraid there will be no Cagie people on this continent. Please believe them, their hatred for the slaver group is only heavier than ours.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj13 = _003C_003Ec._003C_003E9__12_12;
		if (obj13 == null)
		{
			OnConsequenceDelegate val13 = delegate
			{
				QuestWiseSage.questWiseSage.QuestState = 7;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
				QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 3;
				QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__12_12 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_luolin_16", "AddSikaLeaderDialog_luolin_16", "close_window", "{=strTalkSikaLeader1016}I see.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj13, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj14 = _003C_003Ec._003C_003E9__12_13;
		if (obj14 == null)
		{
			OnConditionDelegate val14 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_leader" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 1;
			_003C_003Ec._003C_003E9__12_13 = val14;
			obj14 = (object)val14;
		}
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_beforewitch_1", "start", "AddSikaLeaderDialog_beforewitch_2", "{=strTalkSikaLeader1101}Dear master, are you ready to go?", (OnConditionDelegate)obj14, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_beforewitch_2", "AddSikaLeaderDialog_beforewitch_2", "AddSikaLeaderDialog_beforewitch_3", "{=strTalkSikaLeader1102}Yes, I heard from Lorin that you have something else to tell me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_beforewitch_3", "AddSikaLeaderDialog_beforewitch_3", "AddSikaLeaderDialog_beforewitch_4", "{=strTalkSikaLeader1103}Yes, Lorin should have told master that when traveling on the mainland, you must not disclose your identity, the gratitude and resentment with the slaver group, and everything about the Sika and Cagie nationalities.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_beforewitch_4", "AddSikaLeaderDialog_beforewitch_4", "AddSikaLeaderDialog_beforewitch_5", "{=strTalkSikaLeader1104}I understand.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaLeaderDialog_beforewitch_5", "AddSikaLeaderDialog_beforewitch_5", "AddSikaLeaderDialog_beforewitch_6", "{=strTalkSikaLeader1105}In addition, when master you go to visit those major forces, you can go to the forest northeast of Terdas to find a witch. It is said that she has the ability to predict the future, and she may be able to help us.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj15 = _003C_003Ec._003C_003E9__12_14;
		if (obj15 == null)
		{
			OnConsequenceDelegate val15 = delegate
			{
				QuestMysteriousWitch.questMysteriousWitch.QuestState = 2;
				QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__12_14 = val15;
			obj15 = (object)val15;
		}
		campaignGameStarter.AddPlayerLine("AddSikaLeaderDialog_beforewitch_6", "AddSikaLeaderDialog_beforewitch_6", "close_window", "{=strTalkSikaLeader1106}I know.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj15, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSlaveLeaderDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__13_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_slave_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 3;
			_003C_003Ec._003C_003E9__13_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSlaveLeaderDialog_start_1", "start", "AddSlaveLeaderDialog_start_2", "{=strTalkSlaveLeader001}Outsider fool, how dare you are. You attacked us and try to free our cargo, we are everywhere, surrender now!", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__13_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 4;
				MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_")));
				EncounterManager.StartPartyEncounter(MobileParty.MainParty.Party, randomElementInefficiently.Party);
			};
			_003C_003Ec._003C_003E9__13_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddPlayerLine("AddSlaveLeaderDialog_start_2", "AddSlaveLeaderDialog_start_2", "close_window", "{=strTalkSlaveLeader002}Fight me if you can!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj2, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__13_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_slave_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 4;
			_003C_003Ec._003C_003E9__13_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSlaveLeaderDialog_second_1", "start", "AddSlaveLeaderDialog_second_2", "{=strTalkSlaveLeader003}Feel the wrath of the slavers!", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__13_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				GameMenu.SwitchToMenu("SlaveLeaderAmbush");
			};
			_003C_003Ec._003C_003E9__13_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddPlayerLine("AddSlaveLeaderDialog_second_2", "AddSlaveLeaderDialog_second_2", "close_window", "{=strTalkSlaveLeader004}Fight!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj4, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSlaveSendCapDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__14_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_slave_send_cap";
			_003C_003Ec._003C_003E9__14_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSlaveSendCapDialog_1", "start", "AddSlaveSendCapDialog_2", "{=strTalkSlaveSendCap001}Looks like we have the fool dare to attack us.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSlaveSendCapDialog_2", "AddSlaveSendCapDialog_2", "close_window", "{=strTalkSlaveSendCap002}Fight!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaKnightLeaderDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__15_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_sika_knight_leader" && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 7;
			_003C_003Ec._003C_003E9__15_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightLeaderDialog_second_1", "start", "AddSikaKnightLeaderDialog_second_2", "{=strTalkSikaKnightLeader001}This is the first time I see someone dare to fight the slavers. stranger, you have earned my respect, and I must say thanks to you in the name of the knights of sika, you will be an ally of our order.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 120, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightLeaderDialog_second_2", "AddSikaKnightLeaderDialog_second_2", "AddSikaKnightLeaderDialog_second_3", "{=strTalkSikaKnightLeader002}Knights of sika? (Sally told you the knights of sika is the only faction dare to show hostility to the slavers in this continent, but most time they just attack bandits, because the slavers are too powerful.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightLeaderDialog_second_3", "AddSikaKnightLeaderDialog_second_3", "AddSikaKnightLeaderDialog_second_4", "{=strTalkSikaKnightLeader003}Yes, looks like you are a sikan, we heard the slavers attacked your village, but we are too late to help them. When I saw the ruin of the village, I thought the most glorious sikan was destoryed forever. And you made a difference.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightLeaderDialog_second_4", "AddSikaKnightLeaderDialog_second_4", "AddSikaKnightLeaderDialog_second_5", "{=strTalkSikaKnightLeader004}The most glorious sikan?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightLeaderDialog_second_5", "AddSikaKnightLeaderDialog_second_5", "AddSikaKnightLeaderDialog_second_6", "{=strTalkSikaKnightLeader005}Ha, I heard the savior of the sikan is an outsider, and now I witness it in my own eyes. I just wonder who is dare to enrage the slavers except us in the continent. Then, the sikan are yours, we can't protect you forever, you must leave, and I must chase those slavers. I guess I'll see you soon.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__15_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_")));
				if (randomElementInefficiently != null)
				{
					randomElementInefficiently.RemoveParty();
				}
			};
			_003C_003Ec._003C_003E9__15_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightLeaderDialog_second_6", "AddSikaKnightLeaderDialog_second_6", "close_window", "{=strTalkSikaKnightLeader006}(Sally want to patch his wound, but he refused, insted he get on his horse) See you!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj2, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaKnightDerianDialog(CampaignGameStarter campaignGameStarter)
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
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected O, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected O, but got Unknown
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Expected O, but got Unknown
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Expected O, but got Unknown
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Expected O, but got Unknown
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__16_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian");
			_003C_003Ec._003C_003E9__16_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_common_1", "start", "AddSikaKnightDerianDialog_common_2", "{=strTalkSikaKnightDerian052}Don't distrub me if you don't have anything important.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 99, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_common_2", "AddSikaKnightDerianDialog_common_2", "close_window", "{=strTalkSikaKnightDerian053}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__16_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState < 6;
			_003C_003Ec._003C_003E9__16_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_common_3", "start", "AddSikaKnightDerianDialog_common_4", "{=strTalkSikaKnightDerian052}Don't distrub me if you don't have anything important.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 110, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_common_4", "AddSikaKnightDerianDialog_common_4", "close_window", "{=strTalkSikaKnightDerian053}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__16_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && MobileParty.MainParty.CurrentSettlement != null;
			_003C_003Ec._003C_003E9__16_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_common_5", "start", "AddSikaKnightDerianDialog_common_6", "{=strTalkSikaKnightDerian052}Don't distrub me if you don't have anything important.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_common_6", "AddSikaKnightDerianDialog_common_6", "close_window", "{=strTalkSikaKnightDerian053}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__16_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 0;
			_003C_003Ec._003C_003E9__16_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_3", "start", "AddSikaKnightDerianDialog_4", "{=strTalkSikaKnightDerian001}What's up, son?", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_4", "AddSikaKnightDerianDialog_4", "AddSikaKnightDerianDialog_5", "{=strTalkSikaKnightDerian002}I am searching for the knights of the sika.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_5", "AddSikaKnightDerianDialog_5", "AddSikaKnightDerianDialog_6", "{=strTalkSikaKnightDerian003}(He frown with doubt) Why?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_6", "AddSikaKnightDerianDialog_6", "AddSikaKnightDerianDialog_8", "{=strTalkSikaKnightDerian004}I come here in the name of the sikans.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_7", "AddSikaKnightDerianDialog_6", "AddSikaKnightDerianDialog_8", "{=strTalkSikaKnightDerian005}I come here with the letter from the knights of the sika.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_8", "AddSikaKnightDerianDialog_8", "AddSikaKnightDerianDialog_9", "{=strTalkSikaKnightDerian006}Then Derian the wander will show you the way, but, let's go out and deal with those rats at first, stay with me!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__16_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				if (Hero.MainHero.HitPoints < 21)
				{
					Hero.MainHero.HitPoints = 21;
				}
				QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 1;
				QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
				GameMenu.ActivateGameMenu("SikaKnightAccident");
			};
			_003C_003Ec._003C_003E9__16_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_9", "AddSikaKnightDerianDialog_9", "close_window", "{=strTalkSikaKnightDerian007}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__16_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 2;
			_003C_003Ec._003C_003E9__16_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_10", "start", "AddSikaKnightDerianDialog_11", "{=strTalkSikaKnightDerian008}What we have here? A person with a letter from the knights of sika, and he is also the spokeman and protector of the sikans, interesting.", (OnConditionDelegate)obj6, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_11", "AddSikaKnightDerianDialog_11", "AddSikaKnightDerianDialog_12", "{=strTalkSikaKnightDerian009}What do you mean?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_12", "AddSikaKnightDerianDialog_12", "AddSikaKnightDerianDialog_13", "{=strTalkSikaKnightDerian010}Because I have never heard these two factions seeking help from the same person, at the same time.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_13", "AddSikaKnightDerianDialog_13", "AddSikaKnightDerianDialog_14", "{=strTalkSikaKnightDerian011}So, the sikans and the knights of the sika, there are actually no interaction between them?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_14", "AddSikaKnightDerianDialog_14", "AddSikaKnightDerianDialog_15", "{=strTalkSikaKnightDerian012}Hmm, looks like you are not a native of this continent, that brings me more question, that means now we got two ancient factions of this continent seeking help from an outsider?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_15", "AddSikaKnightDerianDialog_15", "AddSikaKnightDerianDialog_16", "{=strTalkSikaKnightDerian013}Let's make it simple, the sikan is the first race of the continent, They lived here for many centuries before any other races comes here. And the Knights of sika is an knightly order founded after the war of the gods, they claim they are the protector of this continent. You will know more in your journey, now, enough talking, we must find another one and see if he can offer us some help.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__16_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 3;
				QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
				GameMenu.ActivateGameMenu("SikaKnightKilling");
			};
			_003C_003Ec._003C_003E9__16_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_16", "AddSikaKnightDerianDialog_16", "close_window", "{=strTalkSikaKnightDerian014}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj7, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__16_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3;
			_003C_003Ec._003C_003E9__16_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_seek_1", "start", "AddSikaKnightDerianDialog_seek_2", "{=strTalkSikaKnightDerian015}Damn! looks like we are too late. someone found here before us.", (OnConditionDelegate)obj8, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_seek_2", "AddSikaKnightDerianDialog_seek_2", "AddSikaKnightDerianDialog_seek_3", "{=strTalkSikaKnightDerian016}The slavers?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_seek_3", "AddSikaKnightDerianDialog_seek_3", "AddSikaKnightDerianDialog_seek_4", "{=strTalkSikaKnightDerian017}Maybe. I didn' expect them act so fast.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_seek_4", "AddSikaKnightDerianDialog_seek_4", "AddSikaKnightDerianDialog_seek_5", "{=strTalkSikaKnightDerian018}Because we came here?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_seek_5", "AddSikaKnightDerianDialog_seek_5", "AddSikaKnightDerianDialog_seek_6", "{=strTalkSikaKnightDerian019}No need to feel guilty, the slavers have a long rivalry with knights of sika, they are just not our first prority.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_seek_6", "AddSikaKnightDerianDialog_seek_6", "AddSikaKnightDerianDialog_seek_7", "{=strTalkSikaKnightDerian020}I think we should search here and see what we can find.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__16_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 4;
				QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
			};
			_003C_003Ec._003C_003E9__16_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_seek_7", "AddSikaKnightDerianDialog_seek_7", "close_window", "{=strTalkSikaKnightDerian021}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__16_9;
		if (obj10 == null)
		{
			OnConditionDelegate val10 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 5;
			_003C_003Ec._003C_003E9__16_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_1", "start", "AddSikaKnightDerianDialog_judge_2", "{=strTalkSikaKnightDerian022}So, have you find anything about what happened?", (OnConditionDelegate)obj10, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_2", "AddSikaKnightDerianDialog_judge_2", "AddSikaKnightDerianDialog_judge_3", "{=strTalkSikaKnightDerian023}Yes, I found something.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_3", "AddSikaKnightDerianDialog_judge_3", "AddSikaKnightDerianDialog_judge_4", "{=strTalkSikaKnightDerian024}So what did you find? has he left? reason?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_4", "AddSikaKnightDerianDialog_judge_4", "AddSikaKnightDerianDialog_judge_5", "{=strTalkSikaKnightDerian025}Hmm, looks strange.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_5", "AddSikaKnightDerianDialog_judge_5", "AddSikaKnightDerianDialog_judge_6", "{=strTalkSikaKnightDerian026}So, who forced him to leave, what is your opinion?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_6", "AddSikaKnightDerianDialog_judge_6", "AddSikaKnightDerianDialog_judge_10", "{=strTalkSikaKnightDerian027}The slavers?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_7", "AddSikaKnightDerianDialog_judge_6", "AddSikaKnightDerianDialog_judge_11", "{=strTalkSikaKnightDerian028}An enemy of the knights of sika?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_8", "AddSikaKnightDerianDialog_judge_6", "AddSikaKnightDerianDialog_judge_11", "{=strTalkSikaKnightDerian029}Garrsion?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_9", "AddSikaKnightDerianDialog_judge_6", "AddSikaKnightDerianDialog_judge_12", "{=strTalkSikaKnightDerian030}Other reasons?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_10", "AddSikaKnightDerianDialog_judge_10", "AddSikaKnightDerianDialog_judge_13", "{=strTalkSikaKnightDerian031}Possible, but no signs of fighting. maybe there's another reason.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_11", "AddSikaKnightDerianDialog_judge_11", "AddSikaKnightDerianDialog_judge_13", "{=strTalkSikaKnightDerian032}I don't think so, no one know who we are, they won't follow our trail here.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_12", "AddSikaKnightDerianDialog_judge_12", "AddSikaKnightDerianDialog_judge_13", "{=strTalkSikaKnightDerian033}Agree.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_13", "AddSikaKnightDerianDialog_judge_13", "AddSikaKnightDerianDialog_judge_14", "{=strTalkSikaKnightDerian034}Any other clues?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_14", "AddSikaKnightDerianDialog_judge_14", "AddSikaKnightDerianDialog_judge_18", "{=strTalkSikaKnightDerian035}He left in a hurry.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_15", "AddSikaKnightDerianDialog_judge_14", "AddSikaKnightDerianDialog_judge_19", "{=strTalkSikaKnightDerian036}He left based on a plan.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_16", "AddSikaKnightDerianDialog_judge_14", "AddSikaKnightDerianDialog_judge_19", "{=strTalkSikaKnightDerian037}He was forced to leave.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_17", "AddSikaKnightDerianDialog_judge_14", "AddSikaKnightDerianDialog_judge_20", "{=strTalkSikaKnightDerian038}There are conflict between the clues, I'm not sure.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_18", "AddSikaKnightDerianDialog_judge_18", "AddSikaKnightDerianDialog_judge_21", "{=strTalkSikaKnightDerian039}You observed well and have a good judgement.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_19", "AddSikaKnightDerianDialog_judge_19", "AddSikaKnightDerianDialog_judge_21", "{=strTalkSikaKnightDerian040}I don't think this is the full picture.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_20", "AddSikaKnightDerianDialog_judge_20", "AddSikaKnightDerianDialog_judge_21", "{=strTalkSikaKnightDerian041}Agree, maybe we missed something.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_21", "AddSikaKnightDerianDialog_judge_21", "AddSikaKnightDerianDialog_judge_22", "{=strTalkSikaKnightDerian042}Looks like he was gone, what did he bring out?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_22", "AddSikaKnightDerianDialog_judge_22", "AddSikaKnightDerianDialog_judge_27", "{=strTalkSikaKnightDerian043}Something valuable.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_23", "AddSikaKnightDerianDialog_judge_22", "AddSikaKnightDerianDialog_judge_27", "{=strTalkSikaKnightDerian044}Some ration.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_24", "AddSikaKnightDerianDialog_judge_22", "AddSikaKnightDerianDialog_judge_26", "{=strTalkSikaKnightDerian045}Some important things.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_25", "AddSikaKnightDerianDialog_judge_22", "AddSikaKnightDerianDialog_judge_28", "{=strTalkSikaKnightDerian046}Some equipment.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_26", "AddSikaKnightDerianDialog_judge_26", "AddSikaKnightDerianDialog_judge_29", "{=strTalkSikaKnightDerian047}Yes, looks like he brought some important files with him.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_27", "AddSikaKnightDerianDialog_judge_27", "AddSikaKnightDerianDialog_judge_29", "{=strTalkSikaKnightDerian048}I think he wouldn't bring these items.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_28", "AddSikaKnightDerianDialog_judge_28", "AddSikaKnightDerianDialog_judge_29", "{=strTalkSikaKnightDerian049}He probably brought some , but that's not his highest priority.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_judge_29", "AddSikaKnightDerianDialog_judge_29", "AddSikaKnightDerianDialog_judge_30", "{=strTalkSikaKnightDerian050}That's all for now, he must left in a hurry, for a reason, he bring something important with him. I found the clue that will lead us to him.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__16_10;
		if (obj11 == null)
		{
			OnConsequenceDelegate val11 = delegate
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Invalid comparison between Unknown and I4
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Expected O, but got Unknown
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0097: Expected O, but got Unknown
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Expected O, but got Unknown
				//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e0: Expected O, but got Unknown
				//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_013d: Expected O, but got Unknown
				//IL_0164: Unknown result type (might be due to invalid IL or missing references)
				//IL_0169: Unknown result type (might be due to invalid IL or missing references)
				//IL_0173: Expected O, but got Unknown
				CharacterObject val14 = CharacterObject.Find("sika_knight_derian");
				if ((int)val14.HeroObject.Occupation != 3)
				{
					val14.HeroObject.SetNewOccupation((Occupation)3);
				}
				val14.HeroObject.ChangeState((CharacterStates)1);
				AddHeroToPartyAction.Apply(val14.HeroObject, MobileParty.MainParty, true);
				val14.HeroObject.Clan = Clan.PlayerClan;
				TextObject val15 = new TextObject("{=strSikaInformationMessage042}Derian the wander has joined your party. Now you should seek help from the knights of sika.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val15).ToString(), new Color(0f, 1f, 0f, 1f)));
				QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 6;
				QuestMeetSikaKnight.questMeetSikaKnight.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(1000);
				TextObject val16 = new TextObject("{=strSikaInformationMessage1102}Quest completed! You get 1000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val16).ToString(), Colors.Green));
				QuestSikaLord.questSikaLord = new QuestSikaLord("QuestSikaLord1", val14.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestSikaLord.questSikaLord).StartQuest();
				QuestSikaLord.questSikaLord.QuestState = 0;
				Settlement questVillage = SettlementHelper.FindNearestVillage((Func<Settlement, bool>)null, (IMapPoint)null);
				QuestSikaLord.questSikaLord.QuestVillage = questVillage;
				TextObject val17 = new TextObject("{=strSikaInformationMessage043}Derian the wander found some track in the house, which points to the nearest village: ", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val17).ToString() + (object)QuestSikaLord.questSikaLord.QuestVillage.Name, Colors.Green));
			};
			_003C_003Ec._003C_003E9__16_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_judge_30", "AddSikaKnightDerianDialog_judge_30", "close_window", "{=strTalkSikaKnightDerian051}Then we must hurry!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj11, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj12 = _003C_003Ec._003C_003E9__16_11;
		if (obj12 == null)
		{
			OnConditionDelegate val12 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_knight_derian") && Mission.Current != null && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 5;
			_003C_003Ec._003C_003E9__16_11 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_luolin_1", "start", "AddSikaKnightDerianDialog_luolin_2", "{=strTalkSikaKnightDerian1001}I know what you want to ask. If you are willing to hand Lorin over to the Sika knight for protection, I can continue to persuade them to protect your village.", (OnConditionDelegate)obj12, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_2", "AddSikaKnightDerianDialog_luolin_2", "AddSikaKnightDerianDialog_luolin_3", "{=strTalkSikaKnightDerian1002}It's impossible. I can't give up a person who has sworn allegiance to me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_luolin_3", "AddSikaKnightDerianDialog_luolin_3", "AddSikaKnightDerianDialog_luolin_4", "{=strTalkSikaKnightDerian1003}Hahaha, maybe that's why they chose you. (he suddenly looks at you with a dignified expression) but do you really understand the price behind this? Kind without thinking is often more cruel than evil.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_4", "AddSikaKnightDerianDialog_luolin_4", "AddSikaKnightDerianDialog_luolin_5", "{=strTalkSikaKnightDerian1004}To be honest, I don't know what I'm going to face, but if I don't try, I can't give them up!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_5", "AddSikaKnightDerianDialog_luolin_4", "AddSikaKnightDerianDialog_luolin_5", "{=strTalkSikaKnightDerian1005}Is it acceptable to think about the evil of weighing the pros and cons! I would rather choose the kindness of dying!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_6", "AddSikaKnightDerianDialog_luolin_4", "AddSikaKnightDerianDialog_luolin_5", "{=strTalkSikaKnightDerian1006}The result is unknown. All the results are shaped by people. We just need to be responsible for our choices.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_luolin_7", "AddSikaKnightDerianDialog_luolin_5", "AddSikaKnightDerianDialog_luolin_8", "{=strTalkSikaKnightDerian1007}Hahaha, maybe you can really do something that no one can do. Unfortunately, the church's biggest concession is not to be hostile to you for some reasons, but they can't help you again.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_8", "AddSikaKnightDerianDialog_luolin_8", "AddSikaKnightDerianDialog_luolin_9", "{=strTalkSikaKnightDerian1008}I'm confused. I heard that Sika Knights protect this continent, including Sikans.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_luolin_9", "AddSikaKnightDerianDialog_luolin_9", "AddSikaKnightDerianDialog_luolin_10", "{=strTalkSikaKnightDerian1009}Yes, so they support you to establish a stronghold and guard the Sika clan. But it seems that things are not so simple, and they did not explicitly say that they would not help you, but it is obvious that they did not send anyone to come.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_10", "AddSikaKnightDerianDialog_luolin_10", "AddSikaKnightDerianDialog_luolin_11", "{=strTalkSikaKnightDerian1010}I see, so what's the grudge between the Cagie and the Sika knight? And what grudges do they have with the slave group.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightDerianDialog_luolin_11", "AddSikaKnightDerianDialog_luolin_11", "AddSikaKnightDerianDialog_luolin_12", "{=strTalkSikaKnightDerian1011}The relationship between the Cagie and the Sika knights is hard to say, but I can assure you that the Sika Knights have absolutely no intention of hurting them, otherwise I will not agree to let them protect Lorin and his people. As for the grievances between the Cagie nationality and the slaver group, people on the mainland have spread, but the vast majority of people do not know the Cagie nationality. You can ask the head of Monnai. It is said that the relationship between the Sika nationality and the Cagie nationality has a long history.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj13 = _003C_003Ec._003C_003E9__16_12;
		if (obj13 == null)
		{
			OnConsequenceDelegate val13 = delegate
			{
				QuestWiseSage.questWiseSage.QuestState = 6;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
				QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 2;
				QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__16_12 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightDerianDialog_luolin_12", "AddSikaKnightDerianDialog_luolin_12", "close_window", "{=strTalkSikaKnightDerian1012}I see. I'll ask chief Monnai.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj13, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaEnvoyDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__17_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_envoy");
			_003C_003Ec._003C_003E9__17_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_1", "start", "AddSikaKnightEnvoyDialog_2", "{=strTalkSikaKnightEnvoy013}Anything new?", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_2", "AddSikaKnightEnvoyDialog_2", "close_window", "{=strTalkSikaKnightEnvoy014}Nothing.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__17_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_envoy") && QuestSikaLord.questSikaLord != null && QuestSikaLord.questSikaLord.QuestState == 0;
			_003C_003Ec._003C_003E9__17_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_3", "start", "AddSikaKnightEnvoyDialog_4", "{=strTalkSikaKnightEnvoy001}Do you have anything to do with me? Derian? How did you find here. (Derian went to talk to him, after some discussion the two walked back.)", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_4", "AddSikaKnightEnvoyDialog_4", "AddSikaKnightEnvoyDialog_5", "{=strTalkSikaKnightEnvoy002}Will you help us (you gave him the letter)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_5", "AddSikaKnightEnvoyDialog_5", "AddSikaKnightEnvoyDialog_6", "{=strTalkSikaKnightEnvoy003}(He return the letter to you after check it) Of course, whoever receive such letter can contact our order in every region. I know what happened, our order are watching what's going on with the sikans, We are pleased to help you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_6", "AddSikaKnightEnvoyDialog_6", "AddSikaKnightEnvoyDialog_7", "{=strTalkSikaKnightEnvoy004}Great, thanks for your help.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_7", "AddSikaKnightEnvoyDialog_7", "AddSikaKnightEnvoyDialog_8", "{=strTalkSikaKnightEnvoy005}But we have some issue to slove before we can help you, sorry.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_8", "AddSikaKnightEnvoyDialog_8", "AddSikaKnightEnvoyDialog_9", "{=strTalkSikaKnightEnvoy006}What issue?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_9", "AddSikaKnightEnvoyDialog_9", "AddSikaKnightEnvoyDialog_10", "{=strTalkSikaKnightEnvoy007}We were, not the sworn enemy of the slavers, but seems like they are planning for something, they captured one of our friends, we must rescue him at first.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_10", "AddSikaKnightEnvoyDialog_10", "AddSikaKnightEnvoyDialog_11", "{=strTalkSikaKnightEnvoy008}Can I help you? If I rescue your friend, will you ensure my settlement's safety?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_11", "AddSikaKnightEnvoyDialog_11", "AddSikaKnightEnvoyDialog_12", "{=strTalkSikaKnightEnvoy009}Yes, we will ensure you and your settlement's safety, that's for sure, we won't lie to those who guided by the god. We can set an ambush, rescue our friend from the slavers's caravan, then we owe you once.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_12", "AddSikaKnightEnvoyDialog_12", "AddSikaKnightEnvoyDialog_13", "{=strTalkSikaKnightEnvoy010}Of course.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaKnightEnvoyDialog_13", "AddSikaKnightEnvoyDialog_13", "AddSikaKnightEnvoyDialog_14", "{=strTalkSikaKnightEnvoy011}Derian will aid you in the battle, and I will contact our order, I'm sure they will offer some extra help. Once you are ready, you can strike the slavers, just focus on rescuing our friend, the rest is for us. The slavers may rest near the village, that offer you good opportunity to strike.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__17_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				QuestSikaLord.questSikaLord.QuestState = 1;
				QuestSikaLord.questSikaLord.OnQuestSikaLordUpdated();
				SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState = 2;
				SikaQuestSecretLetter.sikaQuestSecretLetter.OnQuestSecretLetterUpdated();
			};
			_003C_003Ec._003C_003E9__17_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikaKnightEnvoyDialog_14", "AddSikaKnightEnvoyDialog_14", "close_window", "{=strTalkSikaKnightEnvoy012}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaWiseSagePrison(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__18_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser_prisoner");
			_003C_003Ec._003C_003E9__18_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_1", "start", "AddSikaWiseSage_2", "{=strTalkSikaVillageWiseSage060}Anything I can do for you?", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_2", "AddSikaWiseSage_2", "close_window", "{=strTalkSikaVillageWiseSage061}Nothing.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__18_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser_prisoner") && QuestSikaLord.questSikaLord != null && QuestSikaLord.questSikaLord.QuestState == 2;
			_003C_003Ec._003C_003E9__18_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_3", "start", "AddSikaWiseSage_4", "{=strTalkSikaVillageWiseSage001}Hello, stranger, I'm Lorin of the Cagie, thank you for saving us.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_4", "AddSikaWiseSage_4", "AddSikaWiseSage_5", "{=strTalkSikaVillageWiseSage002}You are welcome, It's my pleasure to reduce the number of those Slaver scum. Besides, The Knights of sika asked me for help.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_5", "AddSikaWiseSage_5", "AddSikaWiseSage_6", "{=strTalkSikaVillageWiseSage003}Knights of sika? (There was a deep frown on his face) Indeed there's no faction dare to attack the Slavers except those knights. Stranger, I must say we won't go with you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_6", "AddSikaWiseSage_6", "AddSikaWiseSage_7", "{=strTalkSikaVillageWiseSage004}No, I am not one of the Knights (you see Derian ride toward you).", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_7", "AddSikaWiseSage_7", "AddSikaWiseSage_8", "{=strTalkSikaVillageWiseSage005}Ha, Derian the wonder. I don't except the Knights can also do this.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_8", "AddSikaWiseSage_8", "AddSikaWiseSage_9", "{=strTalkSikaVillageWiseSage006}(Derian:No, he is not one of us, we are just help the order to rescue you and you people) Yes, I think we should leave.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_9", "AddSikaWiseSage_9", "AddSikaWiseSage_10", "{=strTalkSikaVillageWiseSage007}Are you the outlander who save the Sikans? Why are you here? And now you are a friend of Knights of sika?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_10", "AddSikaWiseSage_10", "AddSikaWiseSage_11", "{=strTalkSikaVillageWiseSage008}(You brifely introduce your journey to him)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_11", "AddSikaWiseSage_11", "AddSikaWiseSage_12", "{=strTalkSikaVillageWiseSage009}Ha, interesting journey. Derian, We are very grateful for the help of the sika Knights, but we want to visit this stranger's village.{PLAYER.NAME}, will you accept?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_12", "AddSikaWiseSage_12", "AddSikaWiseSage_13", "{=strTalkSikaVillageWiseSage010}Yes, but (you looked at Derian and he says: But we promised to rescue you and put you under their protection for the Knights of sika.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_13", "AddSikaWiseSage_13", "AddSikaWiseSage_14", "{=strTalkSikaVillageWiseSage011}Ha, Derian, seems like you even forgot your holy codex after been exiled from you order. Let me help you, Codex of peace, volume CMXXXVII, paragraph CCCXXXIII,'You must respect the free will of the others and never enforce anyone, or you will doom yourself. Your order can't save everyone, or we won't in such condition.{PLAYER.NAME}, If you want to survived in this continet, you muststrengthen your faith (Derian want to talk, but after some hesitation he choose to remain slient.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_14", "AddSikaWiseSage_14", "AddSikaWiseSage_15", "{=strTalkSikaVillageWiseSage012}I understand.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_15", "AddSikaWiseSage_15", "AddSikaWiseSage_16", "{=strTalkSikaVillageWiseSage013}Hurry up, I and my people were suffered, we need healing and rest.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__18_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Expected O, but got Unknown
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Expected O, but got Unknown
				QuestSikaLord.questSikaLord.QuestState = 3;
				QuestSikaLord.questSikaLord.OnQuestSikaLordUpdated();
				QuestWiseSage.questWiseSage = new QuestWiseSage("QuestWiseSage1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestWiseSage.questWiseSage).StartQuest();
				QuestWiseSage.questWiseSage.QuestState = 0;
				TextObject val5 = new TextObject("{=strSikaInformationMessage045}Lorin of the Cagie wants you to take him and his people to your camp.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
			};
			_003C_003Ec._003C_003E9__18_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_16", "AddSikaWiseSage_16", "close_window", "{=strTalkSikaVillageWiseSage014}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__18_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser_prisoner");
			_003C_003Ec._003C_003E9__18_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaWiseSage_adviser_1", "start", "AddSikaWiseSage_adviser_2", "{=strTalkSikaVillageWiseSage062}Can I help you?", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWiseSage_adviser_2", "AddSikaWiseSage_adviser_2", "close_window", "{=strTalkSikaVillageWiseSage063}Nothing.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaWiseSage(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected O, but got Unknown
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Expected O, but got Unknown
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Expected O, but got Unknown
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Expected O, but got Unknown
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Expected O, but got Unknown
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__19_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser");
			_003C_003Ec._003C_003E9__19_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_1", "start", "AddSikaVillageWiseSage_2", "{=strTalkSikaVillageWiseSage064}Got any plan?", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_2", "AddSikaVillageWiseSage_2", "close_window", "{=strTalkSikaVillageWiseSage065}No.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__19_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 0;
			_003C_003Ec._003C_003E9__19_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_3", "start", "AddSikaVillageWiseSage_4", "{=strTalkSikaVillageWiseSage015}This is a good place for sure.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_4", "AddSikaVillageWiseSage_4", "AddSikaVillageWiseSage_5", "{=strTalkSikaVillageWiseSage016}What's about your people?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_5", "AddSikaVillageWiseSage_5", "AddSikaVillageWiseSage_6", "{=strTalkSikaVillageWiseSage017}They almost recovered, the sikans are good medic.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_6", "AddSikaVillageWiseSage_6", "AddSikaVillageWiseSage_7", "{=strTalkSikaVillageWiseSage018}Why did you refuse the protection of Sika knights and come to us?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_7", "AddSikaVillageWiseSage_7", "AddSikaVillageWiseSage_8", "{=strTalkSikaVillageWiseSage019}{PLAYER.NAME}, outsider, I'm interested in why you are dared to attack the Slavers, they are powerful and merciless.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_8", "AddSikaVillageWiseSage_8", "AddSikaVillageWiseSage_11", "{=strTalkSikaVillageWiseSage020}They attacked me first.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_9", "AddSikaVillageWiseSage_8", "AddSikaVillageWiseSage_11", "{=strTalkSikaVillageWiseSage021}This is an accident. I don't know who they are.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_10", "AddSikaVillageWiseSage_8", "AddSikaVillageWiseSage_11", "{=strTalkSikaVillageWiseSage022}Because I want to, those bastard deserve that.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_11", "AddSikaVillageWiseSage_11", "AddSikaVillageWiseSage_12", "{=strTalkSikaVillageWiseSage023}I probably know. Monnai and I have talked a little. Then it's my turn, Let me answer your question. I don't believe Sika knights. If Sika knights can protect us, there will be no such fate befall on the sikans and us.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_12", "AddSikaVillageWiseSage_12", "AddSikaVillageWiseSage_13", "{=strTalkSikaVillageWiseSage024}Understood.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_13", "AddSikaVillageWiseSage_13", "AddSikaVillageWiseSage_14", "{=strTalkSikaVillageWiseSage025}Sure, they also have their reasons. You will know more in the future. So I refused their protection.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_14", "AddSikaVillageWiseSage_14", "AddSikaVillageWiseSage_15", "{=strTalkSikaVillageWiseSage026}So what's your plan?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_15", "AddSikaVillageWiseSage_15", "AddSikaVillageWiseSage_16", "{=strTalkSikaVillageWiseSage027}Same question for you, stranger, I think this is not the place to talk about that. we'd better talk it in the village hall, with Monnai.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__19_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Expected O, but got Unknown
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Expected O, but got Unknown
				QuestWiseSage.questWiseSage.QuestState = 1;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
				TextObject val12 = new TextObject("{=strSikaInformationMessage046}Lorin of the Cagie told you that Monnai of the sika is waiting for you in the village hall.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val12).ToString(), Colors.Green));
			};
			_003C_003Ec._003C_003E9__19_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_16", "AddSikaVillageWiseSage_16", "close_window", "{=strTalkSikaVillageWiseSage028}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__19_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 1 && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall";
			_003C_003Ec._003C_003E9__19_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_1", "start", "AddSikaVillageWiseSage_lord_2", "{=strTalkSikaVillageWiseSage029}{PLAYER.NAME}, I just reached a consensus with Monnai. If we want to fight the Slavers, then we need power and influence.", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_2", "AddSikaVillageWiseSage_lord_2", "AddSikaVillageWiseSage_lord_3", "{=strTalkSikaVillageWiseSage030}So, how can you increase your power and influence.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_3", "AddSikaVillageWiseSage_lord_3", "AddSikaVillageWiseSage_lord_4", "{=strTalkSikaVillageWiseSage031}HaHa, outsider, not our power and influence, but YOUR power and influence.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_4", "AddSikaVillageWiseSage_lord_4", "AddSikaVillageWiseSage_lord_5", "{=strTalkSikaVillageWiseSage032}Help me? But why?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_5", "AddSikaVillageWiseSage_lord_5", "AddSikaVillageWiseSage_lord_6", "{=strTalkSikaVillageWiseSage033}Why? you saved us from the Slavers, we will never forgot that. The Slavers are powerful, we must fight together.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_6", "AddSikaVillageWiseSage_lord_6", "AddSikaVillageWiseSage_lord_8", "{=strTalkSikaVillageWiseSage034}Got it, then let's put an end to those bastard together.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_7", "AddSikaVillageWiseSage_lord_6", "AddSikaVillageWiseSage_lord_8", "{=strTalkSikaVillageWiseSage035}Although this is not what I want, there is no other way now.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_8", "AddSikaVillageWiseSage_lord_8", "AddSikaVillageWiseSage_lord_9", "{=strTalkSikaVillageWiseSage036}There are still many people oppressed by the Slavers in this continent. These people is surely willing to help us. As long as we gather the strength of everyone, we have the hope to defeat the Slavers.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_9", "AddSikaVillageWiseSage_lord_9", "AddSikaVillageWiseSage_lord_10", "{=strTalkSikaVillageWiseSage037}So, what is our first step.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_10", "AddSikaVillageWiseSage_lord_10", "AddSikaVillageWiseSage_lord_11", "{=strTalkSikaVillageWiseSage038}First we must set up our own faction, then we shall make this settlement a stronghold, then we will talk about deal with the slavers.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_11", "AddSikaVillageWiseSage_lord_11", "AddSikaVillageWiseSage_lord_12", "{=strTalkSikaVillageWiseSage039}Then we can defeat them?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_12", "AddSikaVillageWiseSage_lord_12", "AddSikaVillageWiseSage_lord_13", "{=strTalkSikaVillageWiseSage040}Of course not, but we have already send messagers to every faction we have contact in the continent. the fate of sikan and us will count on you, outlander. So, please, accept our loyalty!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_13", "AddSikaVillageWiseSage_lord_13", "AddSikaVillageWiseSage_lord_14", "{=strTalkSikaVillageWiseSage041}I accept!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_lord_14", "AddSikaVillageWiseSage_lord_14", "AddSikaVillageWiseSage_lord_15", "{=strTalkSikaVillageWiseSage042}Elder Monnai, {PLAYER.NAME}, We need to speed up the construction of village and prepare for defense. We need to find help from anyone they can, but first we need someone to protect this settlement. There is a famous Rogue named Xiang Chu Ba nearby. He is the largest bandit band nearby. The most important thing is that unlike ordinary bandits, he only robs the the rich, and distributes the looted goods and money to those in need. Such behavior attracted many people to join him. If we can find a way to persuade him join our cause, it will be of great help to us. My people heard that now his band is resting near our village. If you want to persuade him, you must defeat him first.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__19_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Expected O, but got Unknown
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Expected O, but got Unknown
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_010d: Expected O, but got Unknown
				//IL_011b: Unknown result type (might be due to invalid IL or missing references)
				QuestWiseSage.questWiseSage.QuestState = 2;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
				TextObject val12 = new TextObject("{=strSikaInformationMessage047}Monnai and Lorin swore they will loyal to you, but that doesn't mean anything to your problem. Lorin said you should defeat Xiang Chu Ba, a rogue nearby, and  try to persuade him to join you cause.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString()), Colors.Green));
				CharacterObject val13 = CharacterObject.Find("story_army_adviser");
				QuestBanditXiang.questBanditXiang = new QuestBanditXiang("QuestBanditXiang", val13.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestBanditXiang.questBanditXiang).StartQuest();
				QuestBanditXiang.questBanditXiang.QuestState = 0;
				CharacterObject val14 = CharacterObject.Find("story_village_protecter");
				CharacterObject val15 = CharacterObject.Find("jdy_bdt_04");
				CharacterObject val16 = CharacterObject.Find("pru_bdt_07");
				Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "looters"));
				PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val17 = SikaPartyComponent.CreateSikaParty("SikaVillageProtecterFirst", randomElementInefficiently);
				TextObject customName = new TextObject("{=strQuestPartyName012}Xiang the Bandit", (Dictionary<string, object>)null);
				val17.InitializeMobilePartyAroundPosition(defaultPartyTemplate, SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, 20f, 30f, -1);
				val17.Party.MemberRoster.Clear();
				val17.Party.AddMember(val14, 1, 0);
				val17.Party.AddMember(val15, 10, 0);
				val17.Party.AddMember(val16, 20, 0);
				val17.SetCustomName(customName);
				val17.Ai.SetDoNotMakeNewDecisions(true);
				val17.SetMoveModeHold();
				val17.SetPartyUsedByQuest(true);
			};
			_003C_003Ec._003C_003E9__19_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_lord_15", "AddSikaVillageWiseSage_lord_15", "close_window", "{=strTalkSikaVillageWiseSage043}OK, I see. Let me deal with him.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__19_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 2;
			_003C_003Ec._003C_003E9__19_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_1", "start", "AddSikaVillageWiseSage_afterbandit_2", "{=strTalkSikaVillageWiseSage044}Come backed so soon? He must be very unconvinced.", (OnConditionDelegate)obj6, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_2", "AddSikaVillageWiseSage_afterbandit_2", "AddSikaVillageWiseSage_afterbandit_3", "{=strTalkSikaVillageWiseSage045}Yes, what's next? I've let him go. And I told him that he'll have to join us the next time he loses.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_3", "AddSikaVillageWiseSage_afterbandit_3", "AddSikaVillageWiseSage_afterbandit_4", "{=strTalkSikaVillageWiseSage046}That's it. prepare yourself. He will come soon.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_4", "AddSikaVillageWiseSage_afterbandit_4", "AddSikaVillageWiseSage_afterbandit_5", "{=strTalkSikaVillageWiseSage047}Will he come?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_5", "AddSikaVillageWiseSage_afterbandit_5", "AddSikaVillageWiseSage_afterbandit_6", "{=strTalkSikaVillageWiseSage048}Don't worry, he will come as soon as possible. However, he has a large warband under his command. But I have got a plan for that, just follow my arrangement.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_6", "AddSikaVillageWiseSage_afterbandit_6", "AddSikaVillageWiseSage_afterbandit_7", "{=strTalkSikaVillageWiseSage049}Can I trust you? defeat a person with such a big warband is not a walk in the park.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_7", "AddSikaVillageWiseSage_afterbandit_7", "AddSikaVillageWiseSage_afterbandit_8", "{=strTalkSikaVillageWiseSage050}Well, I've already thought of it. Listen to my arrangement. I've set a trap for him. After the battle started, he won't take your life. After fighting for a while, you can escape.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_8", "AddSikaVillageWiseSage_afterbandit_8", "AddSikaVillageWiseSage_afterbandit_9", "{=strTalkSikaVillageWiseSage051}Retreat?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_9", "AddSikaVillageWiseSage_afterbandit_9", "AddSikaVillageWiseSage_afterbandit_10", "{=strTalkSikaVillageWiseSage052}Yes, but a fake one, you can lure to our ambush.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_10", "AddSikaVillageWiseSage_afterbandit_10", "AddSikaVillageWiseSage_afterbandit_11", "{=strTalkSikaVillageWiseSage053}Then?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_11", "AddSikaVillageWiseSage_afterbandit_11", "AddSikaVillageWiseSage_afterbandit_12", "{=strTalkSikaVillageWiseSage054}Remember when you retreat, head to the vally in the far side, we are outnumbered, so we must choose the best advantage point to set our ambush and traps.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_12", "AddSikaVillageWiseSage_afterbandit_12", "AddSikaVillageWiseSage_afterbandit_13", "{=strTalkSikaVillageWiseSage055}Understood.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_13", "AddSikaVillageWiseSage_afterbandit_13", "AddSikaVillageWiseSage_afterbandit_14", "{=strTalkSikaVillageWiseSage056}The rest is my part. Everything is under control. The bait has been thrown out, we just waiting for him to bite.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_14", "AddSikaVillageWiseSage_afterbandit_14", "AddSikaVillageWiseSage_afterbandit_15", "{=strTalkSikaVillageWiseSage057}(a member of the Cagies walks in and says that there is a man who calls himself Xiang Chu Ba outside with a large warband.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_afterbandit_15", "AddSikaVillageWiseSage_afterbandit_15", "AddSikaVillageWiseSage_afterbandit_16", "{=strTalkSikaVillageWiseSage058}As I expected, it seems that he already knew this place. Remember, don't panic, just follow the plan.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__19_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Expected O, but got Unknown
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Expected O, but got Unknown
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c6: Expected O, but got Unknown
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				QuestBanditXiang.questBanditXiang.QuestState = 3;
				QuestBanditXiang.questBanditXiang.OnBlueIceQuestUpdated();
				TextObject val12 = new TextObject("{=strSikaInformationMessage050}Xiang is taunting you with a large force outside your settlement, Lorin told you just act like your plan anyway.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString()), Colors.Green));
				CharacterObject val13 = CharacterObject.Find("story_village_protecter");
				CharacterObject val14 = CharacterObject.Find("jdy_bdt_04");
				CharacterObject val15 = CharacterObject.Find("pru_bdt_07");
				Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "looters"));
				PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val16 = SikaPartyComponent.CreateSikaParty("SikaBanditXiangFirst01", randomElementInefficiently);
				TextObject customName = new TextObject("{=strQuestPartyName012}Xiang the Bandit", (Dictionary<string, object>)null);
				val16.InitializeMobilePartyAroundPosition(defaultPartyTemplate, SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.PlayerSettlment.Position2D, 1f, 2f, -1);
				val16.Party.MemberRoster.Clear();
				val16.Party.AddMember(val13, 1, 0);
				val16.Party.AddMember(val14, 200, 0);
				val16.Party.AddMember(val15, 300, 0);
				val16.SetCustomName(customName);
				val16.Ai.SetDoNotMakeNewDecisions(true);
				val16.SetMoveModeHold();
				val16.SetPartyUsedByQuest(true);
			};
			_003C_003Ec._003C_003E9__19_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_afterbandit_16", "AddSikaVillageWiseSage_afterbandit_16", "close_window", "{=strTalkSikaVillageWiseSage059}I see. I don't want to die too young.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj7, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__19_7;
		if (obj8 == null)
		{
			OnConditionDelegate val8 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 4;
			_003C_003Ec._003C_003E9__19_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_background_1", "start", "AddSikaVillageWiseSage_background_2", "{=strTalkSikaVillageWiseSage1001}My Lord, here you are.", (OnConditionDelegate)obj8, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_background_2", "AddSikaVillageWiseSage_background_2", "AddSikaVillageWiseSage_background_3", "{=strTalkSikaVillageWiseSage1002}Do you know this Xiang Chuba?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_background_3", "AddSikaVillageWiseSage_background_3", "AddSikaVillageWiseSage_background_4", "{=strTalkSikaVillageWiseSage1003}Yes, I'm sorry I didn't explain to you before. Please don't worry, Lord. He is also a member of our Cagie family, and he can definitely be trusted.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_background_4", "AddSikaVillageWiseSage_background_4", "AddSikaVillageWiseSage_background_5", "{=strTalkSikaVillageWiseSage1004}Is he a member of the Cagie clan? Then why isn't he with you?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_background_5", "AddSikaVillageWiseSage_background_5", "AddSikaVillageWiseSage_background_6", "{=strTalkSikaVillageWiseSage1005}This is a long story. Chuba and I have deep blood feuds with the slaver group. Our Cagie people will keep our vows and be loyal to the Lord. Besides the Lord, we can't go anywhere. We will take this place as our own home.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_background_6", "AddSikaVillageWiseSage_background_6", "AddSikaVillageWiseSage_background_7", "{=strTalkSikaVillageWiseSage1006}I see, so what should we do next? How to resist the power of the slaver group.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_background_7", "AddSikaVillageWiseSage_background_7", "AddSikaVillageWiseSage_background_8", "{=strTalkSikaVillageWiseSage1007}On the one hand, it is to see whether the Sika knight can provide help (he looks to the side of Derian, but Derian ignores him), on the other hand, we should go to other parts of the mainland to find forces that can help us resist the slaver group. There are many forces resisting the slave group in different places. Let's see if we can form an alliance with them to resist the slaver group.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_background_8", "AddSikaVillageWiseSage_background_8", "AddSikaVillageWiseSage_background_9", "{=strTalkSikaVillageWiseSage1008}I'll go to see Deri (before you finish speaking, Derian snorted and interrupted you)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_background_9", "AddSikaVillageWiseSage_background_9", "AddSikaVillageWiseSage_background_10", "{=strTalkSikaVillageWiseSage1009}(Derian: hum, what forces can there be on this continent? In addition to the Sika knights who can really resist the slaver group, who else is interested in guarding the Sikans. You refuse to go to the Sika church and want to ask for their help. And don't you know that because of your existence, the slaver group will not let go here. I don't know the gratitude and resentment between the slaver group and the Sika family, but the gratitude and resentment between you and them must be known to everyone.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_background_10", "AddSikaVillageWiseSage_background_10", "AddSikaVillageWiseSage_background_11", "{=strTalkSikaVillageWiseSage1010}What grudges do you have with the slaver group?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_background_11", "AddSikaVillageWiseSage_background_11", "AddSikaVillageWiseSage_background_12", "{=strTalkSikaVillageWiseSage1011}Endless gratitude and resentment. Lord, you can ask the Sika Knight if he can help us, and then we can discuss the next plan.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__19_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				QuestWiseSage.questWiseSage.QuestState = 5;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
				QuestSikaHistoryKajer.questSikaHistoryKajer = new QuestSikaHistoryKajer("QuestSikaHistoryKajer1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestSikaHistoryKajer.questSikaHistoryKajer).StartQuest();
				QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 1;
				QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__19_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_background_12", "AddSikaVillageWiseSage_background_12", "close_window", "{=strTalkSikaVillageWiseSage1012}That's all right.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__19_9;
		if (obj10 == null)
		{
			OnConditionDelegate val10 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_army_adviser") && (NativeObject)(object)Mission.Current.Scene != (NativeObject)null && Mission.Current.Scene.GetName() == "player_test_lordshall" && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 7;
			_003C_003Ec._003C_003E9__19_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_1", "start", "AddSikaVillageWiseSage_beforeworld_2", "{=strTalkSikaVillageWiseSage1101}I know my Lord, you have many questions. I will try to answer you.", (OnConditionDelegate)obj10, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_2", "AddSikaVillageWiseSage_beforeworld_2", "AddSikaVillageWiseSage_beforeworld_3", "{=strTalkSikaVillageWiseSage1102}Are you the only Cagie people left after being destroyed by the slaver group hundreds of years ago?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_3", "AddSikaVillageWiseSage_beforeworld_3", "AddSikaVillageWiseSage_beforeworld_4", "{=strTalkSikaVillageWiseSage1103}126 years ago, Lord. Yes, the only Cagie people left after we fled after the destruction of the kingdom. As for the reason, what the lord heard was not true. The queen of the Cagie clan was never a slave.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_4", "AddSikaVillageWiseSage_beforeworld_4", "AddSikaVillageWiseSage_beforeworld_5", "{=strTalkSikaVillageWiseSage1104}Not a slave? You mean your king didn't marry a slave at that time? So why did the slaver group attack you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_5", "AddSikaVillageWiseSage_beforeworld_5", "AddSikaVillageWiseSage_beforeworld_6", "{=strTalkSikaVillageWiseSage1105}We don't know why, but it's clear in our records that the queen led the Cagie people to prosperity at that time. Everything was an excuse made by the slaver group to plunder us.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_6", "AddSikaVillageWiseSage_beforeworld_6", "AddSikaVillageWiseSage_beforeworld_7", "{=strTalkSikaVillageWiseSage1106}I see. Why did the slaver group attack you again after so many years?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_7", "AddSikaVillageWiseSage_beforeworld_7", "AddSikaVillageWiseSage_beforeworld_8", "{=strTalkSikaVillageWiseSage1107}I don't know why they attacked us again. If I knew, I would be ready for everything. Not like now.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_8", "AddSikaVillageWiseSage_beforeworld_8", "AddSikaVillageWiseSage_beforeworld_9", "{=strTalkSikaVillageWiseSage1108}Who are you, including the Sika knight? Their goal seems to be you?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_9", "AddSikaVillageWiseSage_beforeworld_9", "AddSikaVillageWiseSage_beforeworld_10", "{=strTalkSikaVillageWiseSage1109}I originally wanted to explain to you after the Lord solved the slaver group. I hope you can trust me and my people. I am the current leader of the Cagie nationality, Cagie Holland Isabel Lorin! We Kajie people are determined to be loyal to you, and you will be our forever leader.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_10", "AddSikaVillageWiseSage_beforeworld_10", "AddSikaVillageWiseSage_beforeworld_11", "{=strTalkSikaVillageWiseSage1110}I think I can only trust you now. So Xiang Chuba is?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_11", "AddSikaVillageWiseSage_beforeworld_11", "AddSikaVillageWiseSage_beforeworld_12", "{=strTalkSikaVillageWiseSage1111}After last attack, Xiang Chuba and a small number of Cagie people escaped from being captured by the slave group. The Lord can rest assured that we will defend here to the death.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_12", "AddSikaVillageWiseSage_beforeworld_12", "AddSikaVillageWiseSage_beforeworld_13", "{=strTalkSikaVillageWiseSage1112}What's our next plan? The Sika Knight doesn't seem to help us?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaVillageWiseSage_beforeworld_13", "AddSikaVillageWiseSage_beforeworld_13", "AddSikaVillageWiseSage_beforeworld_14", "{=strTalkSikaVillageWiseSage1113}Monnai patriarch has discussed with me, and Monnai patriarch will try to contact Sika Knight them. Our plan is that the Lord will go to the major forces to find local forces willing to resist the slaver group together. This is a place where the Lord can go to visit the major forces. Please be careful, don't easily expose your identity and purpose. The claws and teeth of the slaver group are all over the continent. In addition, Monnai clan leader seems to have additional plans and Lord, you say.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj11 = _003C_003Ec._003C_003E9__19_10;
		if (obj11 == null)
		{
			OnConsequenceDelegate val11 = delegate
			{
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Expected O, but got Unknown
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				QuestWiseSage.questWiseSage.QuestState = 8;
				QuestWiseSage.questWiseSage.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(2000);
				TextObject val12 = new TextObject("{=strSikaInformationMessage1103}Quest completed! You get 2000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val12).ToString(), Colors.Green));
				QuestSikaHistoryKajer.questSikaHistoryKajer.QuestState = 4;
				QuestSikaHistoryKajer.questSikaHistoryKajer.OnSikaQuestUpdated();
				QuestMysteriousWitch.questMysteriousWitch = new QuestMysteriousWitch("QuestMysteriousWitch1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestMysteriousWitch.questMysteriousWitch).StartQuest();
				QuestMysteriousWitch.questMysteriousWitch.QuestState = 1;
			};
			_003C_003Ec._003C_003E9__19_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddPlayerLine("AddSikaVillageWiseSage_beforeworld_14", "AddSikaVillageWiseSage_beforeworld_14", "close_window", "{=strTalkSikaVillageWiseSage1114}I got it!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj11, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSettlementTraderDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected O, but got Unknown
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Expected O, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected O, but got Unknown
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__20_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 10;
			_003C_003Ec._003C_003E9__20_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_1", "start", "AddSikaSettlementTraderDialog_2", "{=strTalkSikaSettlementTrader001}Get out of my way!", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_2", "AddSikaSettlementTraderDialog_2", "AddSikaSettlementTraderDialog_3", "{=strTalkSikaSettlementTrader002}Wow, looks like you are in a hurry.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_3", "AddSikaSettlementTraderDialog_3", "AddSikaSettlementTraderDialog_4", "{=strTalkSikaSettlementTrader003}Yes, a band of slavers are chasing me, I won't go there to trade if I knew this eariler.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_4", "AddSikaSettlementTraderDialog_4", "AddSikaSettlementTraderDialog_5", "{=strTalkSikaSettlementTrader004}Trade? are you a merchant? I think I need your service.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_5", "AddSikaSettlementTraderDialog_5", "AddSikaSettlementTraderDialog_6", "{=strTalkSikaSettlementTrader005}No you are not, I'm a person under slavers's hunt, no more talking, I must go, they will be here soon.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_6", "AddSikaSettlementTraderDialog_6", "AddSikaSettlementTraderDialog_7", "{=strTalkSikaSettlementTrader006}In slavers's bounty list? they are chasing you? ok, I'll deal with the slavers, you, offer your service.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_7", "AddSikaSettlementTraderDialog_7", "AddSikaSettlementTraderDialog_8", "{=strTalkSikaSettlementTrader007}Deal with the slavers, for me? Are you, okey, that person really exist. I'll wait you nearby, If you can deal with the slavers, I'll offer my service to you for sure.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__20_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cf: Expected O, but got Unknown
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 11;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
				Settlement questSettlement = QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement;
				CharacterObject val8 = CharacterObject.Find("story_slave_bandit_fighter");
				Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val9 = SikaPartyComponent.CreateSikaParty("story_villager_trader_chaser", randomElementInefficiently);
				val9.InitializeMobilePartyAroundPosition(defaultPartyTemplate, questSettlement.GatePosition, 1f, 1f, -1);
				val9.Party.MemberRoster.Clear();
				val9.Party.AddMember(val8, 20, 0);
				val9.SetCustomName(new TextObject("{=strQuestPartyName002}Slaver Searchers", (Dictionary<string, object>)null));
				val9.Ai.SetDoNotMakeNewDecisions(true);
				val9.SetMoveEngageParty(MobileParty.MainParty);
				if (PlayerEncounter.EncounteredParty != null)
				{
					PlayerEncounter.EncounteredParty.MobileParty.RemoveParty();
					PlayerEncounter.LeaveEncounter = true;
				}
				else
				{
					MobileParty randomElementInefficiently2 = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("SikaTrader_")));
					randomElementInefficiently2.RemoveParty();
				}
			};
			_003C_003Ec._003C_003E9__20_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_8", "AddSikaSettlementTraderDialog_8", "close_window", "{=strTalkSikaSettlementTrader008}No problem.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj2, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__20_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 12;
			_003C_003Ec._003C_003E9__20_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_1", "start", "AddSikaSettlementTraderDialog_afterChase_2", "{=strTalkSikaSettlementTrader009}Wow, that's a good fight, you really defeat those slavers, thanks a lot.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_2", "AddSikaSettlementTraderDialog_afterChase_2", "AddSikaSettlementTraderDialog_afterChase_4", "{=strTalkSikaSettlementTrader010}You are welcome, just offer me your service, I mean, buy some goods for me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_3", "AddSikaSettlementTraderDialog_afterChase_2", "AddSikaSettlementTraderDialog_afterChase_4", "{=strTalkSikaSettlementTrader011}Be happy to wipe out the slavers.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_4", "AddSikaSettlementTraderDialog_afterChase_4", "AddSikaSettlementTraderDialog_afterChase_5", "{=strTalkSikaSettlementTrader012}You must be the person help the sikans.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_5", "AddSikaSettlementTraderDialog_afterChase_5", "AddSikaSettlementTraderDialog_afterChase_6", "{=strTalkSikaSettlementTrader013}Yes.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_6", "AddSikaSettlementTraderDialog_afterChase_6", "AddSikaSettlementTraderDialog_afterChase_7", "{=strTalkSikaSettlementTrader014}Really? I guess finally I have my lucky day.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_7", "AddSikaSettlementTraderDialog_afterChase_7", "AddSikaSettlementTraderDialog_afterChase_8", "{=strTalkSikaSettlementTrader015}So, why the slavers hunting you?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_8", "AddSikaSettlementTraderDialog_afterChase_8", "AddSikaSettlementTraderDialog_afterChase_9", "{=strTalkSikaSettlementTrader016}The reason is I violated their 'rules', the slavers prohibited the trading activities between slaves without masters and merchants like me. I don't like slavers and offer help to those slaves, that's why I'm trying to escape from the slavers: Once I helped a slave and her daughter, then someone informed the slavers my violation.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_9", "AddSikaSettlementTraderDialog_afterChase_9", "AddSikaSettlementTraderDialog_afterChase_10", "{=strTalkSikaSettlementTrader017}So they start hunting you? And you can help me buy supply?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_10", "AddSikaSettlementTraderDialog_afterChase_10", "AddSikaSettlementTraderDialog_afterChase_11", "{=strTalkSikaSettlementTrader018}Of course I can, I know your problem. The slaves are not allowed to trade in market. I'll buy the supply you need, just tell me where you are then you will have your supply. Besides, I have a request.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_11", "AddSikaSettlementTraderDialog_afterChase_11", "AddSikaSettlementTraderDialog_afterChase_12", "{=strTalkSikaSettlementTrader019}Tell me, I'm listening.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_12", "AddSikaSettlementTraderDialog_afterChase_12", "AddSikaSettlementTraderDialog_afterChase_13", "{=strTalkSikaSettlementTrader020}As you see, since some jerk informed the slavers, the start to hunting me and looks like they won't give up easily. So, I guess I can join you, I can offer my service to you, and If you accept, some of my friend on the slaver's bounty list will join you too.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_13", "AddSikaSettlementTraderDialog_afterChase_13", "AddSikaSettlementTraderDialog_afterChase_15", "{=strTalkSikaSettlementTrader021}Glad to hear that, we welcome everyone who want to aid our cause.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_14", "AddSikaSettlementTraderDialog_afterChase_13", "AddSikaSettlementTraderDialog_afterChase_15", "{=strTalkSikaSettlementTrader022}I accept, for you can supply my settlement.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_afterChase_15", "AddSikaSettlementTraderDialog_afterChase_15", "AddSikaSettlementTraderDialog_afterChase_16", "{=strTalkSikaSettlementTrader023}Thank you, I'll prepare your supply as soon as possible.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__20_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 13;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.OnPlayerSettlementQuestUpdated();
			};
			_003C_003Ec._003C_003E9__20_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_afterChase_16", "AddSikaSettlementTraderDialog_afterChase_16", "close_window", "{=strTalkSikaSettlementTrader024}Okey, I'll meet you in the settlement.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj4, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__20_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader") && SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState == 13;
			_003C_003Ec._003C_003E9__20_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_enter_1", "start", "AddSikaSettlementTraderDialog_enter_2", "{=strTalkSikaSettlementTrader025}Finally you come, I have been waiting for you for a long time.", (OnConditionDelegate)obj5, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_enter_2", "AddSikaSettlementTraderDialog_enter_2", "AddSikaSettlementTraderDialog_enter_3", "{=strTalkSikaSettlementTrader026}Monnai told me you have start your business here.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_enter_3", "AddSikaSettlementTraderDialog_enter_3", "AddSikaSettlementTraderDialog_enter_4", "{=strTalkSikaSettlementTrader027}Yes, I have never seen such a good village. The sikans arranged a house for me. I delivered the supplies they need. I will help the trade here thereafter. If you need anything, you can also buy it from me. By the way, Sally seems to be looking for you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__20_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Expected O, but got Unknown
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Expected O, but got Unknown
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.QuestState = 14;
				SikaQuestPlayerSettlement.sikaQuestPlayerSettlement.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(1000);
				TextObject val8 = new TextObject("{=strSikaInformationMessage1104}Quest completed! You get 1000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val8).ToString(), Colors.Green));
			};
			_003C_003Ec._003C_003E9__20_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_enter_4", "AddSikaSettlementTraderDialog_enter_4", "close_window", "{=strTalkSikaSettlementTrader028}Ok, I see. Welcome to join us.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__20_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_trader");
			_003C_003Ec._003C_003E9__20_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementTraderDialog_common_1", "start", "AddSikaSettlementTraderDialog_common_2", "{=strTalkSikaSettlementTrader029}If you need anything, trade with me in the village.", (OnConditionDelegate)obj7, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementTraderDialog_common_2", "AddSikaSettlementTraderDialog_common_2", "close_window", "{=strTalkSikaSettlementTrader030}I see. see you later.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSettlementVillagerDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__21_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("sika_villager") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__21_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementVillagerDialog_1", "start", "AddSikaSettlementVillagerDialog_2", "{=strTalkSikaSettlementVillager001}Dear master, thank you for saving us.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementVillagerDialog_2", "AddSikaSettlementVillagerDialog_2", "close_window", "{=strTalkSikaSettlementVillager002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaElinVillagerDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__22_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("elin_villager") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("elf");
			_003C_003Ec._003C_003E9__22_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaElinVillagerDialog_1", "start", "AddSikaElinVillagerDialog_2", "{=strTalkSikaSettlementVillager003}Don't come closer,foreigner.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaElinVillagerDialog_2", "AddSikaElinVillagerDialog_2", "close_window", "{=strTalkSikaSettlementVillager002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSettlementBlueIceDialog(CampaignGameStarter campaignGameStarter)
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
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__23_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__23_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_1", "start", "AddSikaSettlementBlueIceDialog_2", "{=strTalkSikaSettlementBlueIce016}I don't want to talk to you.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 111, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_2", "AddSikaSettlementBlueIceDialog_2", "close_window", "{=strTalkSikaSettlementBlueIce017}Sorry.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__23_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 15;
			_003C_003Ec._003C_003E9__23_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_final_1", "start", "AddSikaSettlementBlueIceDialog_final_2", "{=strTalkSikaSettlementBlueIce018}I'm busy learning!", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_final_2", "AddSikaSettlementBlueIceDialog_final_2", "close_window", "{=strTalkSikaSettlementBlueIce019}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__23_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 0;
			_003C_003Ec._003C_003E9__23_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_quest_1", "start", "AddSikaSettlementBlueIceDialog_quest_2", "{=strTalkSikaSettlementBlueIce001}I don't want to talk to you.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_quest_2", "AddSikaSettlementBlueIceDialog_quest_2", "AddSikaSettlementBlueIceDialog_quest_3", "{=strTalkSikaSettlementBlueIce002}Why? Ardron what me to talk to you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_quest_3", "AddSikaSettlementBlueIceDialog_quest_3", "AddSikaSettlementBlueIceDialog_quest_4", "{=strTalkSikaSettlementBlueIce003}No, I just want to talk to anyone.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_quest_4", "AddSikaSettlementBlueIceDialog_quest_4", "AddSikaSettlementBlueIceDialog_quest_6", "{=strTalkSikaSettlementBlueIce004}If youare in trouble, just talk.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_quest_5", "AddSikaSettlementBlueIceDialog_quest_4", "AddSikaSettlementBlueIceDialog_quest_6", "{=strTalkSikaSettlementBlueIce005}Don't waste my time, I say 'talk'!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_quest_6", "AddSikaSettlementBlueIceDialog_quest_6", "AddSikaSettlementBlueIceDialog_quest_7", "{=strTalkSikaSettlementBlueIce006}No, I don't want to talk.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_quest_7", "AddSikaSettlementBlueIceDialog_quest_7", "AddSikaSettlementBlueIceDialog_quest_8", "{=strTalkSikaSettlementBlueIce007}You, are you alright?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_quest_8", "AddSikaSettlementBlueIceDialog_quest_8", "AddSikaSettlementBlueIceDialog_quest_9", "{=strTalkSikaSettlementBlueIce008}I don't want to talk.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__23_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				QuestBlueIce.questBlueIce.QuestState = 1;
				QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
			};
			_003C_003Ec._003C_003E9__23_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_quest_9", "AddSikaSettlementBlueIceDialog_quest_9", "close_window", "{=strTalkSikaSettlementBlueIce009}Icey? Icey! damn! she just repeating 'don't want to talk' again and again, seems like I must ask sally what happened to her.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj4, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__23_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 14;
			_003C_003Ec._003C_003E9__23_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_questend_1", "start", "AddSikaSettlementBlueIceDialog_questend_2", "{=strTalkSikaSettlementBlueIce010}Mastier? thank you, thank you for helping me, mom says they will always be with me.", (OnConditionDelegate)obj5, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_questend_2", "AddSikaSettlementBlueIceDialog_questend_2", "AddSikaSettlementBlueIceDialog_questend_4", "{=strTalkSikaSettlementBlueIce011}No thanks, I just done what I must done.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_questend_3", "AddSikaSettlementBlueIceDialog_questend_2", "AddSikaSettlementBlueIceDialog_questend_5", "{=strTalkSikaSettlementBlueIce012}Is 'master'! no thanks I just done what I must done.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_questend_4", "AddSikaSettlementBlueIceDialog_questend_4", "AddSikaSettlementBlueIceDialog_questend_6", "{=strTalkSikaSettlementBlueIce013}Okey, Mom said that we should try our best to help you, and Brother Ardron told me that he has collected some resources, and the master can use them at will!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementBlueIceDialog_questend_5", "AddSikaSettlementBlueIceDialog_questend_5", "AddSikaSettlementBlueIceDialog_questend_6", "{=strTalkSikaSettlementBlueIce014}Yes, master, Mom said that we should try our best to help master, and Brother Ardron told me that he has collected some resources, and the master can use them at will!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__23_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Expected O, but got Unknown
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Expected O, but got Unknown
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Expected O, but got Unknown
				TextObject val8 = new TextObject("{=strSikaInformationMessage028}It seems Icey's has greatly improved. hope she can recover.", (Dictionary<string, object>)null);
				TextObject val9 = new TextObject("{=strSikaInformationMessage029}Ardron sent some resources to you. You gained 200 stone, wood and food for each.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val8).ToString()), Colors.Green));
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val9).ToString()), Colors.Green));
				GameResourcesData.instance.PlayerRock += 200;
				GameResourcesData.instance.PlayerTree += 200;
				GameResourcesData.instance.PlayerFood += 200;
				QuestBlueIce.questBlueIce.QuestState = 15;
				QuestBlueIce.questBlueIce.SikaCompleteQuest();
			};
			_003C_003Ec._003C_003E9__23_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementBlueIceDialog_questend_6", "AddSikaSettlementBlueIceDialog_questend_6", "close_window", "{=strTalkSikaSettlementBlueIce015}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__23_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_questnight_girl") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__23_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementNightBlueIceDialog_1", "start", "AddSikaSettlementNightBlueIceDialog_2", "{=strTalkSikaSettlementBlueIce020}I don't think this is the right moment to talk.", (OnConditionDelegate)obj7, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementNightBlueIceDialog_2", "AddSikaSettlementNightBlueIceDialog_2", "close_window", "{=strTalkSikaSettlementBlueIce021}Sorry.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSettlementWarmNaiveDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected O, but got Unknown
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Expected O, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected O, but got Unknown
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__24_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__24_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_1", "start", "AddSikaSettlementWarmNaiveDialog_2", "{=strTalkSikaSettlementWarmNaive027}Hello, do you want to play with me?", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 111, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_2", "AddSikaSettlementWarmNaiveDialog_2", "close_window", "{=strTalkSikaSettlementWarmNaive028}Maybe next time.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__24_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 2;
			_003C_003Ec._003C_003E9__24_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_1", "start", "AddSikaSettlementWarmNaiveDialog_quest_2", "{=strTalkSikaSettlementWarmNaive001}Anything I can do for you? master.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_2", "AddSikaSettlementWarmNaiveDialog_quest_2", "AddSikaSettlementWarmNaiveDialog_quest_3", "{=strTalkSikaSettlementWarmNaive002}Hi little Navi, master need your help.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_3", "AddSikaSettlementWarmNaiveDialog_quest_3", "AddSikaSettlementWarmNaiveDialog_quest_4", "{=strTalkSikaSettlementWarmNaive003}No, little Navi can't help anyone.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_4", "AddSikaSettlementWarmNaiveDialog_quest_4", "AddSikaSettlementWarmNaiveDialog_quest_5", "{=strTalkSikaSettlementWarmNaive004}I heard that little Navi is the oracle of the village, And I am the lord of the village, so, can our little Navi offer his lord some help?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_5", "AddSikaSettlementWarmNaiveDialog_quest_5", "AddSikaSettlementWarmNaiveDialog_quest_6", "{=strTalkSikaSettlementWarmNaive005}Are you the person who saved us? I know it. I am pleasd to help you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_6", "AddSikaSettlementWarmNaiveDialog_quest_6", "AddSikaSettlementWarmNaiveDialog_quest_7", "{=strTalkSikaSettlementWarmNaive006}Great! do you know Icey? Sally told me her parents were returned to the gods and she looks very sad, and sally also told me you can help Icey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_7", "AddSikaSettlementWarmNaiveDialog_quest_7", "AddSikaSettlementWarmNaiveDialog_quest_8", "{=strTalkSikaSettlementWarmNaive007}I can help you, but Icey's parents are not returned nor dead.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_8", "AddSikaSettlementWarmNaiveDialog_quest_8", "AddSikaSettlementWarmNaiveDialog_quest_9", "{=strTalkSikaSettlementWarmNaive008}What?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_9", "AddSikaSettlementWarmNaiveDialog_quest_9", "AddSikaSettlementWarmNaiveDialog_quest_10", "{=strTalkSikaSettlementWarmNaive009}Elder Monnai told me don't tell Icey the truth. But if Icey don't believe her parents are not returned, I can't do anything for her.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_10", "AddSikaSettlementWarmNaiveDialog_quest_10", "AddSikaSettlementWarmNaiveDialog_quest_11", "{=strTalkSikaSettlementWarmNaive010}Do you mean they are not dead? What if Icey believes it? They are all gone, aren't they?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_11", "AddSikaSettlementWarmNaiveDialog_quest_11", "AddSikaSettlementWarmNaiveDialog_quest_12", "{=strTalkSikaSettlementWarmNaive011}Yes, they are not, they will live forever in our heart. Because they can't return, so they won't meet their true death.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_12", "AddSikaSettlementWarmNaiveDialog_quest_12", "AddSikaSettlementWarmNaiveDialog_quest_13", "{=strTalkSikaSettlementWarmNaive012}So, you mean we should make Icey believe her parents will live forever in her heart?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_13", "AddSikaSettlementWarmNaiveDialog_quest_13", "AddSikaSettlementWarmNaiveDialog_quest_14", "{=strTalkSikaSettlementWarmNaive013}No, I mean, I will summon them, and make Icey believe they are still alive.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_14", "AddSikaSettlementWarmNaiveDialog_quest_14", "AddSikaSettlementWarmNaiveDialog_quest_15", "{=strTalkSikaSettlementWarmNaive014}You want to revive them?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_15", "AddSikaSettlementWarmNaiveDialog_quest_15", "AddSikaSettlementWarmNaiveDialog_quest_16", "{=strTalkSikaSettlementWarmNaive015}No, just summon them. But But now I've lost an important relic my father gave me. I need to find it first.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_16", "AddSikaSettlementWarmNaiveDialog_quest_16", "AddSikaSettlementWarmNaiveDialog_quest_17", "{=strTalkSikaSettlementWarmNaive016}If only I could help you find it, right? So where can I find it?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_17", "AddSikaSettlementWarmNaiveDialog_quest_17", "AddSikaSettlementWarmNaiveDialog_quest_18", "{=strTalkSikaSettlementWarmNaive017}I can sense the relic escaped to the waterside, it's trying to hiding from me. That is a statue, with it I can help Icey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__24_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				QuestBlueIce.questBlueIce.QuestState = 3;
				QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
				SelfSettlementMission.AddSpawnItem3();
			};
			_003C_003Ec._003C_003E9__24_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_18", "AddSikaSettlementWarmNaiveDialog_quest_18", "close_window", "{=strTalkSikaSettlementWarmNaive018}(Escaped? a statue escaped?)Okey, I'll find it.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__24_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 4;
			_003C_003Ec._003C_003E9__24_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_continue_1", "start", "AddSikaSettlementWarmNaiveDialog_quest_continue_2", "{=strTalkSikaSettlementWarmNaive019}Have you found my statue?", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_continue_2", "AddSikaSettlementWarmNaiveDialog_quest_continue_2", "AddSikaSettlementWarmNaiveDialog_quest_continue_3", "{=strTalkSikaSettlementWarmNaive020}(You show the statue found in the river) Is this the statue you looking for.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_continue_3", "AddSikaSettlementWarmNaiveDialog_quest_continue_3", "AddSikaSettlementWarmNaiveDialog_quest_continue_4", "{=strTalkSikaSettlementWarmNaive021}Yes it is, I think you should keep it, it will help you in the future.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_continue_4", "AddSikaSettlementWarmNaiveDialog_quest_continue_4", "AddSikaSettlementWarmNaiveDialog_quest_continue_5", "{=strTalkSikaSettlementWarmNaive022}Help me in the future? but, you just told me we will use it to summon Icey's parents.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementWarmNaiveDialog_quest_continue_5", "AddSikaSettlementWarmNaiveDialog_quest_continue_5", "AddSikaSettlementWarmNaiveDialog_quest_continue_6", "{=strTalkSikaSettlementWarmNaive023}Yes, just bring it to me at night, Icey and I will wait you near the campfire you found the statue.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__24_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Expected O, but got Unknown
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Expected O, but got Unknown
				QuestBlueIce.questBlueIce.QuestState = 5;
				QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
				TextObject val9 = new TextObject("{=strSikaInformationMessage054}Navi asked you to bring the statue over at night, and it seems that the summoning ceremony can only be held at night.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val9).ToString()), Colors.Green));
			};
			_003C_003Ec._003C_003E9__24_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementWarmNaiveDialog_quest_continue_6", "AddSikaSettlementWarmNaiveDialog_quest_continue_6", "close_window", "{=strTalkSikaSettlementWarmNaive024}Understood.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__24_5;
		if (obj6 == null)
		{
			OnConditionDelegate val6 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_questnight_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__24_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementNightNaiveDialog_1", "start", "AddSikaSettlementNightNaiveDialog_2", "{=strTalkSikaSettlementWarmNaive025}I think we can leave.", (OnConditionDelegate)obj6, (OnConsequenceDelegate)null, 111, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementNightNaiveDialog_2", "AddSikaSettlementNightNaiveDialog_2", "close_window", "{=strTalkSikaSettlementWarmNaive026}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__24_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_questnight_boy") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 5;
			_003C_003Ec._003C_003E9__24_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementNightNaiveDialog_quest_1", "start", "AddSikaSettlementNightNaiveDialog_quest_2", "{=strTalkSikaSettlementWarmNaive029}Finally you come, give me the statue, I'll perform the ritual for Icey.", (OnConditionDelegate)obj7, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__24_7;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				QuestBlueIce.questBlueIce.QuestState = 6;
			};
			_003C_003Ec._003C_003E9__24_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementNightNaiveDialog_quest_2", "AddSikaSettlementNightNaiveDialog_quest_2", "close_window", "{=strTalkSikaSettlementWarmNaive030}Okey.(Navi took the statue, he cut Icey's hand with a knife, and dropped her blood on the statue.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj8, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSettlementSikaLeaveDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__25_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_sika_villager_betray") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement");
			_003C_003Ec._003C_003E9__25_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementSikaLeaveDialog_1", "start", "AddSikaSettlementSikaLeaveDialog_2", "{=strTalkSikaSettlementSikaLeave001}Nobody can protect us except ourselves.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 111, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementSikaLeaveDialog_2", "AddSikaSettlementSikaLeaveDialog_2", "close_window", "{=strTalkSikaSettlementSikaLeave002}Yes.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSettlementXiangDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected O, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected O, but got Unknown
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected O, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__26_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter");
			_003C_003Ec._003C_003E9__26_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_1", "start", "AddSikaSettlementXiangDialog_2", "{=strTalkSikaSettlementXiang024}I will protect the village. You can count on me!", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 111, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_2", "AddSikaSettlementXiangDialog_2", "close_window", "{=strTalkSikaSettlementXiang025}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__26_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 0;
			_003C_003Ec._003C_003E9__26_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_bandit_1", "start", "AddSikaSettlementXiangDialog_bandit_2", "{=strTalkSikaSettlementXiang001}Who? I'm resting. You want to die, do you?", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_bandit_2", "AddSikaSettlementXiangDialog_bandit_2", "AddSikaSettlementXiangDialog_bandit_3", "{=strTalkSikaSettlementXiang002}You are Xiang Chu Ba, right? I am the Lord of the nearby village. I hope I can get your help.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_bandit_3", "AddSikaSettlementXiangDialog_bandit_3", "AddSikaSettlementXiangDialog_bandit_4", "{=strTalkSikaSettlementXiang003}Ha ha ha, you really make me laugh. Since you came to me, don't you know my reputation? I like you lords and rich people best. I've been robbing for years. It's the first time that I saw prey coming to my door. Forget it. I'm in a good mood today. Just deliver me all the valuable you have and you can go.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_bandit_4", "AddSikaSettlementXiangDialog_bandit_4", "AddSikaSettlementXiangDialog_bandit_5", "{=strTalkSikaSettlementXiang004}In that case, you should be ready for surrender!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_bandit_5", "AddSikaSettlementXiangDialog_bandit_5", "AddSikaSettlementXiangDialog_bandit_6", "{=strTalkSikaSettlementXiang005}Wow, this's the first time I've met someone more crazy than me. Guys, charge!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_bandit_6", "AddSikaSettlementXiangDialog_bandit_6", "close_window", "{=strTalkSikaSettlementXiang006}Attack!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__26_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 1;
			_003C_003Ec._003C_003E9__26_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_afterbattle_1", "start", "AddSikaSettlementXiangDialog_afterbattle_2", "{=strTalkSikaSettlementXiang007}If I had bring my whole warband, today will be your last day. I didn't expect to die at the hands of a scum like you.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_afterbattle_2", "AddSikaSettlementXiangDialog_afterbattle_2", "AddSikaSettlementXiangDialog_afterbattle_3", "{=strTalkSikaSettlementXiang008}I'm not here to kill you. I just want you to help me protect my settlement.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_afterbattle_3", "AddSikaSettlementXiangDialog_afterbattle_3", "AddSikaSettlementXiangDialog_afterbattle_4", "{=strTalkSikaSettlementXiang009}Hahaha, today must be the funniest day for me. A nobleman asked a bandit for protect his land. Don't humiliate me any more. A man can be killed but not humiliated. Today, I admit defeat. Take my life.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_afterbattle_4", "AddSikaSettlementXiangDialog_afterbattle_4", "AddSikaSettlementXiangDialog_afterbattle_5", "{=strTalkSikaSettlementXiang010}... I really didn't come to take your life. If you don't believe me, I can let you go.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_afterbattle_5", "AddSikaSettlementXiangDialog_afterbattle_5", "AddSikaSettlementXiangDialog_afterbattle_6", "{=strTalkSikaSettlementXiang011}Let me go? If think you are strong enough, you can let me go. I will be back with my brothers, Then I will beat you to kneel on the ground and beg for your life.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_afterbattle_6", "AddSikaSettlementXiangDialog_afterbattle_6", "AddSikaSettlementXiangDialog_afterbattle_7", "{=strTalkSikaSettlementXiang012}I'll let you go now, but if you lose next time, you to join me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_afterbattle_7", "AddSikaSettlementXiangDialog_afterbattle_7", "AddSikaSettlementXiangDialog_afterbattle_8", "{=strTalkSikaSettlementXiang013}(you ordered someone to let him go) hahaha, you can't defeated me twice. You are really a strange man. I will spare your life next time. Just prepare the valuable things for me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__26_3;
		if (obj4 == null)
		{
			OnConsequenceDelegate val4 = delegate
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Expected O, but got Unknown
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Expected O, but got Unknown
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				CharacterObject val11 = CharacterObject.Find("story_village_protecter");
				if (MobileParty.MainParty.PrisonRoster.Contains(val11))
				{
					MobileParty.MainParty.PrisonRoster.RemoveTroop(val11, 1, default(UniqueTroopDescriptor), 0);
				}
				QuestBanditXiang.questBanditXiang.QuestState = 2;
				QuestBanditXiang.questBanditXiang.OnBlueIceQuestUpdated();
				TextObject val12 = new TextObject("{=strSikaInformationMessage048}This time you finally defeat Xiang and his army, now you should ask Lorin about your next step.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString()), Colors.Green));
			};
			_003C_003Ec._003C_003E9__26_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_afterbattle_8", "AddSikaSettlementXiangDialog_afterbattle_8", "close_window", "{=strTalkSikaSettlementXiang014}I'll be waiting for you.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj4, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__26_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 3;
			_003C_003Ec._003C_003E9__26_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_beforesettlement_1", "start", "AddSikaSettlementXiangDialog_beforesettlement_2", "{=strTalkSikaSettlementXiang015}I didn't expect you to dare to come out. It's not easy. See my powerful army, haven't you scared ? Hahaha, I'm not as kind as you. This time I want you to kneel before me.", (OnConditionDelegate)obj5, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_beforesettlement_2", "AddSikaSettlementXiangDialog_beforesettlement_2", "AddSikaSettlementXiangDialog_beforesettlement_4", "{=strTalkSikaSettlementXiang016}I didn't expect you to talk so much. If you are here for a fight, do it!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_beforesettlement_3", "AddSikaSettlementXiangDialog_beforesettlement_2", "AddSikaSettlementXiangDialog_beforesettlement_4", "{=strTalkSikaSettlementXiang017}I just want you to join us. Since a battle is inevitable, so be it!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_beforesettlement_4", "AddSikaSettlementXiangDialog_beforesettlement_4", "AddSikaSettlementXiangDialog_beforesettlement_5", "{=strTalkSikaSettlementXiang018}Charge!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj6 = _003C_003Ec._003C_003E9__26_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				if (GameStateManager.Current.ActiveState.IsMenuState)
				{
					GameMenu.SwitchToMenu("SikaVillageProtecterMenu");
				}
				else
				{
					GameMenu.ActivateGameMenu("SikaVillageProtecterMenu");
				}
			};
			_003C_003Ec._003C_003E9__26_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_beforesettlement_5", "AddSikaSettlementXiangDialog_beforesettlement_5", "close_window", "{=strTalkSikaSettlementXiang019}Attack!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj7 = _003C_003Ec._003C_003E9__26_6;
		if (obj7 == null)
		{
			OnConditionDelegate val7 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && QuestBanditXiang.questBanditXiang != null && QuestBanditXiang.questBanditXiang.QuestState == 4;
			_003C_003Ec._003C_003E9__26_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_aftersettlement_1", "start", "AddSikaSettlementXiangDialog_aftersettlement_2", "{=strTalkSikaSettlementXiang020}Hello my lord, Lorin has told me everything, you can count on me. As I still hold a breath, the Slavers won't proceed for one step.", (OnConditionDelegate)obj7, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_aftersettlement_2", "AddSikaSettlementXiangDialog_aftersettlement_2", "AddSikaSettlementXiangDialog_aftersettlement_3", "{=strTalkSikaSettlementXiang021}I trust you, you are welcome.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_aftersettlement_3", "AddSikaSettlementXiangDialog_aftersettlement_3", "AddSikaSettlementXiangDialog_aftersettlement_4", "{=strTalkSikaSettlementXiang022}Brother Lorin said that rank cannot be confused.My lord,if you doesn't mind, let's have a competition alone when we are free. I won't lose this time. lost to Lorin's strategy is not defeat. I'll finish what Lorin told me to do first.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj8 = _003C_003Ec._003C_003E9__26_7;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Expected O, but got Unknown
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Expected O, but got Unknown
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Expected O, but got Unknown
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b0: Expected O, but got Unknown
				//IL_00df: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
				QuestBanditXiang.questBanditXiang.QuestState = 5;
				QuestBanditXiang.questBanditXiang.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(2000);
				TextObject val11 = new TextObject("{=strSikaInformationMessage1105}Quest completed! You get 2000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val11).ToString(), Colors.Green));
				QuestWiseSage.questWiseSage.QuestState = 3;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
				GameMenu.ExitToLast();
				PlayerEncounter.EncounteredParty.MobileParty.RemoveParty();
				PlayerEncounter.LeaveEncounter = true;
				PlayerEncounter.Finish(true);
				TextObject val12 = new TextObject("{=strSikaInformationMessage049}Now you can make custom troop and troop tree in your settlement menu.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val12).ToString()), Colors.Green));
				CharacterObject val13 = CharacterObject.Find("story_village_protecter");
				if (MobileParty.MainParty.MemberRoster.Contains(val13))
				{
					MobileParty.MainParty.MemberRoster.RemoveTroop(val13, 1, default(UniqueTroopDescriptor), 0);
				}
			};
			_003C_003Ec._003C_003E9__26_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_aftersettlement_4", "AddSikaSettlementXiangDialog_aftersettlement_4", "close_window", "{=strTalkSikaSettlementXiang023}No problem. Practice makes perfect. I'll wait you.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj8, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj9 = _003C_003Ec._003C_003E9__26_8;
		if (obj9 == null)
		{
			OnConditionDelegate val9 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_village_protecter") && MobileParty.MainParty.CurrentSettlement != null && ((MBObjectBase)MobileParty.MainParty.CurrentSettlement).StringId.Contains("MySettlement") && QuestWiseSage.questWiseSage != null && QuestWiseSage.questWiseSage.QuestState == 3;
			_003C_003Ec._003C_003E9__26_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_settlementprotector_1", "start", "AddSikaSettlementXiangDialog_settlementprotector_2", "{=strTalkSikaSettlementXiang1001}My lord, you are back. I have arranged the task assigned to me by brother Lorin. Slaver regiment, I will make them pay the price! Lord, don't worry, I will protect brother Lorin and the village with my life. Everything will not happen again!", (OnConditionDelegate)obj9, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_settlementprotector_2", "AddSikaSettlementXiangDialog_settlementprotector_2", "AddSikaSettlementXiangDialog_settlementprotector_3", "{=strTalkSikaSettlementXiang1002}The second time?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaSettlementXiangDialog_settlementprotector_3", "AddSikaSettlementXiangDialog_settlementprotector_3", "AddSikaSettlementXiangDialog_settlementprotectort_4", "{=strTalkSikaSettlementXiang1003}My lord, brother Lorin is waiting for you in the Lord hall. I hope you can lead us to defeat the slaver regiment.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 121, (OnClickableConditionDelegate)null);
		object obj10 = _003C_003Ec._003C_003E9__26_9;
		if (obj10 == null)
		{
			OnConsequenceDelegate val10 = delegate
			{
				QuestWiseSage.questWiseSage.QuestState = 4;
				QuestWiseSage.questWiseSage.OnQuestSikaLordUpdated();
			};
			_003C_003Ec._003C_003E9__26_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddPlayerLine("AddSikaSettlementXiangDialog_settlementprotectort_4", "AddSikaSettlementXiangDialog_settlementprotectort_4", "close_window", "{=strTalkSikaSettlementXiang1004}I see.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj10, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaSpecialWitchDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__27_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch";
			_003C_003Ec._003C_003E9__27_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaWitchDialog_common_1", "start", "AddSikaWitchDialog_common_2", "{=strTalkSikaWitch1001}Outlander, you have got the answer you looking for.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_common_2", "AddSikaWitchDialog_common_2", "close_window", "{=strTalkSikaWitch1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__27_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 2;
			_003C_003Ec._003C_003E9__27_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaWitchDialog_meeting_1", "start", "AddSikaWitchDialog_meeting_2", "{=strTalkSikaWitch1101}It's been a long time since last time some one came here, so why are you here?", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_2", "AddSikaWitchDialog_meeting_2", "AddSikaWitchDialog_meeting_3", "{=strTalkSikaWitch1102}Hello, I heard that you have the ability to foresee the future, so I'm here to learn about my future.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchDialog_meeting_3", "AddSikaWitchDialog_meeting_3", "AddSikaWitchDialog_meeting_4", "{=strTalkSikaWitch1103}Hahaha, everyone come here to see their future. But, let an dim-sighted old hag to decide you future, don't you think this is not a good idea?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_4", "AddSikaWitchDialog_meeting_4", "AddSikaWitchDialog_meeting_6", "{=strTalkSikaWitch1104}I hope I can hear your guidance.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_5", "AddSikaWitchDialog_meeting_4", "AddSikaWitchDialog_meeting_6", "{=strTalkSikaWitch1105}No matter what happen, I will have my own choice.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchDialog_meeting_6", "AddSikaWitchDialog_meeting_6", "AddSikaWitchDialog_meeting_7", "{=strTalkSikaWitch1106}Let's see, Sikan? interesting. wait, you, you are the outlander! Seems like the time of change has come. Tell me, outlander? why are you here, in this land, your answer will decide your future.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_7", "AddSikaWitchDialog_meeting_7", "AddSikaWitchDialog_meeting_11", "{=strTalkSikaWitch1107}I'm here to dominate this world!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_8", "AddSikaWitchDialog_meeting_7", "AddSikaWitchDialog_meeting_11", "{=strTalkSikaWitch1108}I'm to save this world!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_9", "AddSikaWitchDialog_meeting_7", "AddSikaWitchDialog_meeting_11", "{=strTalkSikaWitch1109}I'm here to have fun in this world.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_10", "AddSikaWitchDialog_meeting_7", "AddSikaWitchDialog_meeting_11", "{=strTalkSikaWitch1110}I'm to bring destruction to this world.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchDialog_meeting_11", "AddSikaWitchDialog_meeting_11", "AddSikaWitchDialog_meeting_12", "{=strTalkSikaWitch1111}Hahaha, I know. Outlander, have you prepared to face your future?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_12", "AddSikaWitchDialog_meeting_12", "AddSikaWitchDialog_meeting_13", "{=strTalkSikaWitch1112}I'm ready.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchDialog_meeting_13", "AddSikaWitchDialog_meeting_13", "AddSikaWitchDialog_meeting_14", "{=strTalkSikaWitch1113}Close your eyes, the goddess of fate will lead you reveal your future!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__27_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				QuestMysteriousWitch.questMysteriousWitch.QuestState = 3;
				QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__27_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikaWitchDialog_meeting_14", "AddSikaWitchDialog_meeting_14", "close_window", "{=strTalkSikaWitch1114}(You close your eyes, suddenly you can't feel the weight of your body, and your consciousness faded)", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaWitchStudentDialog(CampaignGameStarter campaignGameStarter)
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
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__28_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice";
			_003C_003Ec._003C_003E9__28_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_common_1", "start", "AddSikaWitchStudentDialog_common_2", "{=strTalkWitchStudent1001}Then, let us begin our journey!", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 99, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_common_2", "AddSikaWitchStudentDialog_common_2", "close_window", "{=strTalkWitchStudent1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__28_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState < 6;
			_003C_003Ec._003C_003E9__28_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_common_3", "start", "AddSikaWitchStudentDialog_common_4", "{=strTalkWitchStudent1001}Then, let us begin our journey!", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 110, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_common_4", "AddSikaWitchStudentDialog_common_4", "close_window", "{=strTalkWitchStudent1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__28_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice" && MobileParty.MainParty.CurrentSettlement != null;
			_003C_003Ec._003C_003E9__28_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_common_5", "start", "AddSikaWitchStudentDialog_common_6", "{=strTalkWitchStudent1001}Then, let us begin our journey!", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_common_6", "AddSikaWitchStudentDialog_common_6", "close_window", "{=strTalkWitchStudent1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__28_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_witch_apprentice" && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 5;
			_003C_003Ec._003C_003E9__28_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_1", "start", "AddSikaWitchStudentDialog_meeting_2", "{=strTalkWitchStudent1101}You're awake! How are you? Is the enemy in the dream super handsome and powerful ?!", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_2", "AddSikaWitchStudentDialog_meeting_2", "AddSikaWitchStudentDialog_meeting_3", "{=strTalkWitchStudent1102}...in a dream? Did I just sleeping?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_3", "AddSikaWitchStudentDialog_meeting_3", "AddSikaWitchStudentDialog_meeting_4", "{=strTalkWitchStudent1103}Ah, I forgot to explain to you. Not sleeping, but experiencing what will happen in the future.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_4", "AddSikaWitchStudentDialog_meeting_4", "AddSikaWitchStudentDialog_meeting_5", "{=strTalkWitchStudent1104}...what will happen in the future.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_5", "AddSikaWitchStudentDialog_meeting_5", "AddSikaWitchStudentDialog_meeting_6", "{=strTalkWitchStudent1105}Yes, the teacher said that your future will be very complex. and the enemy you meet should be the most powerful so far. So what, is he super strong, and how tall is he?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_6", "AddSikaWitchStudentDialog_meeting_6", "AddSikaWitchStudentDialog_meeting_7", "{=strTalkWitchStudent1106}So, are these things inevitable?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_7", "AddSikaWitchStudentDialog_meeting_7", "AddSikaWitchStudentDialog_meeting_8", "{=strTalkWitchStudent1107}The teacher's ability is to take you to experience what may happen. The teacher said that the gear of fate rolls with the law of time, everything is possible, nothing is possible. So, what does he look like?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_8", "AddSikaWitchStudentDialog_meeting_8", "AddSikaWitchStudentDialog_meeting_9", "{=strTalkWitchStudent1108}I can't remember it very well… a set of blace armor? and who are you?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_9", "AddSikaWitchStudentDialog_meeting_9", "AddSikaWitchStudentDialog_meeting_10", "{=strTalkWitchStudent1109}Full body black armor, sounds cool! Ah, I forgot to introduce myself, hello, my name is Lotas, I am very happy to be your companion.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_10", "AddSikaWitchStudentDialog_meeting_10", "AddSikaWitchStudentDialog_meeting_12", "{=strTalkWitchStudent1110}Companion? I'm glad you can join me.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_11", "AddSikaWitchStudentDialog_meeting_10", "AddSikaWitchStudentDialog_meeting_12", "{=strTalkWitchStudent1111}Companion? I don't want a woman who worships the enemy to be my companion.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_12", "AddSikaWitchStudentDialog_meeting_12", "AddSikaWitchStudentDialog_meeting_13", "{=strTalkWitchStudent1112}Be sure to take me with you. My teacher said that if you want to change the future and find your own way, you will definitely need my help. Moreover, I tell you, I know a lot of things. I have studied with my teacher for many years.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_13", "AddSikaWitchStudentDialog_meeting_13", "AddSikaWitchStudentDialog_meeting_14", "{=strTalkWitchStudent1113}So can you also predict?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_14", "AddSikaWitchStudentDialog_meeting_14", "AddSikaWitchStudentDialog_meeting_15", "{=strTalkWitchStudent1114}.. I know how to treat wounds with herbs. Alas, let's start quickly. The teacher said that we should hurry to the territory of the Elin's nationality!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_15", "AddSikaWitchStudentDialog_meeting_15", "AddSikaWitchStudentDialog_meeting_16", "{=strTalkWitchStudent1115}The Elin's nationality?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikaWitchStudentDialog_meeting_16", "AddSikaWitchStudentDialog_meeting_16", "AddSikaWitchStudentDialog_meeting_17", "{=strTalkWitchStudent1116}Well, this thing is for you (she handed you a Bracelet), the teacher said that you will need this thing later. The teacher also said that if you want to get help to solve the immediate difficulties, you must go to the territory of the Elin's nationality. Now let's go on an adventure. The territory of the Elin's nationality is deep in the northwest forest of the mainland.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__28_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Invalid comparison between Unknown and I4
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Expected O, but got Unknown
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Expected O, but got Unknown
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ca: Expected O, but got Unknown
				//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00df: Expected O, but got Unknown
				//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
				CharacterObject val6 = CharacterObject.Find("story_witch_apprentice");
				if ((int)val6.HeroObject.Occupation != 3)
				{
					val6.HeroObject.SetNewOccupation((Occupation)3);
				}
				val6.HeroObject.ChangeState((CharacterStates)1);
				AddHeroToPartyAction.Apply(val6.HeroObject, MobileParty.MainParty, true);
				val6.HeroObject.Clan = Clan.PlayerClan;
				TextObject val7 = new TextObject("{=strSikaInformationMessage056}You see many scenes, although you don't understand their significance, but the last enemy in that dream is unforgettable. Elin? Another strange race. Now you have no other choice, you look at the Bracelet in your hand and think. You can only go to the forests in the northwest of the mainland to find the territory of the Elin race. Maybe you can get some answers there.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val7).ToString()), Colors.Green));
				QuestMysteriousWitch.questMysteriousWitch.QuestState = 6;
				QuestMysteriousWitch.questMysteriousWitch.OnSikaQuestUpdated();
				QuestMysteriousWitch.questMysteriousWitch.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(1000);
				TextObject val8 = new TextObject("{=strSikaInformationMessage1106}Quest completed! You get 1000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val8).ToString(), Colors.Green));
				QuestElinVillage.questElinVillage = new QuestElinVillage("QuestElinVillage1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestElinVillage.questElinVillage).StartQuest();
				QuestElinVillage.questElinVillage.QuestState = 1;
			};
			_003C_003Ec._003C_003E9__28_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSikaWitchStudentDialog_meeting_17", "AddSikaWitchStudentDialog_meeting_17", "close_window", "{=strTalkWitchStudent1117}OK, let's go. (northwest? I remember that the far north of the continent is an area covered with snow all the year round...)", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikastory_elin_scoutDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__29_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_scout";
			_003C_003Ec._003C_003E9__29_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialog_common_1", "start", "AddSikastory_elin_scoutDialog_common_2", "{=strTalkElinScout1101}If you have any questions about us, you can ask me.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialog_common_2", "AddSikastory_elin_scoutDialog_common_2", "close_window", "{=strTalkElinScout1102}good.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__29_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_scout" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 2;
			_003C_003Ec._003C_003E9__29_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialo_meeting_1", "start", "AddSikastory_elin_scoutDialo_meeting_2", "{=strTalkElinScout1201}Hurry! Go and save Princess Mele!", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialo_meeting_2", "AddSikastory_elin_scoutDialo_meeting_2", "AddSikastory_elin_scoutDialo_meeting_3", "{=strTalkElinScout1202}Princess Mele? (Lotas on the side explains to you that Melethvon is the princess of the Elin family)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialo_meeting_3", "AddSikastory_elin_scoutDialo_meeting_3", "AddSikastory_elin_scoutDialo_meeting_4", "{=strTalkElinScout1203}Yes, we came out to play and were found by the slaver group. They captured Princess Mele. If we don't go now, it will be too late.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialo_meeting_4", "AddSikastory_elin_scoutDialo_meeting_4", "AddSikastory_elin_scoutDialo_meeting_5", "{=strTalkElinScout1204}(Derian: the princess of the Elin clan come out to play without protection?) Where is she now?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialo_meeting_5", "AddSikastory_elin_scoutDialo_meeting_5", "AddSikastory_elin_scoutDialo_meeting_6", "{=strTalkElinScout1205}They should be near Mokebo city. We have to start quickly.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialo_meeting_6", "AddSikastory_elin_scoutDialo_meeting_6", "AddSikastory_elin_scoutDialo_meeting_7", "{=strTalkElinScout1206}Your body?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialo_meeting_7", "AddSikastory_elin_scoutDialo_meeting_7", "AddSikastory_elin_scoutDialo_meeting_8", "{=strTalkElinScout1207}It doesn't matter. Let's go quickly. As long as we save Princess Melethvon, the Elin family will try their best to repay you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__29_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_0092: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e4: Expected O, but got Unknown
				QuestElinVillage.questElinVillage.QuestState = 3;
				QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
				GameMenu.ExitToLast();
				CharacterObject val6 = CharacterObject.Find("story_slave_bandit_fighter");
				CharacterObject val7 = CharacterObject.Find("story_slave_bandit_rider");
				Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "slave_clan_mnr_01"));
				PartyTemplateObject defaultPartyTemplate = Extensions.GetRandomElement<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All).Culture.DefaultPartyTemplate;
				MobileParty val8 = SikaPartyComponent.CreateSikaParty("mobileparty_save_elin", randomElementInefficiently);
				val8.InitializeMobilePartyAtPosition(defaultPartyTemplate, new Vec2(212f, 747f), -1);
				val8.Party.MemberRoster.Clear();
				val8.Party.AddMember(val6, 20, 0);
				val8.Party.AddMember(val7, 20, 0);
				val8.SetCustomName(new TextObject("{=strQuestPartyName014}Slaver Invaders", (Dictionary<string, object>)null));
				val8.Ai.SetDoNotMakeNewDecisions(true);
				val8.SetMoveModeHold();
			};
			_003C_003Ec._003C_003E9__29_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialo_meeting_8", "AddSikastory_elin_scoutDialo_meeting_8", "close_window", "{=strTalkElinScout1208}OK, I see. Let's go.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__29_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_scout" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 6;
			_003C_003Ec._003C_003E9__29_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialo_village_1", "start", "AddSikastory_elin_scoutDialo_village_2", "{=strTalkElinScout1301}Here you are. Thank you very much for saving Princess Melethvon.", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialo_village_2", "AddSikastory_elin_scoutDialo_village_2", "AddSikastory_elin_scoutDialo_village_3", "{=strTalkElinScout1302}Do you know about this Bracelet?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSikastory_elin_scoutDialo_village_3", "AddSikastory_elin_scoutDialo_village_3", "AddSikastory_elin_scoutDialo_village_4", "{=strTalkElinScout1303}I have reported your matter to Queen Radruweel. The queen is waiting for you inside and she will answer it for you. In addition, thank you again for saving Princess Melethvon.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__29_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				QuestElinVillage.questElinVillage.QuestState = 7;
				QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__29_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSikastory_elin_scoutDialo_village_4", "AddSikastory_elin_scoutDialo_village_4", "close_window", "{=strTalkElinScout1304}Sure.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSika_elin_leader_daughter_Dialog(CampaignGameStarter campaignGameStarter)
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
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__30_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter";
			_003C_003Ec._003C_003E9__30_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughter_Dialog_common_1", "start", "AddSika_elin_leader_daughter_Dialog_common_2", "{=strTalkElinLeaderDaughter1001}Let's go on setting out.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 99, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughter_Dialog_common_2", "AddSika_elin_leader_daughter_Dialog_common_2", "close_window", "{=strTalkElinLeaderDaughter1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__30_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter" && QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState < 3;
			_003C_003Ec._003C_003E9__30_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughter_Dialog_common_3", "start", "AddSika_elin_leader_daughter_Dialog_common_4", "{=strTalkElinLeaderDaughter1001}Let's go on setting out.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 110, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughter_Dialog_common_4", "AddSika_elin_leader_daughter_Dialog_common_4", "close_window", "{=strTalkElinLeaderDaughter1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__30_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter" && MobileParty.MainParty.CurrentSettlement != null;
			_003C_003Ec._003C_003E9__30_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughter_Dialog_common_5", "start", "AddSika_elin_leader_daughter_Dialog_common_6", "{=strTalkElinLeaderDaughter1001}Let's go on setting out.", (OnConditionDelegate)obj3, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughter_Dialog_common_6", "AddSika_elin_leader_daughter_Dialog_common_6", "close_window", "{=strTalkElinLeaderDaughter1002}Okey.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__30_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader_daughter" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 4;
			_003C_003Ec._003C_003E9__30_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughterDialog_meeting_1", "start", "AddSika_elin_leader_daughterDialog_meeting_2", "{=strTalkElinLeaderDaughter1101}Geliran! You finally came to save me. I'm boring to death.", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughterDialog_meeting_2", "AddSika_elin_leader_daughterDialog_meeting_2", "AddSika_elin_leader_daughterDialog_meeting_3", "{=strTalkElinLeaderDaughter1102}Are you all right?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughterDialog_meeting_3", "AddSika_elin_leader_daughterDialog_meeting_3", "AddSika_elin_leader_daughterDialog_meeting_4", "{=strTalkElinLeaderDaughter1103}Geliran, Who are they?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughterDialog_meeting_4", "AddSika_elin_leader_daughterDialog_meeting_4", "AddSika_elin_leader_daughterDialog_meeting_5", "{=strTalkElinLeaderDaughter1104}(Geliran: Princess, I met them on my way here. They helped me. They saved you.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughterDialog_meeting_5", "AddSika_elin_leader_daughterDialog_meeting_5", "AddSika_elin_leader_daughterDialog_meeting_6", "{=strTalkElinLeaderDaughter1105}I see. You can go back to my mother and she will pay you handsomely... Huh? Are you not Wulltenese?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughterDialog_meeting_6", "AddSika_elin_leader_daughterDialog_meeting_6", "AddSika_elin_leader_daughterDialog_meeting_7", "{=strTalkElinLeaderDaughter1106}Yes, I from another continet.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughterDialog_meeting_7", "AddSika_elin_leader_daughterDialog_meeting_7", "AddSika_elin_leader_daughterDialog_meeting_8", "{=strTalkElinLeaderDaughter1107}Outlander? really? so you come for adventure? wow, you must experienced many exciting stories.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughterDialog_meeting_8", "AddSika_elin_leader_daughterDialog_meeting_8", "AddSika_elin_leader_daughterDialog_meeting_9", "{=strTalkElinLeaderDaughter1108}... (Geliran: Princess, we should go back.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughterDialog_meeting_9", "AddSika_elin_leader_daughterDialog_meeting_9", "AddSika_elin_leader_daughterDialog_meeting_10", "{=strTalkElinLeaderDaughter1109}Foreigner, are you still going to explore? How about I accompany you? I'm the most powerful shooter of the Elin race. Where are you going next? Let's travel all over the mainland together, hahaha~~", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughterDialog_meeting_10", "AddSika_elin_leader_daughterDialog_meeting_10", "AddSika_elin_leader_daughterDialog_meeting_11", "{=strTalkElinLeaderDaughter1110}We want to go to the territory of the Elin. Do you have any way? (you remember the Bracelet Lotas gave you. You take out the Bracelet and show it to Melethvon.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leader_daughterDialog_meeting_11", "AddSika_elin_leader_daughterDialog_meeting_11", "AddSika_elin_leader_daughterDialog_meeting_12", "{=strTalkElinLeaderDaughter1111}(when Melethvon's eyes touched the Bracelet in your hand, her eyes suddenly became calm and clear) Geliran, we're back. Foreigner, thank you for saving me. Go to the territory of the Elin race, and I will take you in.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__30_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Expected O, but got Unknown
				TextObject val6 = new TextObject("{=strSikaInformationMessage057}Elin's princess Melethvon decided to take you into the Elin territory, it's time to go to the Elin territory in the northwest forest.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val6).ToString()), Colors.Green));
				QuestElinVillage.questElinVillage.QuestState = 5;
				QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__30_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSika_elin_leader_daughterDialog_meeting_12", "AddSika_elin_leader_daughterDialog_meeting_12", "close_window", "{=strTalkElinLeaderDaughter1112}(Derian is thinking about something thoughtfully.) OK, let's go.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSika_elin_leaderDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected O, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected O, but got Unknown
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__31_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader";
			_003C_003Ec._003C_003E9__31_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_common_1", "start", "AddSika_elin_leaderDialog_common_2", "{=strTalkElinLeader1001}The Elin people welcome you, foreigner.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_common_2", "AddSika_elin_leaderDialog_common_2", "close_window", "{=strTalkElinLeader1002}Thank you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj2 = _003C_003Ec._003C_003E9__31_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader" && QuestElinVillage.questElinVillage != null && QuestElinVillage.questElinVillage.QuestState == 7;
			_003C_003Ec._003C_003E9__31_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_1", "start", "AddSika_elin_leaderDialog_meeting_2", "{=strTalkElinLeader1101}Here you come, foreigner, The Child of Fate. I know your story. Thank you so much for saving my daughter.", (OnConditionDelegate)obj2, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_2", "AddSika_elin_leaderDialog_meeting_2", "AddSika_elin_leaderDialog_meeting_3", "{=strTalkElinLeader1102}Yes, I saved Princess Melethvon from the slavers. I want to...", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_3", "AddSika_elin_leaderDialog_meeting_3", "AddSika_elin_leaderDialog_meeting_4", "{=strTalkElinLeader1103}(she interrupts you) I know the reason why you came here. (she points to Lotas) her teacher has told me. Can you show me that Bracelet first?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_4", "AddSika_elin_leaderDialog_meeting_4", "AddSika_elin_leaderDialog_meeting_5", "{=strTalkElinLeader1104}(You show her the Bracelet.)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_5", "AddSika_elin_leaderDialog_meeting_5", "AddSika_elin_leaderDialog_meeting_6", "{=strTalkElinLeader1105}Yes, but you can put it away for now. The Elins are not interestd in anything except our home.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_6", "AddSika_elin_leaderDialog_meeting_6", "AddSika_elin_leaderDialog_meeting_7", "{=strTalkElinLeader1106}The Slavers kidnapped your daughter, If it's not us she will be sell as a slave.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_7", "AddSika_elin_leaderDialog_meeting_7", "AddSika_elin_leaderDialog_meeting_8", "{=strTalkElinLeader1107}It's her choice and she must face the consquence.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_8", "AddSika_elin_leaderDialog_meeting_8", "AddSika_elin_leaderDialog_meeting_9", "{=strTalkElinLeader1108}(Millieswen : Mom…)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_9", "AddSika_elin_leaderDialog_meeting_9", "AddSika_elin_leaderDialog_meeting_10", "{=strTalkElinLeader1109}(she ignores Melethvon) Foreigner, the slavers is not the only threat to this continent. We are very willing to help you, but we also have our problems.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_10", "AddSika_elin_leaderDialog_meeting_10", "AddSika_elin_leaderDialog_meeting_11", "{=strTalkElinLeader1110}Your problem? I heard you have been living here for a long time.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_11", "AddSika_elin_leaderDialog_meeting_11", "AddSika_elin_leaderDialog_meeting_12", "{=strTalkElinLeader1111}Yes, but do you know why?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_12", "AddSika_elin_leaderDialog_meeting_12", "AddSika_elin_leaderDialog_meeting_13", "{=strTalkElinLeader1112}No.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_13", "AddSika_elin_leaderDialog_meeting_13", "AddSika_elin_leaderDialog_meeting_14", "{=strTalkElinLeader1113}A long time ago, the Elin race was also a powerful force in the world. Until the arrival of the devour demons, we had a long war with them, but they kept landing from a void. In order to prevent them from invading the mainland, we have been guarding here for generations.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_14", "AddSika_elin_leaderDialog_meeting_14", "AddSika_elin_leaderDialog_meeting_15", "{=strTalkElinLeader1114}It was so.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_15", "AddSika_elin_leaderDialog_meeting_15", "AddSika_elin_leaderDialog_meeting_16", "{=strTalkElinLeader1115}If you are willing to help us, we can help you, not only to resist the slavers, but to become a true ally.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_16", "AddSika_elin_leaderDialog_meeting_16", "AddSika_elin_leaderDialog_meeting_17", "{=strTalkElinLeader1116}Of course, if I can, I'm willing to help you. But how can I help you? (Lotas lets you look at the Bracelet on your hand)", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_17", "AddSika_elin_leaderDialog_meeting_17", "AddSika_elin_leaderDialog_meeting_18", "{=strTalkElinLeader1117}Yes, that Bracelet is an Elin artifact, it can offer you protection against the hostile energy and let you enter the land of banished.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_18", "AddSika_elin_leaderDialog_meeting_18", "AddSika_elin_leaderDialog_meeting_19", "{=strTalkElinLeader1118}Land of banished?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_19", "AddSika_elin_leaderDialog_meeting_19", "AddSika_elin_leaderDialog_meeting_20", "{=strTalkElinLeader1119}Yes, the land of banished, the land of the Night-lurked devil. The land of banished is a place full of death energy, which weaken the Night-lurk devil, that offer you a chance to defeat them. If you can enter the land of banished and weaken them, we will have more strengrth to help you.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_20", "AddSika_elin_leaderDialog_meeting_20", "AddSika_elin_leaderDialog_meeting_21", "{=strTalkElinLeader1120}I know, so what shall I do?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_meeting_21", "AddSika_elin_leaderDialog_meeting_21", "AddSika_elin_leaderDialog_meeting_22", "{=strTalkElinLeader1121}When you are ready, I will perform a ritual. Through the ritual and my spell, the Bracelet will teleport you into the land of banished.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj3 = _003C_003Ec._003C_003E9__31_2;
		if (obj3 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Expected O, but got Unknown
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Expected O, but got Unknown
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				QuestElinVillage.questElinVillage.QuestState = 8;
				QuestElinVillage.questElinVillage.OnSikaQuestUpdated();
				QuestElinVillage.questElinVillage.SikaCompleteQuest();
				Hero.MainHero.ChangeHeroGold(3000);
				TextObject val6 = new TextObject("{=strSikaInformationMessage1107}Quest completed! You get 3000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
				QuestBanishLand.questBanishLand = new QuestBanishLand("QuestBanishLand1", CharacterObject.OneToOneConversationCharacter.HeroObject, CampaignTime.YearsFromNow(100f), 2000);
				((QuestBase)QuestBanishLand.questBanishLand).StartQuest();
				QuestBanishLand.questBanishLand.QuestState = 1;
			};
			_003C_003Ec._003C_003E9__31_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_meeting_22", "AddSika_elin_leaderDialog_meeting_22", "close_window", "{=strTalkElinLeader1122}I'm ready.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj3, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		object obj4 = _003C_003Ec._003C_003E9__31_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId == "story_elin_leader" && QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState == 2;
			_003C_003Ec._003C_003E9__31_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_after_1", "start", "AddSika_elin_leaderDialog_after_2", "{=strTalkElinLeader1201}You come back, how do you feel now? anything unusual? Is it going well?", (OnConditionDelegate)obj4, (OnConsequenceDelegate)null, 200, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_after_2", "AddSika_elin_leaderDialog_after_2", "AddSika_elin_leaderDialog_after_3", "{=strTalkElinLeader1202}Nothing unusual about my self, but those devil are more powerful than I except.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_after_3", "AddSika_elin_leaderDialog_after_3", "AddSika_elin_leaderDialog_after_4", "{=strTalkElinLeader1203}Yes, maybe they start to adapt the environment of the land of the banished as the time gose by. But, anyway, you done a great favor to us. child of the fate.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_after_4", "AddSika_elin_leaderDialog_after_4", "AddSika_elin_leaderDialog_after_5", "{=strTalkElinLeader1204}So, can I except your help now?", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_after_5", "AddSika_elin_leaderDialog_after_5", "AddSika_elin_leaderDialog_after_6", "{=strTalkElinLeader1205}The number of those devil is over Overwhelmingly big, the Bracelet can recharege itself every week, which means you can enter the land of the banished regularly. You can Use the ring and the spell I taught you near any town to enter the land of the banished.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_after_6", "AddSika_elin_leaderDialog_after_6", "AddSika_elin_leaderDialog_after_7", "{=strTalkElinLeader1206}Understood.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
		campaignGameStarter.AddDialogLine("AddSika_elin_leaderDialog_after_7", "AddSika_elin_leaderDialog_after_7", "AddSika_elin_leaderDialog_after_8", "{=strTalkElinLeader1207}As your reward, I queen of the Elin, offically decleard, princess Millieswen is now banished from our society and will no longer treated as a member of our race, because she Left the Sacred land without my permisssion. But, I allow her enter the Elin lands. Outlander I must apologize because we still need to stay here and protect this place from the devils. But I will send scouts to protect your settlement, If there's an invasion, you can except our reinforcements.", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null);
		object obj5 = _003C_003Ec._003C_003E9__31_4;
		if (obj5 == null)
		{
			OnConsequenceDelegate val5 = delegate
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Invalid comparison between Unknown and I4
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Expected O, but got Unknown
				//IL_0087: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0096: Expected O, but got Unknown
				Mission.Current.EndMission();
				CharacterObject val6 = CharacterObject.Find("story_elin_leader_daughter");
				if ((int)val6.HeroObject.Occupation != 3)
				{
					val6.HeroObject.SetNewOccupation((Occupation)3);
				}
				val6.HeroObject.ChangeState((CharacterStates)1);
				AddHeroToPartyAction.Apply(val6.HeroObject, MobileParty.MainParty, true);
				val6.HeroObject.Clan = Clan.PlayerClan;
				TextObject val7 = new TextObject("{=strSikaInformationMessage058}Elin's princess Melethvon was expelled from Elin and officially joined your party. Now, in the menu of any city, the option to enter the State of Banishment is enabled. After Bracelet recovers energy every week, you can enter the State of Banishment.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val7).ToString()), Colors.Green));
				QuestBanishLand.questBanishLand.QuestState = 3;
				QuestBanishLand.questBanishLand.OnSikaQuestUpdated();
			};
			_003C_003Ec._003C_003E9__31_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddPlayerLine("AddSika_elin_leaderDialog_after_8", "AddSika_elin_leaderDialog_after_8", "close_window", "{=strTalkElinLeader1208}Thanks for your help.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj5, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	private void AddSikaNormalSikaLeaveDialog(CampaignGameStarter campaignGameStarter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__32_0;
		if (obj == null)
		{
			OnConditionDelegate val = () => CharacterObject.OneToOneConversationCharacter != null && ((MBObjectBase)CharacterObject.OneToOneConversationCharacter).StringId.Contains("story_slave_send_cap");
			_003C_003Ec._003C_003E9__32_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddDialogLine("AddSikaNormalSikaLeaveDialog_1", "start", "AddSikaNormalSikaLeaveDialog_2", "{=strTalkSlaveLeader005}Who are you? We are from Slaver.", (OnConditionDelegate)obj, (OnConsequenceDelegate)null, 111, (OnClickableConditionDelegate)null);
		campaignGameStarter.AddPlayerLine("AddSikaNormalSikaLeaveDialog_2", "AddSikaNormalSikaLeaveDialog_2", "close_window", "{=strTalkSlaveLeader006}So what, Charge!", (OnConditionDelegate)null, (OnConsequenceDelegate)null, 101, (OnClickableConditionDelegate)null, (OnPersuasionOptionDelegate)null);
	}

	public void AddSlaveLeaderAmbushMenu(CampaignGameStarter campaignGameStarter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0051: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00e6: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_017b: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0210: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_0261: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected O, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_02f6: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_0327: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected O, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected O, but got Unknown
		//IL_0378: Expected O, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected O, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected O, but got Unknown
		//IL_03c9: Expected O, but got Unknown
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected O, but got Unknown
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected O, but got Unknown
		//IL_041a: Expected O, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected O, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected O, but got Unknown
		//IL_046b: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Expected O, but got Unknown
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected O, but got Unknown
		//IL_04bc: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected O, but got Unknown
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected O, but got Unknown
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Expected O, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Expected O, but got Unknown
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Expected O, but got Unknown
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Expected O, but got Unknown
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Expected O, but got Unknown
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected O, but got Unknown
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Expected O, but got Unknown
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Expected O, but got Unknown
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Expected O, but got Unknown
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Expected O, but got Unknown
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Expected O, but got Unknown
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Expected O, but got Unknown
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Expected O, but got Unknown
		//IL_07ec: Expected O, but got Unknown
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Expected O, but got Unknown
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Expected O, but got Unknown
		//IL_083d: Expected O, but got Unknown
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Expected O, but got Unknown
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Expected O, but got Unknown
		//IL_088e: Expected O, but got Unknown
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Expected O, but got Unknown
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Expected O, but got Unknown
		//IL_08df: Expected O, but got Unknown
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Expected O, but got Unknown
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Expected O, but got Unknown
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Expected O, but got Unknown
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Expected O, but got Unknown
		//IL_0974: Expected O, but got Unknown
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Expected O, but got Unknown
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Expected O, but got Unknown
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Expected O, but got Unknown
		campaignGameStarter.AddGameMenu("SikaBanditParty", "{=strQuestMenu001}You sneak around the enemy camp with your troops. Looks like the patrol around the camp haven't notice you for now, It's the right moment to strke!", new OnInitDelegate(game_menu_encounter_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaBanditParty", "attack", "{=strQuestMenu002}Start battle!", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(game_menu_encounter_attack_on_consequence), false, -1, false);
		object obj = _003C_003Ec._003C_003E9__33_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__33_0 = val;
			obj = (object)val;
		}
		campaignGameStarter.AddGameMenuOption("SikaBanditParty", "leave", "{=strQuestMenu003}Leave for now.", (OnConditionDelegate)obj, new OnConsequenceDelegate(MenuHelper.EncounterLeaveConsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("SikaBanditLeaderParty", "{=strQuestMenu004}You clear the enemy near the camp. Vilken tell you If you are ready, You can launch an attack to the bandits attacked you that night.", new OnInitDelegate(game_menu_encounter_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaBanditLeaderParty", "attack", "{=strQuestMenu005}Attack!", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(game_menu_encounter_attack_on_consequence), false, -1, false);
		object obj2 = _003C_003Ec._003C_003E9__33_1;
		if (obj2 == null)
		{
			OnConditionDelegate val2 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__33_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameStarter.AddGameMenuOption("SikaBanditLeaderParty", "leave", "{=strQuestMenu006}Leave for now.", (OnConditionDelegate)obj2, new OnConsequenceDelegate(MenuHelper.EncounterLeaveConsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("SlaveBanditFighter", "{=strQuestMenu007}You and Sally found the camp of the slavers, seems like they are holding their prisoners here. This is an important outpost for the slavers, you noticed many soliders and guards are moving in the camp, this will be tough.", new OnInitDelegate(game_menu_encounter_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SlaveBanditFighter", "attack", "{=strQuestMenu008}Attack!", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(game_menu_encounter_attack_on_consequence), false, -1, false);
		object obj3 = _003C_003Ec._003C_003E9__33_2;
		if (obj3 == null)
		{
			OnConditionDelegate val3 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__33_2 = val3;
			obj3 = (object)val3;
		}
		campaignGameStarter.AddGameMenuOption("SlaveBanditFighter", "leave", "{=strQuestMenu009}Leave for now.", (OnConditionDelegate)obj3, new OnConsequenceDelegate(MenuHelper.EncounterLeaveConsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("SlaveLeaderAmbush", "{=strQuestMenu010}You are ambushed! slavers everywhere, you must fight!", new OnInitDelegate(game_menu_encounter_on_init_speicallose), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SlaveLeaderAmbush", "attack", "{=strQuestMenu011}Fight for your life!", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(after_slaveleader_attack_on_consequence), false, -1, false);
		campaignGameStarter.AddGameMenu("TraderSlaveChaser", "{=strQuestMenu012}You followed Derian out of the tavern. Derian seemed to walk along the street with you casually. In fact, he observed every movement around. After turn two corners, you also obviously feel that someone is following you. Derian motioned you to follow him. Just as you two walked into the market, a child suddenly scattered a bucket of fruit on the ground in front of you.", new OnInitDelegate(game_menu_encounter_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("TraderSlaveChaser", "attack", "{=strQuestMenu013}Fight!", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(game_menu_encounter_attack_on_consequence), false, -1, false);
		object obj4 = _003C_003Ec._003C_003E9__33_3;
		if (obj4 == null)
		{
			OnConditionDelegate val4 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__33_3 = val4;
			obj4 = (object)val4;
		}
		campaignGameStarter.AddGameMenuOption("TraderSlaveChaser", "leave", "{=strQuestMenu014}Leave for now.", (OnConditionDelegate)obj4, new OnConsequenceDelegate(MenuHelper.EncounterLeaveConsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("SikaKnightAccident", "{=strQuestMenu015}You followed Derian out of the tavern. Derian seemed to walk along the street with you casually. In fact, he observed every movement around. After turn two corners, you also obviously feel that someone is following you. Derian motioned you to follow him. Just as you two walked into the market, a child suddenly scattered a bucket of fruit on the ground in front of you.", new OnInitDelegate(InitGameMenuEmpty), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaKnightAccident", "attack1", "{=strQuestMenu016}Give Derian a signal, let him examine what happened.", new OnConditionDelegate(SikaKnightAmbushChoice1), new OnConsequenceDelegate(SikaKnightAmbushDecision1), false, -1, false);
		campaignGameStarter.AddGameMenuOption("SikaKnightAccident", "attack2", "{=strQuestMenu017}Help the kid to pick up the fruits.", new OnConditionDelegate(SikaKnightAmbushChoice2), new OnConsequenceDelegate(SikaKnightAmbushDecision2), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaKnightAmbush1", "{=strQuestMenu018}Derian nodded to you silently, and seemed to walk towards the scattered fruits on the ground with ease. His cold eyes revealed his real state at the moment, like a flying eagle, looking around at everything. Derian bent down and picked up two apples and oranges. Nothing happened. Just as he bent down to pick up the third fruit, a figure flashed out and stab him with a dagger. Derian had already made preparations. He blocked the attack with the apple in his hand. Before the figure pulled out the stucked dagger , Derian drew the dagger from his waist with his right hand, stab it into the attacker's throat. The people around immediately scattered and fled. You run to Derian and ask If he was hurt. Derian raises the apple with attacker's dagger. Then he signals you to prepare for a fight. The people who follow him have come.", new OnInitDelegate(SikaKnight_encounter_on_init), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaKnightAmbush1", "attack", "{=strQuestMenu019}Fight!", new OnConditionDelegate(SikaKnight_encounter_attack_on_condition), new OnConsequenceDelegate(SikaKnight_encounter_attack_on_consequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaKnightAmbush2", "{=strQuestMenu020}You look around and there seems to be nothing abnormal. You carefully pick up a few fruits in front of you. Just as you bent down to pick up an orange, a figure suddenly flashed out of the shadow. Even if you were ready, his dagger stabbed you on your left shoulder. You also drew out a dagger from your waist with your right hand, and stab it into his neck. Derian rushed to you. His looks a little worried, but he told you not to mind the dagger on your left shoulder for now. More attackers appeared!", new OnInitDelegate(SikaKnight_encounter_on_init), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaKnightAmbush2", "attack", "{=strQuestMenu019}Fight!", new OnConditionDelegate(SikaKnight_encounter_attack_on_condition), new OnConsequenceDelegate(SikaKnight_encounter_attack_on_consequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaKnightAfterAmbush1", "{=strQuestMenu021}You managed to defeat all the attackers with the help of Derian. You thanked him and told him your purpose and wish he can answer your question about the letter.", new OnInitDelegate(InitGameMenuEmpty), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaKnightAfterAmbush1", "continue", "{=strQuestMenu022}Continue.", new OnConditionDelegate(SikaKnightAmbushChoice1), new OnConsequenceDelegate(SikaKnightAfterAmbushconsequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaKnightAfterAmbush2", "{=strQuestMenu023}You were knocked out by the attackers, but Derian finally defeated them. After a while, you woke up. After that, you expressed your intention to Derian and hoped that he could answer your questions about this letter and help the sikans.", new OnInitDelegate(InitGameMenuEmpty), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaKnightAfterAmbush2", "continue", "{=strQuestMenu024}Continue.", new OnConditionDelegate(SikaKnightAmbushChoice1), new OnConsequenceDelegate(SikaKnightAfterAmbushconsequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaKnightKilling", "{=strQuestMenu025}You followed Derian through the city, through an alley, and came to a place surrounded by houses. Derian came to the only door. He knocked on the door according to a specific rhythm. You remember it down in your heart. There was no response. You and Derian looked at each other, and then saw that the door handle seemed to be askew. Derian pushed it gently, and the door opened. He rushed in.", new OnInitDelegate(InitGameMenuEmpty), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaKnightKilling", "continue", "{=strQuestMenu026}Get in.", new OnConditionDelegate(SikaKnightAmbushChoice1), new OnConsequenceDelegate(SikaKnightKillingconsequence), false, -1, false);
		object obj5 = _003C_003Ec._003C_003E9__33_4;
		if (obj5 == null)
		{
			OnConditionDelegate val5 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 6;
			};
			_003C_003Ec._003C_003E9__33_4 = val5;
			obj5 = (object)val5;
		}
		campaignGameStarter.AddGameMenuOption("SikaKnightKilling", "leave", "{=strQuestMenu027}Leave.", (OnConditionDelegate)obj5, new OnConsequenceDelegate(SikaKnightAccidentconsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("SikaVillageProtecterMenu", "{=strQuestMenu028}Xiang's army is out of sight. Even so, you can only follow Lorin's plan. hope his plan will work.", (OnInitDelegate)null, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj6 = _003C_003Ec._003C_003E9__33_5;
		if (obj6 == null)
		{
			OnConsequenceDelegate val6 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu030}As you charged fearlessly, the enemy troops easily surrounded your men. Instead of taking your men's lives, they asked for ransom. Facing the enemy, you could only attack again. Lost 1000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu");
			};
			_003C_003Ec._003C_003E9__33_5 = val6;
			obj6 = (object)val6;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu", "SikaVillageProtecterMenu_1", "{=strQuestMenu029}You decide to charge Xiang's troops fearlessly.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj6, false, -1, false);
		object obj7 = _003C_003Ec._003C_003E9__33_6;
		if (obj7 == null)
		{
			OnConsequenceDelegate val7 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				TextObject val18 = new TextObject("{=strQuestMenu032}In the face of a large number of enemies, even if you do not charge in, your attack will not have a good effect.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu2");
			};
			_003C_003Ec._003C_003E9__33_6 = val7;
			obj7 = (object)val7;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu", "SikaVillageProtecterMenu_2", "{=strQuestMenu031}You decide to attack and ready to retreat at any time.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj7, false, -1, false);
		object obj8 = _003C_003Ec._003C_003E9__33_7;
		if (obj8 == null)
		{
			OnConsequenceDelegate val8 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu034}With your unplanned attack, the enemy's large forces easily surrounded your men. Instead of taking your men's lives, they asked for a ransom. Facing the enemy,you could only attack again. Lost 1000 dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu");
			};
			_003C_003Ec._003C_003E9__33_7 = val8;
			obj8 = (object)val8;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu", "SikaVillageProtecterMenu_3", "{=strQuestMenu033}You decide to attack without plan.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj8, false, -1, false);
		campaignGameStarter.AddGameMenu("SikaVillageProtecterMenu2", "{=strQuestMenu035}There are too many of Xiang's troops, your attack has no effect. what is your next step?", (OnInitDelegate)null, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj9 = _003C_003Ec._003C_003E9__33_8;
		if (obj9 == null)
		{
			OnConsequenceDelegate val9 = delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected O, but got Unknown
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected O, but got Unknown
				TextObject val18 = new TextObject("{=strQuestMenu037}Your retreat immediately provoked their pursuit.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
			};
			_003C_003Ec._003C_003E9__33_8 = val9;
			obj9 = (object)val9;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu2", "SikaVillageProtecterMenu2_1", "{=strQuestMenu036}Retreat Now!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj9, false, -1, false);
		object obj10 = _003C_003Ec._003C_003E9__33_9;
		if (obj10 == null)
		{
			OnConsequenceDelegate val10 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu039}In this situation, continuing to attack will only lead to your men being captured. You have to pay ransom. Lost 1000 Dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu2");
			};
			_003C_003Ec._003C_003E9__33_9 = val10;
			obj10 = (object)val10;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu2", "SikaVillageProtecterMenu2_2", "{=strQuestMenu038}Keep attacking!", (OnConditionDelegate)null, (OnConsequenceDelegate)obj10, false, -1, false);
		object obj11 = _003C_003Ec._003C_003E9__33_10;
		if (obj11 == null)
		{
			OnConsequenceDelegate val11 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu041}In this situation, maintaining  defense  will only lead to your men being captured. You have to pay ransom. Lost 1000 Dinars.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu2");
			};
			_003C_003Ec._003C_003E9__33_10 = val11;
			obj11 = (object)val11;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu2", "SikaVillageProtecterMenu2_3", "{=strQuestMenu040}Hold the line.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj11, false, -1, false);
		campaignGameStarter.AddGameMenu("SikaVillageProtecterMenu3", "{=strQuestMenu042}With the enemy on your tail, you can retreat in several directions. You will...", (OnInitDelegate)null, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		object obj12 = _003C_003Ec._003C_003E9__33_11;
		if (obj12 == null)
		{
			OnConsequenceDelegate val12 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu044}There was no supporting force in the direction you fled. You lost 1000 dinars and returned to the starting point.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
			};
			_003C_003Ec._003C_003E9__33_11 = val12;
			obj12 = (object)val12;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu3", "SikaVillageProtecterMenu3_1", "{=strQuestMenu043}retreat to the mountains.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj12, false, -1, false);
		object obj13 = _003C_003Ec._003C_003E9__33_12;
		if (obj13 == null)
		{
			OnConsequenceDelegate val13 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu046}There was no supporting force in the direction you fled. You lost 1000 dinars and returned to the starting point.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
			};
			_003C_003Ec._003C_003E9__33_12 = val13;
			obj13 = (object)val13;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu3", "SikaVillageProtecterMenu3_2", "{=strQuestMenu045}retreat to the plain.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj13, false, -1, false);
		object obj14 = _003C_003Ec._003C_003E9__33_13;
		if (obj14 == null)
		{
			OnConsequenceDelegate val14 = delegate
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				Hero.MainHero.ChangeHeroGold(-1000);
				TextObject val18 = new TextObject("{=strQuestMenu048}There was no supporting force in the direction you fled. You lost 1000 dinars and returned to the starting point.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				GameMenu.SwitchToMenu("SikaVillageProtecterMenu3");
			};
			_003C_003Ec._003C_003E9__33_13 = val14;
			obj14 = (object)val14;
		}
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu3", "SikaVillageProtecterMenu3_3", "{=strQuestMenu047}retreat to the depths of the forest.", (OnConditionDelegate)null, (OnConsequenceDelegate)obj14, false, -1, false);
		campaignGameStarter.AddGameMenuOption("SikaVillageProtecterMenu3", "SikaVillageProtecterMenu3_4", "{=strQuestMenu049}retreat to the depths of the valley.", (OnConditionDelegate)null, (OnConsequenceDelegate)delegate
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected O, but got Unknown
			GameMenu.SwitchToMenu("SikaStopEvent");
			TextObject val18 = new TextObject("{=strQuestWindow053}Ambush In the Valley", (Dictionary<string, object>)null);
			TextObject val19 = new TextObject("{=strQuestWindow054}As your troops cross the valley, Xiang's troops rush in, with Xiang himself on the front. However, before they rushed out of the canyon, countless boulders rolled down the mountains on both sides of the Valley, blocking their way back and out. Lorin stood at the top of the valley, surrounded by a large group of crossbows and bowmen with their bows and crossbows ready to shoot.", (Dictionary<string, object>)null);
			TextObject val20 = new TextObject("{=strQuestWindow055}Attack", (Dictionary<string, object>)null);
			TextObject val21 = new TextObject("{=strQuestWindow055}Attack", (Dictionary<string, object>)null);
			InquiryData val22 = new InquiryData(((object)val18).ToString(), ((object)val19).ToString(), true, false, ((object)val20).ToString(), ((object)val21).ToString(), (Action)BanditXiangButton, (Action)BanditXiangButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val22, true, false);
		}, true, -1, false);
		campaignGameStarter.AddGameMenu("SikaStopEvent", "{=strQuestMenu060}You successfully lured Xiang Chuba's troops into the canyon, and Lorin also successfully enclosed Xiang Chuba's troops in the canyon.", (OnInitDelegate)null, (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenu("SikaElinScoutStopEvent", "{=strQuestMenu061}Derian asked you to camp here and rest your troops.", new OnInitDelegate(SikaBanishLand_encounter_on_init), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenu("SikaDreamBoss001", "{=strQuestMenu050}You can see many different sceneries in turn, which seem to be all regions of Sika Land continent. You also see all kinds of people around you. Finally, you see a man in black armor standing in the distance, as if he was going to attack you!", new OnInitDelegate(SikaDreamBoss_encounter_on_init), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaDreamBoss001", "attack", "{=strQuestMenu051}Fight!", new OnConditionDelegate(SikaKnight_encounter_attack_on_condition), new OnConsequenceDelegate(SikaDreamBoss_encounter_attack_on_consequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaDreamBossWin", "{=strQuestMenu052}As your sword gradually sank into his body, he suddenly burst out with strong vitality. He grabbed your sword with one hand, and the sword of the other hand instantly pierced your chest, and your consciousness began to gradually disappear...", new OnInitDelegate(InitGameMenuEmpty), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaDreamBossWin", "continue", "{=strQuestMenu053}Coma.", new OnConditionDelegate(SikaDreamBossChoice1), new OnConsequenceDelegate(SikaDreamBossconsequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SikaDreamBossLose", "{=strQuestMenu054}He easily grabbed your sword with one hand, and the sword of the other hand instantly pierced your chest, and your consciousness began to gradually disappear...", new OnInitDelegate(InitGameMenuEmpty), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SikaDreamBossLose", "continue", "{=strQuestMenu055}Coma.", new OnConditionDelegate(SikaDreamBossChoice1), new OnConsequenceDelegate(SikaDreamBossconsequence), false, -1, false);
		campaignGameStarter.AddGameMenu("SaveElinDaughterMenu", "{=strQuestMenu056}You followed the Elins to the slavers camp. What are they celebrating. They should be the ones who captured the Elin princess.", new OnInitDelegate(game_menu_encounter_on_init), (MenuOverlayType)4, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SaveElinDaughterMenu", "attack", "{=strQuestMenu008}Attack！", new OnConditionDelegate(game_menu_encounter_attack_on_condition), new OnConsequenceDelegate(game_menu_encounter_attack_on_consequence), false, -1, false);
		object obj15 = _003C_003Ec._003C_003E9__33_15;
		if (obj15 == null)
		{
			OnConditionDelegate val15 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)16;
				return true;
			};
			_003C_003Ec._003C_003E9__33_15 = val15;
			obj15 = (object)val15;
		}
		campaignGameStarter.AddGameMenuOption("SaveElinDaughterMenu", "leave", "{=strQuestMenu009}Leave for now.", (OnConditionDelegate)obj15, new OnConsequenceDelegate(MenuHelper.EncounterLeaveConsequence), true, -1, false);
		campaignGameStarter.AddGameMenu("SaveElinBanishLandMenu", "{=strQuestMenu057}The Elins has prepared a place. When Queen Radruweel has you ready, hold a Bracelet and read after her: 'Albeno-Das'.", new OnInitDelegate(SikaBanishLand_encounter_on_init), (MenuOverlayType)0, (MenuFlags)0, (object)null);
		campaignGameStarter.AddGameMenuOption("SaveElinBanishLandMenu", "attack", "{=strQuestMenu058}Albeno-Das!", new OnConditionDelegate(SikaBanishLand_encounter_attack_on_condition), new OnConsequenceDelegate(SikaBanishLand_encounter_attack_on_consequence), false, -1, false);
		object obj16 = _003C_003Ec._003C_003E9__33_16;
		if (obj16 == null)
		{
			OnConditionDelegate val16 = delegate(MenuCallbackArgs args)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)1;
				bool flag = false;
				if (QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState > 2)
				{
					flag = true;
				}
				return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
			};
			_003C_003Ec._003C_003E9__33_16 = val16;
			obj16 = (object)val16;
		}
		object obj17 = _003C_003Ec._003C_003E9__33_17;
		if (obj17 == null)
		{
			OnConsequenceDelegate val17 = delegate
			{
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Expected O, but got Unknown
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Expected O, but got Unknown
				if (!CustomGameSetting.customGameSetting.IsAbleBanishLand)
				{
					TextObject val18 = new TextObject("{=strSikaInformationMessage059}Not enough energy in the Bracelet, it's not the proper time to enter the land of the banished.", (Dictionary<string, object>)null);
					InformationManager.DisplayMessage(new InformationMessage(((object)val18).ToString(), Colors.Green));
				}
				else
				{
					CustomGameSetting.customGameSetting.IsAbleBanishLand = false;
					cs.fb();
				}
			};
			_003C_003Ec._003C_003E9__33_17 = val17;
			obj17 = (object)val17;
		}
		campaignGameStarter.AddGameMenuOption("town", "recruit_custom_volunteers", "{=strQuestMenu059}Enter the land of the banished", (OnConditionDelegate)obj16, (OnConsequenceDelegate)obj17, false, 5, false);
	}

	public void BanditXiangButton()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		CharacterObject announcerCharacter = CharacterObject.Find("story_army_adviser");
		CharacterObject announcerCharacter2 = CharacterObject.Find("story_village_protecter");
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage066}Listen, Xiang and the people below. Put down your weapons and surrender. You are surrounded. Your life is in our hand.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage067}Shut up,if you think you're such a tough guy,come and take my life!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage068}Hahaha, Xiang, you are still like this. Don't let your brothers lose their lives for nothing.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage069}Screw you, it's better to die than to be in the hands of you people!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage070}That's right, but can't you remember my voice? Xiang", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage071}Who cares who you are, huh? Is it Ki... Is that brother Lorin?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage072}(Lorin asks everyone to put down their weapons and walk toward Xiang) Them who else can it be?", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage073}How is this possible? Brother? It is really you. Did you...? It's all my fault, my fault, MY FAULT!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage074}Well, many things can't be changed by you and me. It seems that you have grown up and matured.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage075}What's going on? Why is brother Lorin here.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage076}(Lorin looks at you) he saved me from the Slavers. We built a base to fight Slavers. I told him to find you.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage077}I see.Xiang knows.Xiang is willing to follow brother Lorin to kill those bastards.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage078}Well, thank you, brother. But one thing, not with me, but with him. I'll tell you your place in my plan, and then you can arrange the things.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter);
		DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaVillageWiseSage079}No problem! Brother Lorin, don't worry, you can count on me.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2, "", dialogBoxBanditXiangEnds);
	}

	private void SikaKnightAccidentconsequence(MenuCallbackArgs args)
	{
		if (PlayerEncounter.InsideSettlement)
		{
			PlayerEncounter.LeaveSettlement();
			PlayerEncounter.Finish(true);
		}
		else if (PlayerEncounter.Current != null)
		{
			PlayerEncounter.LeaveEncounter = true;
		}
	}

	private void SikaKnightKillingconsequence(MenuCallbackArgs args)
	{
		int wallLevel = Settlement.CurrentSettlement.Town.GetWallLevel();
		CampaignMission.OpenIndoorMission("Sika_accident", wallLevel, Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("house_1"), (CharacterObject)null);
	}

	private void SikaKnightAfterAmbushconsequence(MenuCallbackArgs args)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("sika_knight_derian");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}

	private void InitGameMenuEmpty(MenuCallbackArgs args)
	{
		args.MenuContext.SetBackgroundMeshName("wait_ambush");
	}

	private bool SikaKnightAmbushChoice1(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)17;
		bool flag = true;
		if (QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 6)
		{
			flag = false;
		}
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	private bool SikaKnightAmbushChoice2(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)17;
		return MenuHelper.SetOptionProperties(args, true, false, (TextObject)null);
	}

	private void SikaKnightAmbushDecision1(MenuCallbackArgs args)
	{
		GameMenu.SwitchToMenu("SikaKnightAmbush1");
	}

	private void SikaKnightAmbushDecision2(MenuCallbackArgs args)
	{
		GameMenu.SwitchToMenu("SikaKnightAmbush2");
	}

	private void SikaKnight_encounter_on_init(MenuCallbackArgs args)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		args.MenuContext.SetBackgroundMeshName("wait_ambush");
		if (_isInitBattle)
		{
			bool hasPlayerwonf = PlayerEncounter.Battle.WinningSide == PlayerEncounter.Battle.PlayerSide;
			PlayerEncounter.Current.FinalizeBattle();
			PlayerEncounterResult(hasPlayerwonf);
			_isInitBattle = false;
		}
	}

	private void PlayerEncounterResult(bool hasPlayerwonf)
	{
		Settlement currentSettlement = Settlement.CurrentSettlement;
		PlayerEncounter.Finish(true);
		EncounterManager.StartSettlementEncounter(MobileParty.MainParty, currentSettlement);
		PartyBase.MainParty.MemberRoster.RemoveIf((Predicate<TroopRosterElement>)((TroopRosterElement t) => !((BasicCharacterObject)t.Character).IsPlayerCharacter));
		SikaExtensionDataMethod.SikaTroopsCopyBack();
		SikaExtensionDataMethod.instance._TempPlayerTroops.Clear();
		if (_tempEnermy.MemberRoster.TotalHealthyCount > 0)
		{
			_tempEnermy.RemoveParty();
		}
		if (hasPlayerwonf)
		{
			GameMenu.ActivateGameMenu("SikaKnightAfterAmbush1");
		}
		else
		{
			GameMenu.ActivateGameMenu("SikaKnightAfterAmbush2");
		}
	}

	private bool SikaKnight_encounter_attack_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)12;
		bool flag = true;
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	private void SikaKnight_encounter_attack_on_consequence(MenuCallbackArgs args)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Hero.MainHero.HitPoints = Hero.MainHero.HitPoints / 2;
		int wallLevel = Settlement.CurrentSettlement.Town.GetWallLevel();
		MobileParty val = BanditPartyComponent.CreateBanditParty("testtest", Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "looters")), Extensions.GetRandomElement<Hideout>(Hideout.All), false);
		val.InitializeMobilePartyAtPosition(val.ActualClan.DefaultPartyTemplate, Settlement.CurrentSettlement.GatePosition, -1);
		val.MemberRoster.Clear();
		val.MemberRoster.AddToCounts(CharacterObject.Find("story_desert_bandits_bandit"), 5, false, 0, 0, true, -1);
		if (val.CurrentSettlement == null)
		{
			val.CurrentSettlement = Settlement.CurrentSettlement;
		}
		SikaExtensionDataMethod.SikaTroopsCutCopy();
		PartyBase.MainParty.MemberRoster.AddToCounts(CharacterObject.Find("sika_knight_derian"), 1, false, 0, 0, true, -1);
		_tempEnermy = val;
		PlayerEncounter.RestartPlayerEncounter(MobileParty.MainParty.Party, val.Party, false);
		GameMenu.ActivateGameMenu("SikaKnightAmbush1");
		_isInitBattle = true;
		PlayerEncounter.Current.ForceAlleyFight = true;
		PlayerEncounter.StartBattle();
		CampaignMission.OpenAlleyFightMission(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("center").GetSceneName(wallLevel), wallLevel);
		QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 2;
	}

	private void game_menu_encounter_on_init(MenuCallbackArgs args)
	{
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
		if (Hero.MainHero.HitPoints < 21)
		{
			Hero.MainHero.HitPoints = 21;
		}
	}

	private void game_menu_encounter_on_init_speicallose(MenuCallbackArgs args)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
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
		MobileParty randomElementInefficiently = Extensions.GetRandomElementInefficiently<MobileParty>(((IEnumerable<MobileParty>)MobileParty.All).Where((MobileParty x) => ((MBObjectBase)x).StringId.Contains("story_SlaveLeader_")));
		if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 5 && (MobileParty.MainParty.Party.NumberOfHealthyMembers < 2 || Hero.MainHero.HitPoints <= 20))
		{
			PlayerEncounter.Finish(true);
			TextObject val = new TextObject("{=strQuestWindow056}The moment of despair", (Dictionary<string, object>)null);
			TextObject val2 = new TextObject("{=strQuestWindow057}You led your troops to fight against the slavers, but there were slaves troops everywhere. The soldiers beside you fell to the ground one by one. You try to cut down an enemy in front of you. Looking around, all of your troops are killed or injured and fall to the ground. Look back, some of the prisoners rescued were also injured by arrow rain. You came back to the sika elder panting. Sally didn't pull out the arrow, but simply bandaged the wound to stop the blood.", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestWindow058}Talk to the elder", (Dictionary<string, object>)null);
			InquiryData val4 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val3).ToString(), (Action)DespairMomentButton, (Action)DespairMomentButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val4, true, false);
		}
		else if (SikaQuestSaveSlaves.sikaQuestSaveSlaves != null && SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState == 5 && randomElementInefficiently != null && randomElementInefficiently.Party.NumberOfHealthyMembers == 0)
		{
			PlayerEncounter.Finish(true);
			TextObject val5 = new TextObject("{=strQuestWindow056}The moment of despair", (Dictionary<string, object>)null);
			TextObject val6 = new TextObject("{=strQuestWindow059}Even if you and your troops resist the first attack, but there were slaves troops everywhere. The soldiers beside you fell to the ground one by one. You try to cut down an enemy in front of you. Looking around, all of your troops are killed or injured and fall to the ground. Look back, some of the prisoners rescued were also injured by arrow rain. You came back to the sika elder panting. Sally didn't pull out the arrow, but simply bandaged the wound to stop the blood.", (Dictionary<string, object>)null);
			TextObject val7 = new TextObject("{=strQuestWindow058}Talk to the elder", (Dictionary<string, object>)null);
			InquiryData val8 = new InquiryData(((object)val5).ToString(), ((object)val6).ToString(), true, false, ((object)val7).ToString(), ((object)val7).ToString(), (Action)DespairMomentButton, (Action)DespairMomentButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val8, true, false);
		}
		if (Hero.MainHero.HitPoints < 21)
		{
			Hero.MainHero.HitPoints = 21;
		}
	}

	private void SikaDreamBoss_encounter_on_init(MenuCallbackArgs args)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		args.MenuContext.SetBackgroundMeshName("wait_ambush");
		if (_isInitBattle)
		{
			bool hasPlayerwonf = PlayerEncounter.Battle.WinningSide == PlayerEncounter.Battle.PlayerSide;
			PlayerEncounter.Current.FinalizeBattle();
			DreamBossPlayerEncounterResult(hasPlayerwonf);
			_isInitBattle = false;
		}
	}

	private void DreamBossPlayerEncounterResult(bool hasPlayerwonf)
	{
		Settlement currentSettlement = Settlement.CurrentSettlement;
		PlayerEncounter.Finish(true);
		EncounterManager.StartSettlementEncounter(MobileParty.MainParty, currentSettlement);
		PartyBase.MainParty.MemberRoster.RemoveIf((Predicate<TroopRosterElement>)((TroopRosterElement t) => !((BasicCharacterObject)t.Character).IsPlayerCharacter));
		SikaExtensionDataMethod.SikaTroopsCopyBack();
		SikaExtensionDataMethod.instance._TempPlayerTroops.Clear();
		if (_tempEnermy.MemberRoster.TotalHealthyCount > 0)
		{
			_tempEnermy.RemoveParty();
		}
		if (hasPlayerwonf)
		{
			GameMenu.ActivateGameMenu("SikaDreamBossWin");
		}
		else
		{
			GameMenu.ActivateGameMenu("SikaDreamBossLose");
		}
	}

	private void SikaDreamBoss_encounter_attack_on_consequence(MenuCallbackArgs args)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		int num = 1;
		MobileParty val = BanditPartyComponent.CreateBanditParty("testtest", Extensions.GetRandomElementInefficiently<Clan>(((IEnumerable<Clan>)Clan.All).Where((Clan x) => ((MBObjectBase)x).StringId == "dark_wave_knight")), Extensions.GetRandomElement<Hideout>(Hideout.All), false);
		val.InitializeMobilePartyAtPosition(val.ActualClan.DefaultPartyTemplate, Settlement.CurrentSettlement.GatePosition, -1);
		val.MemberRoster.Clear();
		val.SetCustomName(new TextObject("{=strQuestPartyName013}Dark Demon", (Dictionary<string, object>)null));
		val.MemberRoster.AddToCounts(CharacterObject.Find("story_dreamland_darknight"), 1, false, 0, 0, true, -1);
		if (val.CurrentSettlement == null)
		{
			val.CurrentSettlement = Settlement.CurrentSettlement;
		}
		SikaExtensionDataMethod.SikaTroopsCutCopy();
		_tempEnermy = val;
		PlayerEncounter.RestartPlayerEncounter(MobileParty.MainParty.Party, val.Party, false);
		GameMenu.ActivateGameMenu("SikaDreamBoss001");
		_isInitBattle = true;
		PlayerEncounter.Current.ForceAlleyFight = true;
		PlayerEncounter.StartBattle();
		CampaignMission.OpenAlleyFightMission("empire_town_g", 3);
	}

	private bool SikaDreamBossChoice1(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)17;
		bool flag = true;
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	private void SikaDreamBossconsequence(MenuCallbackArgs args)
	{
		Settlement currentSettlement = Settlement.CurrentSettlement;
		PlayerEncounter.Finish(true);
		EncounterManager.StartSettlementEncounter(MobileParty.MainParty, currentSettlement);
		QuestMysteriousWitch.questMysteriousWitch.QuestState = 4;
		PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("settlment_witch_house"), (Location)null, (CharacterObject)null, (string)null);
	}

	private void after_slaveleader_attack_on_consequence(MenuCallbackArgs args)
	{
		SikaQuestSaveSlaves.sikaQuestSaveSlaves.QuestState = 5;
		MenuHelper.EncounterAttackConsequence(args);
	}

	private bool game_menu_encounter_leave_on_condition(MenuCallbackArgs args)
	{
		return MenuHelper.EncounterAttackCondition(args);
	}

	private bool game_menu_encounter_attack_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)12;
		bool flag = true;
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	private void game_menu_encounter_attack_on_consequence(MenuCallbackArgs args)
	{
		MenuHelper.EncounterAttackConsequence(args);
	}

	public static void DespairMomentButton()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_sika_leader");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}

	private void petChooseDog()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		ItemObject itemObject = new ItemObject("dog");
		TextObject val = new TextObject("{=strQuestWindow060}Dog", (Dictionary<string, object>)null);
		PetsData.PlayerPet = new PetsData(((object)val).ToString(), itemObject, 1);
		Campaign.Current.GetCampaignBehavior<PetBehaiour>().NewPetsData.AllPets.Add(PetsData.PlayerPet);
		TextObject val2 = new TextObject("{=strSikaInformationMessage030}You have obtained the spirit dog. You can enter the pet menu in the camping menu and press U key to manage it.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), new Color(0f, 1f, 0f, 1f)));
	}

	private void petChooseCat()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		ItemObject itemObject = new ItemObject("cat");
		TextObject val = new TextObject("{=strQuestWindow061}Cat", (Dictionary<string, object>)null);
		PetsData.PlayerPet = new PetsData(((object)val).ToString(), itemObject, 1);
		Campaign.Current.GetCampaignBehavior<PetBehaiour>().NewPetsData.AllPets.Add(PetsData.PlayerPet);
		TextObject val2 = new TextObject("{=strSikaInformationMessage031}You have obtained the spirit Cat. You can enter the pet menu in the camping menu and press U key to manage it.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), new Color(0f, 1f, 0f, 1f)));
	}

	private void SikaBanishLand_encounter_on_init(MenuCallbackArgs args)
	{
		args.MenuContext.SetBackgroundMeshName("wait_ambush");
	}

	private bool SikaBanishLand_encounter_attack_on_condition(MenuCallbackArgs args)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		args.optionLeaveType = (LeaveType)12;
		bool flag = true;
		return MenuHelper.SetOptionProperties(args, flag, false, (TextObject)null);
	}

	private void SikaBanishLand_encounter_attack_on_consequence(MenuCallbackArgs args)
	{
		QuestBanishLand.questBanishLand.QuestState = 2;
		QuestBanishLand.questBanishLand.OnSikaQuestUpdated();
		GameMenu.ExitToLast();
		Settlement currentSettlement = Settlement.CurrentSettlement;
		PlayerEncounter.Finish(true);
		EncounterManager.StartSettlementEncounter(MobileParty.MainParty, currentSettlement);
		cs.fb();
	}

	private void OnConversationEnded(CharacterObject obj)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		if (obj != null && ((MBObjectBase)obj).StringId.Contains("story_questnight_boy") && QuestBlueIce.questBlueIce != null && QuestBlueIce.questBlueIce.QuestState == 6)
		{
			QuestBlueIce.questBlueIce.QuestState = 7;
			Agent.Main.Controller = (ControllerType)1;
			CharacterObject announcerCharacter = CharacterObject.Find("story_questnight_girl");
			CharacterObject announcerCharacter2 = CharacterObject.Find("sika_villager_adult_female_001");
			MatrixFrame identity = MatrixFrame.Identity;
			Vec3 val = default(Vec3);
			((Vec3)(ref val))._002Ector(361f, 251f, 5.24f, -1f);
			identity.origin = val;
			Agent.Main.SetLookToPointOfInterest(val);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaSettlementWarmNaive031}In the chaos of light and darkness, in the flame of hope and hopeless, in the great wheel of decay and greatness, in the circle of good and evil, hear the call of your sons and daughters, great mother Ryenus!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)obj, "", dialogBoxEnds);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaSettlementWarmNaive032}In from your warm embrace, wake from the endless slumber!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)obj, "", dialogBoxEnds);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaSettlementWarmNaive033}Mama! (As Navi finish his spell, the shape of a woman emerged from the statue, Icey rushed to the woman and hug her with tears in her eyes.)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter, "", dialogBoxEnds);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaSettlementWarmNaive034}(Icey's mother talked with her for a while, suddenly the woman stand up) Thank you, strange, may the light of the mother god be with you. (then the woman disappeared)", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter2, "", dialogBoxEnds);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaSettlementWarmNaive035}Mama!", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)announcerCharacter, "", dialogBoxEnds);
			DialogBoxEvent.AddDialogBox(new TextObject("{=strTalkSikaSettlementWarmNaive036}The ritual is over, you can keep the statue, It may help you in the future.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)(object)obj, "", dialogBoxEnds);
		}
		else if (obj != null && ((MBObjectBase)obj).StringId.Contains("story_witch") && QuestMysteriousWitch.questMysteriousWitch != null && QuestMysteriousWitch.questMysteriousWitch.QuestState == 3)
		{
			Mission.Current.EndMission();
			GameMenu.ActivateGameMenu("SikaDreamBoss001");
		}
		else if (obj != null && ((MBObjectBase)obj).StringId.Contains("story_elin_leader") && QuestBanishLand.questBanishLand != null && QuestBanishLand.questBanishLand.QuestState == 1)
		{
			Mission.Current.EndMission();
			GameMenu.ActivateGameMenu("SaveElinBanishLandMenu");
		}
	}

	private void dialogBoxEnds(bool IsComplete)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected I4, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		QuestBlueIce.questBlueIce.QuestState++;
		if (QuestBlueIce.questBlueIce.QuestState == 8)
		{
			return;
		}
		if (QuestBlueIce.questBlueIce.QuestState == 9)
		{
			Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
			CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_villager_adult_female_001");
			AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
			IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
			LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddQuestCharacterBehaviors), "sika_resource_pos00", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
			Team val4 = Team.Invalid;
			CharacterRelations characterRelation = val3.CharacterRelation;
			CharacterRelations val5 = characterRelation;
			switch ((int)val5)
			{
			case 0:
				val4 = Team.Invalid;
				break;
			case 1:
				val4 = Mission.Current.PlayerAllyTeam;
				break;
			case 2:
				val4 = Mission.Current.PlayerEnemyTeam;
				break;
			}
			MatrixFrame frame = Agent.Main.Frame;
			frame.origin = new Vec3(361f, 251f, 5.24f, -1f);
			frame.origin.z = Mission.Current.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
			(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
			AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
			Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
			val7 = ((Vec2)(ref val7)).Normalized();
			AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
				.CivilianEquipment(val3.UseCivilianEquipment)
				.NoHorses(true);
			agent = Mission.Current.SpawnAgent(val8, false, 0);
			agent.SetLookAgent(Agent.Main);
			agent.FadeIn();
			Agent val9 = Mission.Current.FindAgentWithIndex(2);
			val9.SetLookAgent(agent);
			val9.SetTargetPosition(new Vec2(362f, 254f));
		}
		else if (QuestBlueIce.questBlueIce.QuestState == 11)
		{
			agent.FadeOut(false, false);
		}
		else if (QuestBlueIce.questBlueIce.QuestState == 13)
		{
			Agent val10 = Mission.Current.FindAgentWithIndex(2);
			val10.SetLookAgent((Agent)null);
			Agent.Main.Controller = (ControllerType)2;
			QuestBlueIce.questBlueIce.OnBlueIceQuestUpdated();
			TextObject val11 = new TextObject("{=strSikaInformationMessage027}It seems that the ritual is over. hope it can help Icey. You should ask elder Monnai about the ritual.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)val11).ToString()), Colors.Green));
		}
	}

	private void dialogBoxBanditXiangEnds(bool IsComplete)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		QuestBanditXiang.questBanditXiang.QuestState = 4;
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_village_protecter");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}
}
