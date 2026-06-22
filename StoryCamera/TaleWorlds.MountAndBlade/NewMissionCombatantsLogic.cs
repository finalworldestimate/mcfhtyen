using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade;

public class NewMissionCombatantsLogic : MissionLogic
{
	public bool f = true;

	private IEnumerable<IBattleCombatant> _battleCombatants;

	private IBattleCombatant _playerBattleCombatant;

	private IBattleCombatant _defenderLeaderBattleCombatant;

	private IBattleCombatant _attackerLeaderBattleCombatant;

	private MissionTeamAITypeEnum _teamAIType;

	private bool _isPlayerSergeant;

	public BattleSideEnum PlayerSide
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (_playerBattleCombatant == null)
			{
				return (BattleSideEnum)(-1);
			}
			if (_playerBattleCombatant != null)
			{
				return (BattleSideEnum)1;
			}
			return (BattleSideEnum)0;
		}
	}

	public override void AfterStart()
	{
		Mission.Current.Teams.Add((BattleSideEnum)0, uint.MaxValue, uint.MaxValue, (Banner)null, true, false, true);
		Mission.Current.Teams.ReflectionAttribute<TeamCollection, Team>("PlayerEnemy", ((ReadOnlyCollection<Team>)(object)Mission.Current.Teams)[1]);
		Mission.Current.PlayerTeam.SetIsEnemyOf(Mission.Current.PlayerEnemyTeam, true);
		Mission.Current.PlayerEnemyTeam.SetIsEnemyOf(Mission.Current.PlayerTeam, true);
	}

	public override void OnMissionTick(float dt)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Invalid comparison between Unknown and I4
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Invalid comparison between Unknown and I4
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Invalid comparison between Unknown and I4
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Expected I4, but got Unknown
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Expected O, but got Unknown
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Expected I4, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Invalid comparison between Unknown and I4
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Invalid comparison between Unknown and I4
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Invalid comparison between Unknown and I4
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Invalid comparison between Unknown and I4
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Expected O, but got Unknown
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Expected O, but got Unknown
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Expected O, but got Unknown
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Expected O, but got Unknown
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Invalid comparison between Unknown and I4
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Invalid comparison between Unknown and I4
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Expected O, but got Unknown
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Invalid comparison between Unknown and I4
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Expected O, but got Unknown
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Invalid comparison between Unknown and I4
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Expected O, but got Unknown
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Expected O, but got Unknown
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Invalid comparison between Unknown and I4
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Expected O, but got Unknown
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Expected O, but got Unknown
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Expected O, but got Unknown
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Expected O, but got Unknown
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Invalid comparison between Unknown and I4
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Invalid comparison between Unknown and I4
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Expected O, but got Unknown
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Expected O, but got Unknown
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Invalid comparison between Unknown and I4
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Expected O, but got Unknown
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Expected O, but got Unknown
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Expected O, but got Unknown
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Expected O, but got Unknown
		TroopRosterElement val2 = default(TroopRosterElement);
		TroopRosterElement val5 = default(TroopRosterElement);
		while (f)
		{
			f = false;
			IEnumerable<IBattleCombatant> enumerable = new List<IBattleCombatant>();
			MobileParty val = new MobileParty();
			foreach (Agent teamAgent in ((ReadOnlyCollection<Team>)(object)Mission.Current.Teams)[1].TeamAgents)
			{
				((TroopRosterElement)(ref val2))._002Ector((CharacterObject)teamAgent.Character);
				val.MemberRoster.Add(val2);
			}
			PartyBase val3 = new PartyBase(val);
			MobileParty val4 = new MobileParty();
			foreach (Agent teamAgent2 in ((ReadOnlyCollection<Team>)(object)Mission.Current.Teams)[0].TeamAgents)
			{
				((TroopRosterElement)(ref val5))._002Ector((CharacterObject)teamAgent2.Character);
				val4.MemberRoster.Add(val5);
			}
			PartyBase mainParty = PartyBase.MainParty;
			enumerable = (IEnumerable<IBattleCombatant>)(object)new IBattleCombatant[2]
			{
				(IBattleCombatant)val3,
				(IBattleCombatant)mainParty
			};
			_battleCombatants = enumerable;
			_playerBattleCombatant = (IBattleCombatant)(object)mainParty;
			_defenderLeaderBattleCombatant = (IBattleCombatant)(object)val3;
			_attackerLeaderBattleCombatant = (IBattleCombatant)(object)mainParty;
			_teamAIType = (MissionTeamAITypeEnum)1;
			_isPlayerSergeant = true;
			Mission.Current.MissionTeamAIType = _teamAIType;
			if ((int)_playerBattleCombatant.Side == 0 && _playerBattleCombatant != _defenderLeaderBattleCombatant)
			{
				((MissionBehavior)this).Mission.Teams.Add((BattleSideEnum)0, _playerBattleCombatant.PrimaryColorPair.Item1, _playerBattleCombatant.PrimaryColorPair.Item2, _playerBattleCombatant.Banner, true, false, true);
			}
			else
			{
				((MissionBehavior)this).Mission.Teams.Add((BattleSideEnum)0, _defenderLeaderBattleCombatant.PrimaryColorPair.Item1, _defenderLeaderBattleCombatant.PrimaryColorPair.Item2, _defenderLeaderBattleCombatant.Banner, true, false, true);
			}
			if ((int)_playerBattleCombatant.Side == 1 && _playerBattleCombatant != _attackerLeaderBattleCombatant)
			{
				((MissionBehavior)this).Mission.Teams.Add((BattleSideEnum)1, _playerBattleCombatant.PrimaryColorPair.Item1, _playerBattleCombatant.PrimaryColorPair.Item2, _playerBattleCombatant.Banner, true, false, true);
			}
			else
			{
				((MissionBehavior)this).Mission.Teams.Add((BattleSideEnum)1, _attackerLeaderBattleCombatant.PrimaryColorPair.Item1, _attackerLeaderBattleCombatant.PrimaryColorPair.Item2, _attackerLeaderBattleCombatant.Banner, true, false, true);
			}
			BattleSideEnum side = _playerBattleCombatant.Side;
			if ((int)side > 0)
			{
				if ((int)side != 1)
				{
					break;
				}
				((MissionBehavior)this).Mission.PlayerTeam = ((MissionBehavior)this).Mission.AttackerTeam;
				if (_battleCombatants == null)
				{
					break;
				}
				{
					foreach (IBattleCombatant battleCombatant in _battleCombatants)
					{
						if (battleCombatant != _playerBattleCombatant && (int)battleCombatant.Side == 1 && !_isPlayerSergeant)
						{
							((MissionBehavior)this).Mission.Teams.Add((BattleSideEnum)1, battleCombatant.PrimaryColorPair.Item1, battleCombatant.PrimaryColorPair.Item2, battleCombatant.Banner, true, false, true);
							break;
						}
					}
					break;
				}
			}
			((MissionBehavior)this).Mission.PlayerTeam = ((MissionBehavior)this).Mission.DefenderTeam;
			if (_battleCombatants != null)
			{
				foreach (IBattleCombatant battleCombatant2 in _battleCombatants)
				{
					if (battleCombatant2 != _playerBattleCombatant && (int)battleCombatant2.Side == 0 && !_isPlayerSergeant)
					{
						((MissionBehavior)this).Mission.Teams.Add((BattleSideEnum)0, battleCombatant2.PrimaryColorPair.Item1, battleCombatant2.PrimaryColorPair.Item2, battleCombatant2.Banner, true, false, true);
						break;
					}
				}
			}
			MissionTeamAITypeEnum teamAIType = _teamAIType;
			MissionTeamAITypeEnum val6 = teamAIType;
			switch (val6 - 1)
			{
			case 0:
				foreach (Team item in (ReadOnlyCollection<Team>)(object)Mission.Current.Teams)
				{
					item.AddTeamAI((TeamAIComponent)new TeamAIGeneral(((MissionBehavior)this).Mission, item, 10f, 1f), false);
				}
				break;
			case 1:
				foreach (Team item2 in (ReadOnlyCollection<Team>)(object)Mission.Current.Teams)
				{
					if ((int)item2.Side == 1)
					{
						item2.AddTeamAI((TeamAIComponent)new TeamAISiegeAttacker(((MissionBehavior)this).Mission, item2, 5f, 1f), false);
					}
					if ((int)item2.Side == 0)
					{
						item2.AddTeamAI((TeamAIComponent)new TeamAISiegeDefender(((MissionBehavior)this).Mission, item2, 5f, 1f), false);
					}
				}
				break;
			case 2:
				foreach (Team item3 in (ReadOnlyCollection<Team>)(object)Mission.Current.Teams)
				{
					if ((int)item3.Side == 1)
					{
						item3.AddTeamAI((TeamAIComponent)new TeamAISallyOutDefender(((MissionBehavior)this).Mission, item3, 5f, 1f), false);
					}
					else
					{
						item3.AddTeamAI((TeamAIComponent)new TeamAISallyOutAttacker(((MissionBehavior)this).Mission, item3, 5f, 1f), false);
					}
				}
				break;
			}
			if (!((IEnumerable<Team>)Mission.Current.Teams).Any())
			{
				continue;
			}
			MissionTeamAITypeEnum missionTeamAIType = Mission.Current.MissionTeamAIType;
			MissionTeamAITypeEnum val7 = missionTeamAIType;
			switch ((int)val7)
			{
			case 0:
				foreach (Team item4 in ((IEnumerable<Team>)Mission.Current.Teams).Where((Team t) => t.HasTeamAi))
				{
					item4.AddTacticOption((TacticComponent)new TacticCharge(item4));
				}
				break;
			case 1:
				foreach (Team team in ((IEnumerable<Team>)Mission.Current.Teams).Where((Team t) => t.HasTeamAi))
				{
					int num = _battleCombatants.Where((IBattleCombatant bc) => bc.Side == team.Side).Max((IBattleCombatant bcs) => bcs.GetTacticsSkillAmount());
					team.AddTacticOption((TacticComponent)new TacticCharge(team));
					if ((float)num >= 20f)
					{
						team.AddTacticOption((TacticComponent)new TacticFullScaleAttack(team));
						if ((int)team.Side == 0)
						{
							team.AddTacticOption((TacticComponent)new TacticDefensiveEngagement(team));
							team.AddTacticOption((TacticComponent)new TacticDefensiveLine(team));
						}
						if ((int)team.Side == 1)
						{
							team.AddTacticOption((TacticComponent)new TacticRangedHarrassmentOffensive(team));
						}
					}
					if ((float)num >= 50f)
					{
						team.AddTacticOption((TacticComponent)new TacticFrontalCavalryCharge(team));
						if ((int)team.Side == 0)
						{
							team.AddTacticOption((TacticComponent)new TacticDefensiveRing(team));
							team.AddTacticOption((TacticComponent)new TacticHoldChokePoint(team));
						}
						if ((int)team.Side == 1)
						{
							team.AddTacticOption((TacticComponent)new TacticCoordinatedRetreat(team));
						}
					}
				}
				break;
			case 2:
				foreach (Team item5 in ((IEnumerable<Team>)Mission.Current.Teams).Where((Team t) => t.HasTeamAi))
				{
					if ((int)item5.Side == 1)
					{
						item5.AddTacticOption((TacticComponent)new TacticBreachWalls(item5));
					}
					if ((int)item5.Side == 0)
					{
						item5.AddTacticOption((TacticComponent)new TacticDefendCastle(item5));
					}
				}
				break;
			case 3:
				foreach (Team item6 in ((IEnumerable<Team>)Mission.Current.Teams).Where((Team t) => t.HasTeamAi))
				{
					if ((int)item6.Side == 0)
					{
						item6.AddTacticOption((TacticComponent)new TacticSallyOutHitAndRun(item6));
					}
					if ((int)item6.Side == 1)
					{
						item6.AddTacticOption((TacticComponent)new TacticSallyOutDefense(item6));
					}
					item6.AddTacticOption((TacticComponent)new TacticCharge(item6));
				}
				break;
			}
			foreach (Team item7 in (ReadOnlyCollection<Team>)(object)((MissionBehavior)this).Mission.Teams)
			{
				item7.QuerySystem.Expire();
				item7.ResetTactic();
			}
		}
	}

	public Banner GetBannerForSide(BattleSideEnum side)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)side > 0)
		{
			return _attackerLeaderBattleCombatant.Banner;
		}
		return _defenderLeaderBattleCombatant.Banner;
	}

	public override void OnBehaviorInitialize()
	{
		((MissionBehavior)this).OnBehaviorInitialize();
	}

	public override void EarlyStart()
	{
	}

	public IEnumerable<IBattleCombatant> GetAllCombatants()
	{
		foreach (IBattleCombatant battleCombatant in _battleCombatants)
		{
			yield return battleCombatant;
		}
	}
}
