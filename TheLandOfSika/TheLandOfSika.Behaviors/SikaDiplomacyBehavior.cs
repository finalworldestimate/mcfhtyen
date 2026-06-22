using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TheLandOfSika.Behaviors;

internal class SikaDiplomacyBehavior : CampaignBehaviorBase
{
	private delegate KingdomDecision KingdomDecisionCreatorDelegate(Clan sponsorClan);

	private const int KingdomDecisionProposalCooldownInDays = 1;

	private const float ClanInterestModifier = 1f;

	private const float DecisionSuccessChanceModifier = 1f;

	private List<KingdomDecision> _kingdomDecisionsList;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)SessionLaunched);
		CampaignEvents.DailyTickClanEvent.AddNonSerializedListener((object)this, (Action<Clan>)DailyTickClan);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)HourlyTick);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)DailyTick);
		CampaignEvents.MakePeace.AddNonSerializedListener((object)this, (Action<IFaction, IFaction>)OnPeaceMade);
		CampaignEvents.WarDeclared.AddNonSerializedListener((object)this, (Action<IFaction, IFaction>)OnWarDeclared);
	}

	private void DailyTickClan(Clan clan)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		CampaignTime val = Campaign.Current.CampaignStartTime;
		if ((float)(int)((CampaignTime)(ref val)).ElapsedDaysUntilNow < 5f || clan.IsEliminated || clan == Clan.PlayerClan || clan.TotalStrength <= 0f || clan.IsBanditFaction || clan.Kingdom == null || clan.Influence < 100f)
		{
			return;
		}
		KingdomDecision val2 = null;
		float randomFloat = MBRandom.RandomFloat;
		int num = ((Kingdom)clan.MapFaction).Clans.Count((Clan x) => x.Influence > 100f);
		float num2 = MathF.Min(0.33f, 1f / ((float)num + 2f));
		num2 *= (((object)clan.Kingdom != Hero.MainHero.MapFaction || Hero.MainHero.Clan.IsUnderMercenaryService) ? 1f : ((clan.Kingdom.Leader == Hero.MainHero) ? 0.5f : 0.75f));
		DiplomacyModel diplomacyModel = Campaign.Current.Models.DiplomacyModel;
		if (randomFloat < num2 && clan.Influence > (float)diplomacyModel.GetInfluenceCostOfProposingPeace())
		{
			val2 = GetRandomPeaceDecision(clan);
		}
		else if (randomFloat < num2 * 2f && clan.Influence > (float)diplomacyModel.GetInfluenceCostOfProposingWar(clan.Kingdom))
		{
			val2 = GetRandomWarDecision(clan);
		}
		else if (randomFloat < num2 * 2.5f && clan.Influence > (float)(diplomacyModel.GetInfluenceCostOfPolicyProposalAndDisavowal() * 4))
		{
			val2 = GetRandomPolicyDecision(clan);
		}
		else if (randomFloat < num2 * 3f && clan.Influence > 700f)
		{
			val2 = GetRandomAnnexationDecision(clan);
		}
		if (val2 != null)
		{
			if (_kingdomDecisionsList == null)
			{
				_kingdomDecisionsList = new List<KingdomDecision>();
			}
			bool flag = false;
			if (val2 is MakePeaceKingdomDecision && ((MakePeaceKingdomDecision)val2).FactionToMakePeaceWith == Hero.MainHero.MapFaction)
			{
				foreach (KingdomDecision kingdomDecisions in _kingdomDecisionsList)
				{
					if (kingdomDecisions is MakePeaceKingdomDecision && (object)kingdomDecisions.Kingdom == Hero.MainHero.MapFaction && (object)((MakePeaceKingdomDecision)kingdomDecisions).FactionToMakePeaceWith == clan.Kingdom)
					{
						val = kingdomDecisions.TriggerTime;
						if (((CampaignTime)(ref val)).IsFuture)
						{
							flag = true;
						}
					}
					if (kingdomDecisions is MakePeaceKingdomDecision && kingdomDecisions.Kingdom == clan.Kingdom && ((MakePeaceKingdomDecision)kingdomDecisions).FactionToMakePeaceWith == Hero.MainHero.MapFaction)
					{
						val = kingdomDecisions.TriggerTime;
						if (((CampaignTime)(ref val)).IsFuture)
						{
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				return;
			}
			bool flag2 = false;
			foreach (KingdomDecision kingdomDecisions2 in _kingdomDecisionsList)
			{
				DeclareWarDecision val3;
				DeclareWarDecision val4;
				MakePeaceKingdomDecision val5;
				MakePeaceKingdomDecision val6;
				if ((val3 = (DeclareWarDecision)(object)((kingdomDecisions2 is DeclareWarDecision) ? kingdomDecisions2 : null)) != null && (val4 = (DeclareWarDecision)(object)((val2 is DeclareWarDecision) ? val2 : null)) != null && val3.FactionToDeclareWarOn == val4.FactionToDeclareWarOn && ((KingdomDecision)val3).ProposerClan.MapFaction == ((KingdomDecision)val4).ProposerClan.MapFaction)
				{
					flag2 = true;
				}
				else if ((val5 = (MakePeaceKingdomDecision)(object)((kingdomDecisions2 is MakePeaceKingdomDecision) ? kingdomDecisions2 : null)) != null && (val6 = (MakePeaceKingdomDecision)(object)((val2 is MakePeaceKingdomDecision) ? val2 : null)) != null && val5.FactionToMakePeaceWith == val6.FactionToMakePeaceWith && ((KingdomDecision)val5).ProposerClan.MapFaction == ((KingdomDecision)val6).ProposerClan.MapFaction)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				_kingdomDecisionsList.Add(val2);
				new KingdomElection(val2);
				clan.Kingdom.AddDecision(val2, false);
			}
		}
		else
		{
			UpdateKingdomDecisions(clan.Kingdom);
		}
	}

	private void HourlyTick()
	{
		if (Campaign.Current != null && Campaign.Current.CampaignBehaviorManager != null && SubModule.IsSikaDiplomacy)
		{
			SubModule.IsSikaDiplomacy = false;
			Campaign.Current.CampaignBehaviorManager.RemoveBehavior<KingdomDecisionProposalBehavior>();
		}
		if (Clan.PlayerClan.Kingdom != null)
		{
			UpdateKingdomDecisions(Clan.PlayerClan.Kingdom);
		}
	}

	private void DailyTick()
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		CampaignTime val2;
		foreach (Kingdom kingdom in Kingdom.All)
		{
			int count = ((IEnumerable<Kingdom>)Kingdom.All).Where((Kingdom x) => x.IsAtWarWith((IFaction)(object)kingdom)).ToList().Count;
			Clan rulingClan = kingdom.RulingClan;
			Kingdom val = null;
			float num = -100f;
			if (count < 1)
			{
				foreach (Kingdom item in Kingdom.All)
				{
					if (kingdom == item || kingdom.IsEliminated || item.IsEliminated || item == Clan.PlayerClan.Kingdom || kingdom.IsAtWarWith((IFaction)(object)kingdom))
					{
						continue;
					}
					val2 = kingdom.GetStanceWith((IFaction)(object)kingdom).PeaceDeclarationDate;
					if (((CampaignTime)(ref val2)).ElapsedDaysUntilNow > 7f)
					{
						DeclareWarDecision val3 = new DeclareWarDecision(rulingClan, (IFaction)(object)item);
						if (val3.CalculateSupport(rulingClan) > num)
						{
							val = item;
						}
					}
				}
			}
			if (val != null && kingdom != null && kingdom.RulingClan != Clan.PlayerClan)
			{
				FactionManager.DeclareWar((IFaction)(object)kingdom, (IFaction)(object)val, false);
				DeclareWarDecision val4 = new DeclareWarDecision(rulingClan, (IFaction)(object)val);
				TextObject val5 = new TextObject("{=strTheLandOfSikaInformationMessage1001} after a period of recuperation, declare war on ", (Dictionary<string, object>)null);
				TextObject val6 = new TextObject("{=strTheLandOfSikaInformationMessage1002}.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(string.Format(((object)kingdom.Name)?.ToString() + ((object)val5).ToString() + ((object)val.Name)?.ToString() + ((object)val6).ToString()), Colors.Red));
			}
		}
		if (_kingdomDecisionsList == null)
		{
			return;
		}
		int count2 = _kingdomDecisionsList.Count;
		int num2 = 0;
		for (int num3 = 0; num3 < count2; num3++)
		{
			val2 = _kingdomDecisionsList[num3 - num2].TriggerTime;
			if (((CampaignTime)(ref val2)).ElapsedDaysUntilNow > 20f)
			{
				_kingdomDecisionsList.RemoveAt(num3 - num2);
				num2++;
			}
		}
	}

	public void UpdateKingdomDecisions(Kingdom kingdom)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		List<KingdomDecision> list = new List<KingdomDecision>();
		List<KingdomDecision> list2 = new List<KingdomDecision>();
		foreach (KingdomDecision unresolvedDecision in kingdom.UnresolvedDecisions)
		{
			if (unresolvedDecision.ShouldBeCancelled())
			{
				list.Add(unresolvedDecision);
				continue;
			}
			CampaignTime triggerTime = unresolvedDecision.TriggerTime;
			if (((CampaignTime)(ref triggerTime)).IsPast && !unresolvedDecision.NeedsPlayerResolution)
			{
				list2.Add(unresolvedDecision);
			}
		}
		foreach (KingdomDecision item in list)
		{
			kingdom.RemoveDecision(item);
			bool flag = item.DetermineChooser().Leader.IsHumanPlayerCharacter || item.DetermineSupporters().Any((Supporter x) => x.IsPlayer);
			bool flag2 = flag;
			((CampaignEventReceiver)CampaignEventDispatcher.Instance).OnKingdomDecisionCancelled(item, flag2);
		}
		foreach (KingdomDecision item2 in list2)
		{
			new KingdomElection(item2).StartElectionWithoutPlayer();
		}
	}

	private void OnPeaceMade(IFaction side1Faction, IFaction side2Faction)
	{
		HandleDiplomaticChangeBetweenFactions(side1Faction, side2Faction);
	}

	private void OnWarDeclared(IFaction side1Faction, IFaction side2Faction)
	{
		HandleDiplomaticChangeBetweenFactions(side1Faction, side2Faction);
	}

	private void HandleDiplomaticChangeBetweenFactions(IFaction side1Faction, IFaction side2Faction)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (side1Faction.IsKingdomFaction && side2Faction.IsKingdomFaction)
		{
			UpdateKingdomDecisions((Kingdom)side1Faction);
			UpdateKingdomDecisions((Kingdom)side2Faction);
		}
	}

	private KingdomDecision GetRandomWarDecision(Clan clan)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		KingdomDecision result = null;
		Kingdom kingdom = clan.Kingdom;
		if (kingdom.UnresolvedDecisions.FirstOrDefault((KingdomDecision x) => x is DeclareWarDecision) != null)
		{
			return null;
		}
		Kingdom randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All, (Func<Kingdom, bool>)delegate(Kingdom x)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			int result2;
			if (x != kingdom && !x.IsAtWarWith((IFaction)(object)kingdom))
			{
				CampaignTime peaceDeclarationDate = x.GetStanceWith((IFaction)(object)kingdom).PeaceDeclarationDate;
				result2 = ((((CampaignTime)(ref peaceDeclarationDate)).ElapsedDaysUntilNow > 20f) ? 1 : 0);
			}
			else
			{
				result2 = 0;
			}
			return (byte)result2 != 0;
		});
		if (randomElementWithPredicate != null && ConsiderWar(clan, kingdom, (IFaction)(object)randomElementWithPredicate))
		{
			result = (KingdomDecision)new DeclareWarDecision(clan, (IFaction)(object)randomElementWithPredicate);
		}
		return result;
	}

	private KingdomDecision GetRandomPeaceDecision(Clan clan)
	{
		KingdomDecision result = null;
		Kingdom kingdom = clan.Kingdom;
		if (kingdom.UnresolvedDecisions.FirstOrDefault((KingdomDecision x) => x is MakePeaceKingdomDecision) != null)
		{
			return null;
		}
		Kingdom randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<Kingdom>((IReadOnlyList<Kingdom>)Kingdom.All, (Func<Kingdom, bool>)((Kingdom x) => x.IsAtWarWith((IFaction)(object)kingdom)));
		if (randomElementWithPredicate != null && ConsiderPeace(clan, randomElementWithPredicate.RulingClan, kingdom, (IFaction)(object)randomElementWithPredicate, out var decision))
		{
			result = (KingdomDecision)(object)decision;
		}
		return result;
	}

	private bool ConsiderWar(Clan clan, Kingdom kingdom, IFaction otherFaction)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		int num = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfProposingWar(kingdom) / 2;
		if (clan.Influence < (float)num)
		{
			return false;
		}
		DeclareWarDecision val = new DeclareWarDecision(clan, otherFaction);
		if (val.CalculateSupport(clan) > 50f)
		{
			float kingdomSupportForDecision = GetKingdomSupportForDecision((KingdomDecision)(object)val);
			if (MBRandom.RandomFloat < 1.4f * kingdomSupportForDecision - 0.55f)
			{
				return true;
			}
		}
		return false;
	}

	private float GetKingdomSupportForWar(Clan clan, Kingdom kingdom, IFaction otherFaction)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return new KingdomElection((KingdomDecision)new DeclareWarDecision(clan, otherFaction)).GetLikelihoodForSponsor(clan);
	}

	private bool ConsiderPeace(Clan clan, Clan otherClan, Kingdom kingdom, IFaction otherFaction, out MakePeaceKingdomDecision decision)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected O, but got Unknown
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Expected O, but got Unknown
		decision = null;
		int influenceCostOfProposingPeace = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfProposingPeace();
		StanceLink stanceWith = kingdom.GetStanceWith(otherFaction);
		float num = -1f;
		float num2 = 25f;
		int count = ((IEnumerable<Kingdom>)Kingdom.All).Where((Kingdom x) => x.IsAtWarWith((IFaction)(object)kingdom)).ToList().Count;
		if (count > 1)
		{
			num2 -= (float)(count * 5);
		}
		if (stanceWith != null && stanceWith.IsAtWar)
		{
			CampaignTime warStartDate = stanceWith.WarStartDate;
			num = ((CampaignTime)(ref warStartDate)).ElapsedDaysUntilNow;
		}
		if (clan.Influence < (float)influenceCostOfProposingPeace || num < num2)
		{
			return false;
		}
		int num3 = ((Barterable)new PeaceBarterable(clan.Leader, (IFaction)(object)kingdom, otherFaction, CampaignTime.Years(1f))).GetValueForFaction(otherFaction);
		int num4 = -num3;
		if (clan.MapFaction == Hero.MainHero.MapFaction && otherFaction is Kingdom)
		{
			foreach (Clan clan2 in ((Kingdom)otherFaction).Clans)
			{
				if (clan2.Leader != clan2.MapFaction.Leader)
				{
					int valueForFaction = ((Barterable)new PeaceBarterable(clan2.Leader, (IFaction)(object)kingdom, otherFaction, CampaignTime.Years(1f))).GetValueForFaction((IFaction)(object)clan2);
					if (valueForFaction < num3)
					{
						num3 = valueForFaction;
					}
				}
			}
			num4 = -num3;
		}
		else
		{
			num4 += 30000;
		}
		if (otherFaction is Clan && num4 < 0)
		{
			num4 = 0;
		}
		float num5 = 0.5f;
		if (otherFaction == Hero.MainHero.MapFaction)
		{
			PeaceBarterable val = new PeaceBarterable(clan.MapFaction.Leader, (IFaction)(object)kingdom, otherFaction, CampaignTime.Years(1f));
			int num6 = ((Barterable)val).GetValueForFaction(clan.MapFaction);
			int num7 = 0;
			int num8 = 1;
			if (clan.MapFaction is Kingdom)
			{
				foreach (Clan clan3 in ((Kingdom)clan.MapFaction).Clans)
				{
					if (clan3.Leader != clan3.MapFaction.Leader)
					{
						int valueForFaction2 = ((Barterable)val).GetValueForFaction((IFaction)(object)clan3);
						if (valueForFaction2 < num6)
						{
							num6 = valueForFaction2;
						}
						num7 += valueForFaction2;
						num8++;
					}
				}
			}
			float num9 = (float)num7 / (float)num8;
			int num10 = (int)(0.65f * num9 + 0.35f * (float)num6);
			if (num10 > num4)
			{
				num4 = num10;
				num5 = 0.2f;
			}
		}
		int num11 = num4;
		if (num4 > -5000 && num4 < 5000)
		{
			num4 = 0;
		}
		int dailyTributeForValue = Campaign.Current.Models.DiplomacyModel.GetDailyTributeForValue(num4);
		decision = new MakePeaceKingdomDecision(clan, otherFaction, dailyTributeForValue, true);
		if (decision.CalculateSupport(clan) > 5f)
		{
			float kingdomSupportForDecision = GetKingdomSupportForDecision((KingdomDecision)(object)decision);
			if (MBRandom.RandomFloat < 2f * (kingdomSupportForDecision - num5))
			{
				if (otherFaction == Hero.MainHero.MapFaction)
				{
					num4 = num11 + 15000;
					if (num4 > -5000 && num4 < 5000)
					{
						num4 = 0;
					}
					int dailyTributeForValue2 = Campaign.Current.Models.DiplomacyModel.GetDailyTributeForValue(num4);
					decision = new MakePeaceKingdomDecision(clan, otherFaction, dailyTributeForValue2, true);
				}
				return true;
			}
		}
		return false;
	}

	private float GetKingdomSupportForPeace(Clan clan, Clan otherClan, Kingdom kingdom, IFaction otherFaction)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		int num = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfProposingPeace() / 2;
		int num2 = -((Barterable)new PeaceBarterable(clan.Leader, (IFaction)(object)kingdom, otherFaction, CampaignTime.Years(1f))).GetValueForFaction(otherFaction);
		if (otherFaction is Clan && num2 < 0)
		{
			num2 = 0;
		}
		if (num2 > -5000 && num2 < 5000)
		{
			num2 = 0;
		}
		int dailyTributeForValue = Campaign.Current.Models.DiplomacyModel.GetDailyTributeForValue(num2);
		return new KingdomElection((KingdomDecision)new MakePeaceKingdomDecision(clan, otherFaction, dailyTributeForValue, true)).GetLikelihoodForSponsor(clan);
	}

	private KingdomDecision GetRandomPolicyDecision(Clan clan)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		KingdomDecision result = null;
		Kingdom kingdom = clan.Kingdom;
		if (kingdom.UnresolvedDecisions.FirstOrDefault((KingdomDecision x) => x is KingdomPolicyDecision) != null)
		{
			return null;
		}
		if (clan.Influence < 200f)
		{
			return null;
		}
		PolicyObject randomElement = Extensions.GetRandomElement<PolicyObject>((IReadOnlyList<PolicyObject>)PolicyObject.All);
		bool flag = kingdom.ActivePolicies.Contains(randomElement);
		if (ConsiderPolicy(clan, kingdom, randomElement, flag))
		{
			result = (KingdomDecision)new KingdomPolicyDecision(clan, randomElement, flag);
		}
		return result;
	}

	private bool ConsiderPolicy(Clan clan, Kingdom kingdom, PolicyObject policy, bool invert)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		int influenceCostOfPolicyProposalAndDisavowal = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfPolicyProposalAndDisavowal();
		if (clan.Influence < (float)influenceCostOfPolicyProposalAndDisavowal)
		{
			return false;
		}
		KingdomPolicyDecision val = new KingdomPolicyDecision(clan, policy, invert);
		if (val.CalculateSupport(clan) > 50f)
		{
			float kingdomSupportForDecision = GetKingdomSupportForDecision((KingdomDecision)(object)val);
			if ((double)MBRandom.RandomFloat < (double)kingdomSupportForDecision - 0.55)
			{
				return true;
			}
		}
		return false;
	}

	private float GetKingdomSupportForPolicy(Clan clan, Kingdom kingdom, PolicyObject policy, bool invert)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfPolicyProposalAndDisavowal();
		return new KingdomElection((KingdomDecision)new KingdomPolicyDecision(clan, policy, invert)).GetLikelihoodForSponsor(clan);
	}

	private KingdomDecision GetRandomAnnexationDecision(Clan clan)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		KingdomDecision result = null;
		Kingdom kingdom = clan.Kingdom;
		if (kingdom.UnresolvedDecisions.FirstOrDefault((KingdomDecision x) => x is KingdomPolicyDecision) != null)
		{
			return null;
		}
		if (clan.Influence < 300f)
		{
			return null;
		}
		Clan randomElement = Extensions.GetRandomElement<Clan>(kingdom.Clans);
		if (randomElement != null && randomElement != clan && randomElement.GetRelationWithClan(clan) < -25)
		{
			if (randomElement.Fiefs.Count == 0)
			{
				return null;
			}
			Town randomElement2 = Extensions.GetRandomElement<Town>((IReadOnlyList<Town>)randomElement.Fiefs);
			if (ConsiderAnnex(clan, kingdom, randomElement, randomElement2))
			{
				result = (KingdomDecision)new SettlementClaimantPreliminaryDecision(clan, ((SettlementComponent)randomElement2).Settlement);
			}
		}
		return result;
	}

	private bool ConsiderAnnex(Clan clan, Kingdom kingdom, Clan targetClan, Town targetSettlement)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		int influenceCostOfAnnexation = Campaign.Current.Models.DiplomacyModel.GetInfluenceCostOfAnnexation(kingdom);
		if (clan.Influence < (float)influenceCostOfAnnexation)
		{
			return false;
		}
		SettlementClaimantPreliminaryDecision val = new SettlementClaimantPreliminaryDecision(clan, ((SettlementComponent)targetSettlement).Settlement);
		if (val.CalculateSupport(clan) > 50f)
		{
			float kingdomSupportForDecision = GetKingdomSupportForDecision((KingdomDecision)(object)val);
			if ((double)MBRandom.RandomFloat < (double)kingdomSupportForDecision - 0.6)
			{
				return true;
			}
		}
		return false;
	}

	private float GetKingdomSupportForDecision(KingdomDecision decision)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return new KingdomElection(decision).GetLikelihoodForOutcome(0);
	}

	private void SessionLaunched(CampaignGameStarter starter)
	{
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<List<KingdomDecision>>("_kingdomDecisionsList", ref _kingdomDecisionsList);
	}
}
