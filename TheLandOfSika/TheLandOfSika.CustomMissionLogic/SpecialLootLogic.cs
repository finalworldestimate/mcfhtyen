using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.CustomMissionLogic;

public class SpecialLootLogic : MissionLogic
{
	public static bool _enableLog = true;

	private static int _probability = 0;

	private static List<ItemObject> _defaultItemPool = new List<ItemObject>();

	private static List<ItemObject> _customItemPool = new List<ItemObject>();

	private List<ItemObject> _finalItemPool = new List<ItemObject>();

	private static bool _defaultItemPoolEnable = true;

	private static bool _customItemPoolEnable = false;

	private static string _levelItem = "";

	public override void AfterStart()
	{
		if (IsInBattle() && !IsInArena())
		{
			SetSpecialLoot();
		}
	}

	public override void OnMissionResultReady(MissionResult missionResult)
	{
		if (missionResult.PlayerVictory)
		{
			GetSpecialLoot();
		}
	}

	private static bool IsInArena()
	{
		Mission current = Mission.Current;
		return current.SceneName.Contains("arena");
	}

	private void SetSpecialLoot()
	{
		CalculateProbability();
		if (_defaultItemPoolEnable)
		{
			SetDefaultSpecialLootPool();
		}
		if (_customItemPoolEnable)
		{
			SetCustomSpecialLootPool();
		}
		JoinSpecialLootPool();
	}

	public void GetSpecialLoot()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		Random random = new Random();
		int num = random.Next(1, 101);
		if (num <= _probability && _finalItemPool.Count > 0)
		{
			int index = random.Next(_finalItemPool.Count);
			ItemObject val = _finalItemPool[index];
			TextObject val2 = new TextObject("{=strSikaInformationMessage1001}You get a ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strSikaInformationMessage1002}sepcial spoil: ", (Dictionary<string, object>)null);
			string text = ((object)val2).ToString() + _levelItem + ((object)val3).ToString();
			TextObject val4 = new TextObject(text + (object)val.Name, (Dictionary<string, object>)null);
			if (_enableLog)
			{
				InformationManager.DisplayMessage(new InformationMessage(((object)val4).ToString(), new Color(1f, 0f, 0f, 1f)));
			}
			PartyBase.MainParty.ItemRoster.AddToCounts(val, 1);
		}
	}

	private void CalculateProbability()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		float player = SelfTotalStrength();
		float enemy = EnemyTotalStrength();
		int num = 5;
		TextObject val = new TextObject("{=special_loot_player_strength}Player Strength: " + player, (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=special_loot_enemy_strength}Enemy Strength: " + enemy, (Dictionary<string, object>)null);
		_probability = GetStrengthDifferenceProbability(enemy, player) * num;
		if (_probability > 100)
		{
			_probability = 100;
		}
		else if (_probability < 1)
		{
			_probability = 1;
		}
		TextObject val3 = new TextObject("{=special_loot_probability}Special Loot Probability: " + _probability + "%", (Dictionary<string, object>)null);
	}

	private int GetStrengthDifferenceProbability(float enemy, float player)
	{
		float num = enemy / player;
		if (num >= 100f)
		{
			return 100;
		}
		return (int)num;
	}

	private int GetPartyRoguerySkill()
	{
		Hero mainPartySkillCounsellor = MobileParty.GetMainPartySkillCounsellor(DefaultSkills.Roguery);
		int result = 0;
		if (mainPartySkillCounsellor != null)
		{
			result = mainPartySkillCounsellor.GetSkillValue(DefaultSkills.Roguery);
		}
		return result;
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

	private void SetDefaultSpecialLootPool()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		string text = "Tier";
		int num = 5;
		int value = 70000;
		string text2 = text;
		string text3 = text2;
		TextObject val = new TextObject("{=strSikaInformationMessage1003}Normal", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strSikaInformationMessage1004}Nice", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strSikaInformationMessage1005}Rare", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strSikaInformationMessage1006}Delicate", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strSikaInformationMessage1007}Gorgeous", (Dictionary<string, object>)null);
		if (!(text3 == "Value"))
		{
			float num2 = EnemyTotalStrength();
			if (num2 > 50f)
			{
				_levelItem = ((object)val).ToString();
				_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Tier == GetItemTier(2)).ToList();
			}
			else if (num2 > 100f)
			{
				_levelItem = ((object)val2).ToString();
				_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Tier == GetItemTier(3)).ToList();
			}
			else if (num2 > 200f)
			{
				_levelItem = ((object)val3).ToString();
				_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Tier == GetItemTier(4)).ToList();
			}
			else if (num2 > 300f)
			{
				_levelItem = ((object)val4).ToString();
				_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Tier == GetItemTier(5)).ToList();
			}
			else if (num2 > 500f)
			{
				_levelItem = ((object)val5).ToString();
				_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Tier == GetItemTier(6)).ToList();
			}
		}
		else if (true)
		{
			_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Value >= value && !x.IsCraftedByPlayer).ToList();
		}
		else
		{
			_defaultItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.Value >= value).ToList();
		}
	}

	private void SetCustomItemAsUnique()
	{
		string[] customItemId = SubModule.sikaConfig.CustomItemId;
		string[] array = customItemId;
		foreach (string text in array)
		{
			ItemObject val = MBObjectManager.Instance.GetObject<ItemObject>(text);
			if (val != null)
			{
				PropertyInfo propertyInfo = (PropertyInfo)GetInstanceProperty<ItemObject>(val, "IsUniqueItem");
				propertyInfo.SetValue(val, true);
			}
		}
	}

	private void SetCustomSpecialLootPool()
	{
		SetCustomItemAsUnique();
		_customItemPool = ((IEnumerable<ItemObject>)Items.All).Where((ItemObject x) => x.IsUniqueItem).ToList();
	}

	private void JoinSpecialLootPool()
	{
		if (_defaultItemPool.Count > 0)
		{
			_finalItemPool.AddRange(_defaultItemPool);
		}
		if (_customItemPool.Count > 0)
		{
			_finalItemPool.AddRange(_customItemPool);
		}
	}

	private ItemTiers GetItemTier(int tier)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		return (ItemTiers)(tier switch
		{
			1 => 0, 
			2 => 1, 
			3 => 2, 
			4 => 3, 
			5 => 4, 
			_ => 5, 
		});
	}

	private static object GetInstanceProperty<T>(T instance, string propertyName)
	{
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		return typeof(T).GetProperty(propertyName, bindingAttr);
	}

	public bool IsInBattle()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		return (int)((MissionBehavior)this).Mission.Mode == 2 || (int)((MissionBehavior)this).Mission.Mode == 6;
	}
}
