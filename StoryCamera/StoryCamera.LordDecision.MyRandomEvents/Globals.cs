#define DEBUG
using System.Collections.Generic;
using System.Diagnostics;
using StoryCamera.NewRandomEvents.RandomEventSetting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;

namespace StoryCamera.LordDecision.MyRandomEvents;

internal static class Globals
{
	public static MyRandomEvent LordsAndTerritories = new MyRandomEvent("LordsAndTerritories", isPermittedOperation: true, 3, isPermanent: true, 1f, LordsAndTerritoriesOperatingConditions, delegate
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("LordsAndTerritories被执行", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}, isNoRandom: false, LordsAndTerritoriesNo);

	public static MyRandomEvent NoTerritorial = new MyRandomEvent("NoTerritorial", isPermittedOperation: true, 3, isPermanent: true, 1f, NoTerritorialOperatingConditions, delegate
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("NoTerritorial被执行", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}, isNoRandom: false, NoTerritorialNo);

	public static MyRandomEvent KingsAndTerritories = new MyRandomEvent("KingsAndTerritories", isPermittedOperation: true, 3, isPermanent: true, 1f, KingsAndTerritoriesOperatingConditions, delegate
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("KingsAndTerritories被执行", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}, isNoRandom: false, KingsAndTerritoriesNo);

	public static MyRandomEvent DailyEvents = new MyRandomEvent("DailyEvents", isPermittedOperation: true, 3, isPermanent: true, 1f, SetEventCondition, null, isNoRandom: false, DailyEventsNo);

	private static bool flag;

	private static bool flag2;

	private static bool flag3;

	private static bool flag4;

	private static bool flag5;

	private static bool flag6;

	public static MyRandomEvent GoHunting = new MyRandomEvent("GoHunting", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent NoGoHunting = new MyRandomEvent("NoGoHunting", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent NoMediation = new MyRandomEvent("NoMediation", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent Mediation = new MyRandomEvent("Mediation", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent NoHelp = new MyRandomEvent("NoHelp", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent Help = new MyRandomEvent("Help", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent NoProbe = new MyRandomEvent("NoProbe", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent Probe = new MyRandomEvent("Probe", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent NoManage = new MyRandomEvent("NoManage", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent Manage = new MyRandomEvent("Manage", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent NoReward = new MyRandomEvent("NoReward", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static MyRandomEvent Reward = new MyRandomEvent("Reward", isPermittedOperation: true, 1, isPermanent: true, 1f, null, null);

	public static bool LordsAndTerritoriesOperatingConditions()
	{
		using (List<Settlement>.Enumerator enumerator = Settlement.All.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Settlement current = enumerator.Current;
				return !Hero.MainHero.IsFactionLeader && current.Owner == Hero.MainHero;
			}
		}
		return false;
	}

	public static void LordsAndTerritoriesNo()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("您不是领主或者没有领地", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public static bool KingsAndTerritoriesOperatingConditions()
	{
		using (List<Settlement>.Enumerator enumerator = Settlement.All.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Settlement current = enumerator.Current;
				return Hero.MainHero.IsFactionLeader && current.Owner == Hero.MainHero;
			}
		}
		return false;
	}

	public static void KingsAndTerritoriesNo()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("您不是国王或者没有领地", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public static bool NoTerritorialOperatingConditions()
	{
		using (List<Settlement>.Enumerator enumerator = Settlement.All.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Settlement current = enumerator.Current;
				return current.Owner != Hero.MainHero;
			}
		}
		return true;
	}

	public static void NoTerritorialNo()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("拥有领地", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public static void OperationHint()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MBInformationManager.AddQuickInformation(new TextObject("DailyEvents被执行", (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
	}

	public static bool SetEventCondition()
	{
		flag = MobileParty.MainParty.MapEvent == null;
		flag2 = MobileParty.MainParty.BesiegedSettlement == null;
		flag3 = !Input.IsKeyDown((InputKey)225);
		flag4 = !Input.IsKeyDown((InputKey)224);
		flag5 = PlayerEncounter.Current == null;
		flag6 = MapEvent.PlayerMapEvent == null;
		if (flag && flag2 && flag3 && flag4 && flag5 && flag6)
		{
			return true;
		}
		return false;
	}

	private static void DailyEventsNo()
	{
		Debug.WriteLine("DailyEvents运行失败状态:" + flag + ":MobileParty.MainParty.MapEvent");
		Debug.WriteLine("DailyEvents运行失败状态:" + flag2 + ": MobileParty.MainParty.BesiegedSettlement");
		Debug.WriteLine("DailyEvents运行失败状态:" + flag3 + ":InputKey.RightMouseButton");
		Debug.WriteLine("DailyEvents运行失败状态:" + flag4 + ":InputKey.LeftMouseButton");
		Debug.WriteLine("DailyEvents运行失败状态:" + flag5 + ":PlayerEncounter.Current");
		Debug.WriteLine("DailyEvents运行失败状态:" + flag6 + ":MapEvent.PlayerMapEvent");
	}
}
