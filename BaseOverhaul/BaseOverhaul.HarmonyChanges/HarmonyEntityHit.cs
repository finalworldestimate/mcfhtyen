using System.Collections.Generic;
using BaseOverhaul.GameData;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace BaseOverhaul.HarmonyChanges;

[HarmonyPatch(typeof(Mission))]
public static class HarmonyEntityHit
{
	[HarmonyPrefix]
	[HarmonyPatch("OnEntityHit")]
	public static void OnEntityHitPostfix(GameEntity entity, Agent attackerAgent, int inflictedDamage, DamageTypes damageType, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Expected O, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected O, but got Unknown
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Expected O, but got Unknown
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Expected O, but got Unknown
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Expected O, but got Unknown
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Expected O, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Expected O, but got Unknown
		if (Mission.Current == null || (!Mission.Current.SceneName.Contains("sika_scene_gather") && !Mission.Current.SceneName.Contains("selfsettlement_resource")))
		{
			return;
		}
		string text = "";
		int value = 0;
		int num = 0;
		if (GameResourcesData.instance != null && GameResourcesData.instance.EntityNumbers != null && GameResourcesData.instance.EntityNumbers.ContainsKey(entity))
		{
			GameResourcesData.instance.EntityNumbers.TryGetValue(entity, out value);
		}
		MissionWeapon val;
		if ((NativeObject)(object)entity != (NativeObject)null && entity.HasTag("Sika_tree_000") && attackerAgent == Agent.Main)
		{
			val = weapon;
			if (((MissionWeapon)(ref val)).Item != null)
			{
				val = weapon;
				if (((MBObjectBase)((MissionWeapon)(ref val)).Item).StringId.Contains("fct_gather_axe"))
				{
					if (value > 2)
					{
						text = ((object)new TextObject("{=strOnEntityHitPostfix001} 3 wood", (Dictionary<string, object>)null)).ToString();
						value -= 3;
						GameResourcesData.instance.PlayerTree += 3;
					}
					else if (value > 1)
					{
						text = ((object)new TextObject("{=strOnEntityHitPostfix002} 2 wood", (Dictionary<string, object>)null)).ToString();
						value -= value;
						GameResourcesData.instance.PlayerTree += value;
					}
					else
					{
						text = ((object)new TextObject("{=strOnEntityHitPostfix003} 1 wood", (Dictionary<string, object>)null)).ToString();
						value -= value;
						GameResourcesData.instance.PlayerTree += value;
					}
					goto IL_01ec;
				}
			}
		}
		if ((NativeObject)(object)entity != (NativeObject)null && entity.HasTag("Sika_tree_000") && attackerAgent == Agent.Main)
		{
			val = weapon;
			if (((MissionWeapon)(ref val)).Item != null)
			{
				text = ((object)new TextObject("{=strOnEntityHitPostfix004}1 wood", (Dictionary<string, object>)null)).ToString();
				GameResourcesData.instance.PlayerTree++;
				if (value > 0)
				{
					value--;
				}
			}
		}
		goto IL_01ec;
		IL_034d:
		val = weapon;
		if (((MissionWeapon)(ref val)).Item != null && (NativeObject)(object)entity != (NativeObject)null && (entity.HasTag("Sika_tree_000") || entity.HasTag("Sika_rock_000")))
		{
			TextObject val2 = new TextObject("{=strOnEntityHitPostfix009}You acquired ", (Dictionary<string, object>)null);
			TextObject val3 = new TextObject("{=strOnEntityHitPostfix010}!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val2)?.ToString() + text + ((object)val3).ToString(), Colors.Green));
		}
		else if ((NativeObject)(object)entity != (NativeObject)null && (entity.HasTag("Sika_tree_000") || entity.HasTag("Sika_rock_000")))
		{
			TextObject val4 = new TextObject("{=strOnEntityHitPostfix011}You can't acquire resources with your bare hands!", (Dictionary<string, object>)null);
			InformationManager.DisplayMessage(new InformationMessage(((object)val4).ToString(), Colors.Green));
		}
		if (!GameResourcesData.instance.EntityNumbers.ContainsKey(entity))
		{
			return;
		}
		if (value < 1)
		{
			if (entity.HasTag("Sika_rock_000"))
			{
				GameResourcesData.instance.PlayerRock += 5;
				TextObject val5 = new TextObject("{=strOnEntityHitPostfix012}You mined all of the stone! You got 5 stones!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val5).ToString(), Colors.Green));
			}
			else if (entity.HasTag("Sika_tree_000"))
			{
				GameResourcesData.instance.PlayerTree += 5;
				TextObject val6 = new TextObject("{=strOnEntityHitPostfix013}You chopped down the tree! You got 5 wood!", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
			}
			GameResourcesData.instance.EntityNumbers.Remove(entity);
			entity.Root.Remove(1);
		}
		else
		{
			GameResourcesData.instance.EntityNumbers[entity] = value;
		}
		return;
		IL_01ec:
		if ((NativeObject)(object)entity != (NativeObject)null && entity.HasTag("Sika_rock_000") && attackerAgent == Agent.Main)
		{
			val = weapon;
			if (((MissionWeapon)(ref val)).Item != null)
			{
				val = weapon;
				if (((MBObjectBase)((MissionWeapon)(ref val)).Item).StringId.Contains("fct_gather_pickaxe"))
				{
					if (value > 2)
					{
						text = ((object)new TextObject("{=strOnEntityHitPostfix005}3 stone", (Dictionary<string, object>)null)).ToString();
						value -= 3;
						GameResourcesData.instance.PlayerRock += 3;
					}
					else if (value > 1)
					{
						text = ((object)new TextObject("{=strOnEntityHitPostfix006}2 stone", (Dictionary<string, object>)null)).ToString();
						value -= value;
						GameResourcesData.instance.PlayerRock += value;
					}
					else
					{
						text = ((object)new TextObject("{=strOnEntityHitPostfix007}1 stone", (Dictionary<string, object>)null)).ToString();
						value -= value;
						GameResourcesData.instance.PlayerRock += value;
					}
					goto IL_034d;
				}
			}
		}
		if ((NativeObject)(object)entity != (NativeObject)null && entity.HasTag("Sika_rock_000") && attackerAgent == Agent.Main)
		{
			val = weapon;
			if (((MissionWeapon)(ref val)).Item != null)
			{
				text = ((object)new TextObject("{=strOnEntityHitPostfix008}1 stone", (Dictionary<string, object>)null)).ToString();
				GameResourcesData.instance.PlayerRock++;
				if (value > 0)
				{
					value--;
				}
			}
		}
		goto IL_034d;
	}
}
