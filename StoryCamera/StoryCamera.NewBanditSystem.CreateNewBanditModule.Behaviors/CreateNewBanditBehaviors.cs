using System;
using System.Collections.Generic;
using Helpers;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Function;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewBanditSystem.CreateNewBanditModule.Behaviors;

internal class CreateNewBanditBehaviors : CampaignBehaviorBase
{
	private List<CharacterObject> LooterCharacters = new List<CharacterObject>();

	private List<CharacterObject> DesertersCharacters = new List<CharacterObject>();

	private List<CharacterObject> SeaRaidersCharacters = new List<CharacterObject>();

	private List<CharacterObject> MountainBanditsCharacters = new List<CharacterObject>();

	private List<CharacterObject> ForestBandits = new List<CharacterObject>();

	private List<CharacterObject> DesertBandits = new List<CharacterObject>();

	public static Dictionary<string, MobileParty> BanditParty = new Dictionary<string, MobileParty>();

	public static Dictionary<Clan, List<CharacterObject>> BanditCharacters = new Dictionary<Clan, List<CharacterObject>>();

	public override void RegisterEvents()
	{
		CampaignEvents.WeeklyTickEvent.AddNonSerializedListener((object)this, (Action)CreateNewBandit);
		CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener((object)this, (Action<MobileParty>)GrowNewBandit);
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)OnSessionLaunched);
		CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener((object)this, (Action)NewFileInitialization);
	}

	public void NewFileInitialization()
	{
		BanditParty.Clear();
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<Dictionary<string, MobileParty>>("_allBanditParty", ref BanditParty);
	}

	public CharacterObject TroopGetRandomElement(CharacterObject BasicTroop, Clan clan, string name, List<CharacterObject> characterObjects)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (((MBObjectBase)clan).StringId.Contains(name))
		{
			if ((int)BasicTroop.Occupation == 15)
			{
				characterObjects.Add(BasicTroop);
				if (BasicTroop.UpgradeTargets != null && BasicTroop.UpgradeTargets.Length != 0)
				{
					CharacterObject[] upgradeTargets = BasicTroop.UpgradeTargets;
					foreach (CharacterObject basicTroop in upgradeTargets)
					{
						TroopGetRandomElement(basicTroop, clan, name, characterObjects);
					}
				}
				BanditCharacters.ADD(clan, characterObjects);
				return BasicTroop;
			}
			BanditCharacters.ADD(clan, characterObjects);
			return BasicTroop;
		}
		return BasicTroop;
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
		foreach (Clan banditFaction in Clan.BanditFactions)
		{
			TroopGetRandomElement(banditFaction.BasicTroop, banditFaction, "looters", LooterCharacters);
			TroopGetRandomElement(banditFaction.BasicTroop, banditFaction, "steppe_bandits", DesertersCharacters);
			TroopGetRandomElement(banditFaction.BasicTroop, banditFaction, "sea_raiders", SeaRaidersCharacters);
			TroopGetRandomElement(banditFaction.BasicTroop, banditFaction, "mountain_bandits", MountainBanditsCharacters);
			TroopGetRandomElement(banditFaction.BasicTroop, banditFaction, "forest_bandits", ForestBandits);
			TroopGetRandomElement(banditFaction.BasicTroop, banditFaction, "desert_bandits", DesertBandits);
		}
	}

	public void CreateNewBandit()
	{
		foreach (Clan banditFaction in Clan.BanditFactions)
		{
			if (BanditParty == null || !BanditParty.ContainsKey(((MBObjectBase)banditFaction).StringId) || !BanditParty[((MBObjectBase)banditFaction).StringId].IsActive || BanditParty[((MBObjectBase)banditFaction).StringId].Party.NumberOfAllMembers <= 1)
			{
				if (BanditParty != null && BanditParty.ContainsKey(((MBObjectBase)banditFaction).StringId))
				{
					MobileParty value = new Spawn().CreateNewBandit(banditFaction);
					BanditParty[((MBObjectBase)banditFaction).StringId] = value;
				}
				else
				{
					MobileParty value2 = new Spawn().CreateNewBandit(banditFaction);
					BanditParty.Add(((MBObjectBase)banditFaction).StringId, value2);
				}
			}
		}
	}

	public void GrowNewBandit(MobileParty mobileParty)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (!mobileParty.IsBandit || mobileParty.Party.NumberOfAllMembers >= 10 || BanditParty == null || !BanditParty.ContainsKey(((MBObjectBase)mobileParty.ActualClan).StringId) || BanditParty[((MBObjectBase)mobileParty.ActualClan).StringId] == null)
		{
			return;
		}
		MobileParty val = BanditParty[((MBObjectBase)mobileParty.ActualClan).StringId];
		Vec3 position = mobileParty.GetPosition();
		float num = ((Vec3)(ref position)).Distance(val.GetPosition());
		if (num < 5f && val.Party.NumberOfAllMembers < 800)
		{
			foreach (TroopRosterElement item in mobileParty.MemberRoster.GetTroopRoster())
			{
				TroopRosterElement current = item;
				val.MemberRoster.AddToCounts(current.Character, ((TroopRosterElement)(ref current)).Number, false, ((TroopRosterElement)(ref current)).WoundedNumber, ((TroopRosterElement)(ref current)).Xp, true, -1);
			}
			mobileParty.RemoveParty();
		}
		else if (val.Party.NumberOfAllMembers < 800)
		{
			mobileParty.Ai.SetDoNotMakeNewDecisions(true);
			mobileParty.SetMoveEscortParty(val);
		}
		else
		{
			mobileParty.Ai.SetDoNotMakeNewDecisions(false);
		}
	}

	public void BanditAILogic()
	{
		foreach (MobileParty value in BanditParty.Values)
		{
			if (value != null)
			{
				Settlement moveGoToSettlement = SettlementHelper.FindNearestVillage((Func<Settlement, bool>)((Settlement x) => x != null), (IMapPoint)(object)value);
				value.SetMoveGoToSettlement(moveGoToSettlement);
			}
		}
	}
}
