using System;
using System.Collections.Generic;
using QuestSystem.QuestManager;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace QuestSystem.QuestMissionLogic;

internal class QuestSpawnNPCMission : MissionLogic
{
	private Dictionary<GameEntity, int> EntityHints = new Dictionary<GameEntity, int>();

	public override void EarlyStart()
	{
		if (SikaQuestSecretLetter.sikaQuestSecretLetter != null && SikaQuestSecretLetter.sikaQuestSecretLetter.QuestState == 0 && Hero.MainHero.CurrentSettlement == SikaQuestSecretLetter.sikaQuestSecretLetter.QuestSettlement)
		{
			AddSpawnNPC1();
		}
		if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 0 && Hero.MainHero.CurrentSettlement == QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement && Mission.Current.SceneName.Contains("tavern"))
		{
			AddSpawnNPC2();
		}
		if (QuestSikaLord.questSikaLord != null && QuestSikaLord.questSikaLord.QuestState == 0 && Hero.MainHero.CurrentSettlement == QuestSikaLord.questSikaLord.QuestVillage && Mission.Current.SceneName.Contains("village"))
		{
			AddSpawnNPC4();
		}
	}

	public override void AfterStart()
	{
		if (QuestMeetSikaKnight.questMeetSikaKnight != null && Hero.MainHero.CurrentSettlement == QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement && Mission.Current.SceneName.Contains("Sika_accident"))
		{
			AddSpawnNPC3();
			AddSpawnItems1();
			{
				foreach (Agent allAgent in Mission.Current.AllAgents)
				{
					if (allAgent.IsHuman)
					{
						allAgent.ToggleInvulnerable();
					}
				}
				return;
			}
		}
		if (Mission.Current != null && Mission.Current.SceneName == "witch_house")
		{
			AddSpawnWitchNPCAfter();
		}
	}

	public override InquiryData OnEndMissionRequest(out bool canLeave)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (QuestMeetSikaKnight.questMeetSikaKnight != null && Hero.MainHero.CurrentSettlement == QuestMeetSikaKnight.questMeetSikaKnight.QuestSettlement && Mission.Current.SceneName.Contains("Sika_accident"))
		{
			bool flag = ((QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 6) ? true : false);
			canLeave = flag;
			if (!canLeave)
			{
				MBInformationManager.AddQuickInformation(new TextObject("{=strSikaInformationMessage055}You haven't searched all the clues yet.", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
			}
		}
		else
		{
			bool flag2 = default(bool);
			((MissionLogic)this).OnEndMissionRequest(ref flag2);
			canLeave = flag2;
		}
		return null;
	}

	public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected O, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected O, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected O, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Expected O, but got Unknown
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Expected O, but got Unknown
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Expected O, but got Unknown
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Expected O, but got Unknown
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected O, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected O, but got Unknown
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected O, but got Unknown
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Expected O, but got Unknown
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Expected O, but got Unknown
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Expected O, but got Unknown
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Expected O, but got Unknown
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Expected O, but got Unknown
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Expected O, but got Unknown
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Expected O, but got Unknown
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Expected O, but got Unknown
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Expected O, but got Unknown
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Expected O, but got Unknown
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Expected O, but got Unknown
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Expected O, but got Unknown
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Expected O, but got Unknown
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Expected O, but got Unknown
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Expected O, but got Unknown
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Expected O, but got Unknown
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Expected O, but got Unknown
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Expected O, but got Unknown
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Expected O, but got Unknown
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Expected O, but got Unknown
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Expected O, but got Unknown
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8e: Expected O, but got Unknown
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Expected O, but got Unknown
		//IL_09b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Expected O, but got Unknown
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Expected O, but got Unknown
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbf: Expected O, but got Unknown
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Expected O, but got Unknown
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Expected O, but got Unknown
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Expected O, but got Unknown
		//IL_0c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Expected O, but got Unknown
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Expected O, but got Unknown
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Expected O, but got Unknown
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Expected O, but got Unknown
		if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_book_000"))
		{
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val2 = new TextObject("{=strQuestWindow032}The Codex Of Peace", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strQuestWindow033}The Codex Of Peace, chapter 10:6: Lovise, the goddess of peace, exhausted her divine power to protect the land of sika. In her last moment, she spread her remaining power to her Apostles, those who follow her path can join the rank of knights of sika to share her power.", (Dictionary<string, object>)null);
			TextObject val4 = new TextObject("{=strQuestWindow034}Gather clues.", (Dictionary<string, object>)null);
			TextObject val5 = new TextObject("{=strQuestWindow034}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val6 = new InquiryData(((object)val2).ToString(), ((object)val3).ToString(), true, false, ((object)val4).ToString(), ((object)val5).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val6, true, false);
			TextObject val7 = new TextObject("{=strSikaInformationMessage032}Interesting story, but looks like you didn't find anything important.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val7).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
		else if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_food_000"))
		{
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val8 = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val8).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val9 = new TextObject("{=strQuestWindow035}Half Eaten Soup", (Dictionary<string, object>)null);
			TextObject val10 = new TextObject("{=strQuestWindow036}Half a bowl of soup, with spoon still in the bowl. Someone's dinner was forced to canceled?", (Dictionary<string, object>)null);
			TextObject val11 = new TextObject("{=strQuestWindow037}Gather clues.", (Dictionary<string, object>)null);
			TextObject val12 = new TextObject("{=strQuestWindow037}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val13 = new InquiryData(((object)val9).ToString(), ((object)val10).ToString(), true, false, ((object)val11).ToString(), ((object)val12).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val13, true, false);
			TextObject val14 = new TextObject("{=strSikaInformationMessage035}Half eaten, looks like he's really in a hurry. Something distrubed him.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val14).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
		else if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_barrel_000"))
		{
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val15 = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val15).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val16 = new TextObject("{=strQuestWindow038}Broken Barrel.", (Dictionary<string, object>)null);
			TextObject val17 = new TextObject("{=strQuestWindow039}A broken barrel, empty. What used to be inside has been taken away?", (Dictionary<string, object>)null);
			TextObject val18 = new TextObject("{=strQuestWindow040}Gather clues.", (Dictionary<string, object>)null);
			TextObject val19 = new TextObject("{=strQuestWindow040}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val20 = new InquiryData(((object)val16).ToString(), ((object)val17).ToString(), true, false, ((object)val18).ToString(), ((object)val19).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val20, true, false);
			TextObject val21 = new TextObject("{=strSikaInformationMessage036}Seems like he smashed the barrel to take whatever inside it. But you can't know what used to inside this barrel.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val21).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
		else if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_cloth_000"))
		{
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val22 = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val22).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val23 = new TextObject("{=strQuestWindow041}A Cloth", (Dictionary<string, object>)null);
			TextObject val24 = new TextObject("{=strQuestWindow042}A cloth in front of that empty chest, dropped by accident?", (Dictionary<string, object>)null);
			TextObject val25 = new TextObject("{=strQuestWindow043}Gather clues.", (Dictionary<string, object>)null);
			TextObject val26 = new TextObject("{=strQuestWindow043}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val27 = new InquiryData(((object)val23).ToString(), ((object)val24).ToString(), true, false, ((object)val25).ToString(), ((object)val26).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val27, true, false);
			TextObject val28 = new TextObject("{=strSikaInformationMessage037}A cloth in front of the chest. Is that mean something?", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val28).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
		else if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_fabric_000"))
		{
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val29 = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val29).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val30 = new TextObject("{=strQuestWindow044}Clothes", (Dictionary<string, object>)null);
			TextObject val31 = new TextObject("{=strQuestWindow045}A pile of clothes in front of the closet. It seems that all the clothes inside have been thrown out. Why?", (Dictionary<string, object>)null);
			TextObject val32 = new TextObject("{=strQuestWindow046}Gather clues.", (Dictionary<string, object>)null);
			TextObject val33 = new TextObject("{=strQuestWindow046}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val34 = new InquiryData(((object)val30).ToString(), ((object)val31).ToString(), true, false, ((object)val32).ToString(), ((object)val33).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val34, true, false);
			TextObject val35 = new TextObject("{=strSikaInformationMessage038}All the clothes in the closet were thrown out, Was he searching for something?", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val35).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
		else if ((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null && (NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null && ((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_pot_000"))
		{
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val36 = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val36).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val37 = new TextObject("{=strQuestWindow047}Valuable Items", (Dictionary<string, object>)null);
			TextObject val38 = new TextObject("{=strQuestWindow048}Some valuable items are still there with dust on them. Looks like they haven't been touched for some time.", (Dictionary<string, object>)null);
			TextObject val39 = new TextObject("{=strQuestWindow049}Gather clues.", (Dictionary<string, object>)null);
			TextObject val40 = new TextObject("{=strQuestWindow049}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val41 = new InquiryData(((object)val37).ToString(), ((object)val38).ToString(), true, false, ((object)val39).ToString(), ((object)val40).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val41, true, false);
			TextObject val42 = new TextObject("{=strSikaInformationMessage039}Valuable items are untouched? he was captured and took out by force? Or whoever done this doesn't care about money?", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val42).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
		else
		{
			if (!((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity != (NativeObject)null) || !((NativeObject)(object)((ScriptComponentBehavior)usedObject).GameEntity.Root != (NativeObject)null) || !((ScriptComponentBehavior)usedObject).GameEntity.Root.HasTag("sika_deadanimal_000"))
			{
				return;
			}
			takeItemAnim(userAgent);
			if (QuestMeetSikaKnight.questMeetSikaKnight != null && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 3)
			{
				userAgent.HandleStopUsingAction();
				TextObject val43 = new TextObject("{=strSikaInformationMessage033}Ask Derian what happened at first, then search the room.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val43).ToString(), new Color(0f, 1f, 0f, 1f)));
				return;
			}
			userAgent.HandleStopUsingAction();
			TextObject val44 = new TextObject("{=strQuestWindow050}Seasoned Meat", (Dictionary<string, object>)null);
			TextObject val45 = new TextObject("{=strQuestWindow051}A seasoned meat covered with sauce, must be dinner.", (Dictionary<string, object>)null);
			TextObject val46 = new TextObject("{=strQuestWindow052}Gather clues.", (Dictionary<string, object>)null);
			TextObject val47 = new TextObject("{=strQuestWindow052}Gather clues.", (Dictionary<string, object>)null);
			InquiryData val48 = new InquiryData(((object)val44).ToString(), ((object)val45).ToString(), true, false, ((object)val46).ToString(), ((object)val47).ToString(), (Action)ContinueGameButton, (Action)ContinueGameButton, "", 0f, (Action)null);
			InformationManager.ShowInquiry(val48, true, false);
			TextObject val49 = new TextObject("{=strSikaInformationMessage040}A seasoned meat covered with sauce, strange, looks like a meal.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val49).ToString(), new Color(0f, 1f, 0f, 1f)));
			if (EntityHints != null && EntityHints.ContainsKey(((ScriptComponentBehavior)usedObject).GameEntity.Root) && EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] == 1)
			{
				EntityHints[((ScriptComponentBehavior)usedObject).GameEntity.Root] = 2;
			}
		}
	}

	private void takeItemAnim(Agent userAgent)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AnimationSystemData val = MonsterExtensions.FillAnimationSystemData(userAgent.Monster, MBGlobals.GetActionSet("as_human_warrior"), userAgent.Character.GetStepSize(), false);
		userAgent.SetActionSet(ref val);
		ActionIndexCache val2 = ActionIndexCache.Create("act_pickup_middle_begin");
		userAgent.SetActionChannel(0, val2, false, 0uL, 0f, 1f, 0f, 0.4f, MBRandom.RandomFloat * 0.8f, false, -0.2f, 0, true);
	}

	private void ContinueGameButton()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		int num = 0;
		foreach (KeyValuePair<GameEntity, int> entityHint in EntityHints)
		{
			num += entityHint.Value;
		}
		if (num == 14 && QuestMeetSikaKnight.questMeetSikaKnight.QuestState == 4)
		{
			TextObject val = new TextObject("{=strSikaInformationMessage041}Seems like that's all for now, go back and ask Derian did he had found anything.", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), new Color(0f, 1f, 0f, 1f)));
			QuestMeetSikaKnight.questMeetSikaKnight.QuestState = 5;
			QuestMeetSikaKnight.questMeetSikaKnight.OnMeetSikaKnightQuestUpdated();
		}
	}

	private void AddSpawnNPC1()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("tavern");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_caravan_master");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_caravan_master"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC2()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("tavern");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_knight_derian");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)0, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("sika_knight_derian"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnNPC3()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected I4, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("sika_knight_derian");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddQuestCharacterBehaviors), "sika001", true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		Team val4 = Team.Invalid;
		CharacterRelations characterRelation = val3.CharacterRelation;
		CharacterRelations val5 = characterRelation;
		switch ((int)val5)
		{
		case 0:
			val4 = Team.Invalid;
			break;
		case 1:
			val4 = ((MissionBehavior)this).Mission.PlayerAllyTeam;
			break;
		case 2:
			val4 = ((MissionBehavior)this).Mission.PlayerEnemyTeam;
			break;
		}
		MatrixFrame frame = Agent.Main.Frame;
		frame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(frame.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref frame.origin);
		Vec2 val7 = ((Vec3)(ref frame.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(true);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}

	private void AddSpawnNPC4()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		bool flag = false;
		Location locationWithId = LocationComplex.Current.GetLocationWithId("village_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_sika_envoy");
		AgentData val2 = new AgentData((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, val, -1, default(UniqueTroopDescriptor), false)).Monster(Game.Current.DefaultMonster).NoHorses(true);
		IAgentBehaviorManager agentBehaviorManager = SandBoxManager.Instance.AgentBehaviorManager;
		LocationCharacter val3 = new LocationCharacter(val2, new AddBehaviorsDelegate(agentBehaviorManager.AddFixedCharacterBehaviors), (string)null, true, (CharacterRelations)1, (string)null, true, true, (ItemObject)null, false, true, true);
		foreach (LocationCharacter character in locationWithId.GetCharacterList())
		{
			if (((MBObjectBase)character.Character).StringId.Contains("story_sika_envoy"))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			locationWithId.AddCharacter(val3);
		}
	}

	private void AddSpawnItems1()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = new Vec3(47.061f, 44.784f, 0.8f, -1f);
		identity.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key = GameEntity.Instantiate(Mission.Current.Scene, "sika_book_000", identity);
		MatrixFrame identity2 = MatrixFrame.Identity;
		identity2.origin = new Vec3(27.95f, 47.953f, 0.8f, -1f);
		identity2.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key2 = GameEntity.Instantiate(Mission.Current.Scene, "sika_deadanimal_000", identity2);
		MatrixFrame identity3 = MatrixFrame.Identity;
		identity3.origin = new Vec3(49.756f, 47.166f, 4.6f, -1f);
		identity3.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key3 = GameEntity.Instantiate(Mission.Current.Scene, "sika_fabric_000", identity3);
		MatrixFrame identity4 = MatrixFrame.Identity;
		identity4.origin = new Vec3(41.061f, 53.784f, 5.3f, -1f);
		identity4.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key4 = GameEntity.Instantiate(Mission.Current.Scene, "sika_food_000", identity4);
		MatrixFrame identity5 = MatrixFrame.Identity;
		identity5.origin = new Vec3(45.061f, 43.784f, 5.7f, -1f);
		identity5.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key5 = GameEntity.Instantiate(Mission.Current.Scene, "sika_pot_000", identity5);
		MatrixFrame identity6 = MatrixFrame.Identity;
		identity6.origin = new Vec3(36.061f, 52.784f, 4.6f, -1f);
		identity6.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key6 = GameEntity.Instantiate(Mission.Current.Scene, "sika_barrel_000", identity6);
		MatrixFrame identity7 = MatrixFrame.Identity;
		identity7.origin = new Vec3(39.978f, 52.959f, 9f, -1f);
		identity7.rotation = new Mat3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);
		GameEntity key7 = GameEntity.Instantiate(Mission.Current.Scene, "sika_cloth_000", identity7);
		if (EntityHints == null)
		{
			EntityHints = new Dictionary<GameEntity, int>();
			return;
		}
		EntityHints.Add(key, 1);
		EntityHints.Add(key2, 1);
		EntityHints.Add(key3, 1);
		EntityHints.Add(key4, 1);
		EntityHints.Add(key5, 1);
		EntityHints.Add(key6, 1);
		EntityHints.Add(key7, 1);
	}

	private void AddSpawnWitchNPCAfter()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected I4, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		Location locationWithId = LocationComplex.Current.GetLocationWithId("player_settlement_center");
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("story_witch");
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
			val4 = ((MissionBehavior)this).Mission.PlayerAllyTeam;
			break;
		case 2:
			val4 = ((MissionBehavior)this).Mission.PlayerEnemyTeam;
			break;
		}
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = new Vec3(89f, 64f, 0f, -1f);
		identity.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(identity.origin, (BodyFlags)6402441);
		(uint, uint) agentSettlementColors = MissionAgentHandler.GetAgentSettlementColors(val3);
		AgentBuildData val6 = LocationCharacterMissionExtensions.GetAgentBuildData(val3).Team(val4).InitialPosition(ref identity.origin);
		Vec2 val7 = ((Vec3)(ref identity.rotation.f)).AsVec2;
		val7 = ((Vec2)(ref val7)).Normalized();
		AgentBuildData val8 = val6.InitialDirection(ref val7).ClothingColor1(agentSettlementColors.Item1).ClothingColor2(agentSettlementColors.Item2)
			.CivilianEquipment(val3.UseCivilianEquipment)
			.NoHorses(false);
		Agent val9 = ((MissionBehavior)this).Mission.SpawnAgent(val8, false, 0);
	}
}
