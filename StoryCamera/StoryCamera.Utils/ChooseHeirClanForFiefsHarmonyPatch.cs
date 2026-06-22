using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace StoryCamera.Utils;

[HarmonyPatch(typeof(FactionHelper), "ChooseHeirClanForFiefs")]
public class ChooseHeirClanForFiefsHarmonyPatch
{
	public static bool Prefix(ref Clan __result, ref Clan oldClan)
	{
		Clan val = null;
		Clan clan3 = oldClan;
		if (oldClan.Kingdom != null)
		{
			val = ((oldClan.Kingdom.IsEliminated || oldClan.Kingdom.RulingClan == oldClan) ? Extensions.GetRandomElementWithPredicate<Clan>(oldClan.Kingdom.Clans, (Func<Clan, bool>)((Clan t) => t != clan3 && !t.IsEliminated && !t.IsMinorFaction && !Extensions.IsEmpty<Hero>((IEnumerable<Hero>)t.Lords) && !t.IsBanditFaction && ((IEnumerable<Hero>)t.Lords).Any((Hero k) => !k.IsChild && !((BasicCultureObject)k.Culture).IsBandit))) : oldClan.Kingdom.RulingClan);
		}
		if (val == null)
		{
			float num = float.MaxValue;
			IEnumerable<Clan> all = (IEnumerable<Clan>)Clan.All;
			Func<Clan, bool> func;
			Func<Clan, bool> predicate = (func = (Clan t) => t != clan3 && !t.IsEliminated && !t.IsMinorFaction && !Extensions.IsEmpty<Hero>((IEnumerable<Hero>)t.Lords) && !t.IsBanditFaction && ((IEnumerable<Hero>)t.Lords).Any((Hero k) => !k.IsChild && !((BasicCultureObject)k.Culture).IsBandit));
			foreach (Clan item in all.Where(predicate))
			{
				float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(item.FactionMidSettlement, oldClan.FactionMidSettlement);
				if (distance < num)
				{
					val = item;
					num = distance;
				}
			}
			if (((val != null) ? val.Kingdom : null) != null && !val.Kingdom.IsEliminated)
			{
				val = val.Kingdom.RulingClan;
			}
		}
		if (val == null)
		{
			val = Clan.PlayerClan;
		}
		__result = val;
		return false;
	}
}
