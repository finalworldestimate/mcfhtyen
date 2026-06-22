using System.Collections.Generic;
using BaseOverhaul.GameData;
using QuestSystem.QuestManager;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace TheLandOfSika.SceneMissionLogic;

public class BattleResourcesLogic : MissionLogic
{
	private int foodNumbers;

	private int treeNumbers;

	private int rockNumbers;

	public override void AfterStart()
	{
		if (IsInBattle())
		{
			bool flag = !IsInArena();
			bool flag2 = QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 4;
			if (flag && flag2)
			{
				SetAllResources();
			}
		}
	}

	public override void OnMissionResultReady(MissionResult missionResult)
	{
		bool playerVictory = missionResult.PlayerVictory;
		bool flag = QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 4;
		if (playerVictory && flag)
		{
			GetAllResources();
		}
	}

	private void SetAllResources()
	{
		ResourcesNums();
	}

	public void GetAllResources()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		int num = foodNumbers / 10;
		int num2 = MBRandom.RandomInt(num, foodNumbers);
		int num3 = treeNumbers / 10;
		int num4 = MBRandom.RandomInt(num3, treeNumbers);
		int num5 = rockNumbers / 10;
		int num6 = MBRandom.RandomInt(num5, rockNumbers);
		GameResourcesData.instance.PlayerFood += num2;
		GameResourcesData.instance.PlayerTree += num4;
		GameResourcesData.instance.PlayerRock += num6;
		TextObject val = new TextObject("{=strTheLandOfSikaInformationMessage1101}Your troops collected some resources from the battlefield. Food: ", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strTheLandOfSikaInformationMessage1102}, wood: ", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strTheLandOfSikaInformationMessage1103} and stone: ", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString() + num2 + ((object)val2)?.ToString() + num4 + ((object)val3)?.ToString() + num6, Colors.Green));
	}

	private void ResourcesNums()
	{
		float num = SelfTotalStrength();
		int num2 = (int)EnemyTotalStrength();
		num2 -= (foodNumbers = MBRandom.RandomInt(0, num2));
		num2 -= (treeNumbers = MBRandom.RandomInt(0, num2));
		rockNumbers = num2;
	}

	private float EnemyTotalStrength()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		float num = 0f;
		MobileParty mainParty = MobileParty.MainParty;
		if ((int)mainParty.MapEvent.PlayerSide == 1)
		{
			MapEventSide defenderSide = mainParty.MapEvent.DefenderSide;
			foreach (MapEventParty party in defenderSide.Parties)
			{
				num += party.Party.TotalStrength;
			}
		}
		else if ((int)mainParty.MapEvent.PlayerSide == 0)
		{
			MapEventSide attackerSide = mainParty.MapEvent.AttackerSide;
			foreach (MapEventParty party2 in attackerSide.Parties)
			{
				num += party2.Party.TotalStrength;
			}
		}
		return num;
	}

	private float SelfTotalStrength()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		float num = 0f;
		MobileParty mainParty = MobileParty.MainParty;
		if ((int)mainParty.MapEvent.PlayerSide == 1)
		{
			MapEventSide attackerSide = mainParty.MapEvent.AttackerSide;
			foreach (MapEventParty party in attackerSide.Parties)
			{
				num += party.Party.TotalStrength;
			}
		}
		else if ((int)mainParty.MapEvent.PlayerSide == 0)
		{
			MapEventSide defenderSide = mainParty.MapEvent.DefenderSide;
			foreach (MapEventParty party2 in defenderSide.Parties)
			{
				num += party2.Party.TotalStrength;
			}
		}
		return num;
	}

	public bool IsInBattle()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		return (int)((MissionBehavior)this).Mission.Mode == 2 || (int)((MissionBehavior)this).Mission.Mode == 6;
	}

	private bool IsInArena()
	{
		Mission current = Mission.Current;
		return current.SceneName.Contains("arena");
	}
}
