using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace BaseOverhaul.SikaAPI;

public static class CreateSikaNewHero
{
	public static Hero SikaCreateHeroAtOccupation(Occupation neededOccupation, Settlement forcedHomeSettlement = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Invalid comparison between Unknown and I4
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Invalid comparison between Unknown and I4
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Invalid comparison between Unknown and I4
		Settlement val = forcedHomeSettlement ?? SettlementHelper.GetRandomTown((Clan)null);
		IEnumerable<CharacterObject> enumerable = val.Culture.NotableAndWandererTemplates.Where((CharacterObject x) => x.Occupation == neededOccupation);
		int num = 0;
		foreach (CharacterObject item in enumerable)
		{
			int num2 = item.GetTraitLevel(DefaultTraits.Frequency) * 10;
			num += ((num2 > 0) ? num2 : 100);
		}
		if (!enumerable.Any())
		{
			return null;
		}
		CharacterObject val2 = null;
		int num3 = 1;
		foreach (CharacterObject item2 in enumerable)
		{
			int num4 = item2.GetTraitLevel(DefaultTraits.Frequency) * 10;
			num3 -= ((num4 > 0) ? num4 : 100);
			if (num3 < 0)
			{
				val2 = item2;
				break;
			}
		}
		Hero val3 = HeroCreator.CreateSpecialHero(val2, val, (Clan)null, (Clan)null, -1);
		if (val3.HomeSettlement.IsVillage && val3.HomeSettlement.Village.Bound != null && val3.HomeSettlement.Village.Bound.IsCastle)
		{
			float num5 = MBRandom.RandomFloat * 20f;
			val3.AddPower(num5);
		}
		if ((int)neededOccupation != 16)
		{
			val3.ChangeState((CharacterStates)1);
		}
		if ((int)neededOccupation != 16)
		{
			EnterSettlementAction.ApplyForCharacterOnly(val3, val);
		}
		if ((int)neededOccupation != 16)
		{
			int num6 = 10000;
			GiveGoldAction.ApplyBetweenCharacters((Hero)null, val3, num6, true);
		}
		CharacterObject template = val3.Template;
		if (((template != null) ? template.HeroObject : null) != null && val3.Template.HeroObject.Clan != null && val3.Template.HeroObject.Clan.IsMinorFaction)
		{
			val3.SupporterOf = val3.Template.HeroObject.Clan;
		}
		else
		{
			val3.SupporterOf = HeroHelper.GetRandomClanForNotable(val3);
		}
		if ((int)neededOccupation != 16)
		{
			SikaAddRandomVarianceToTraits(val3);
		}
		return val3;
	}

	public static Hero NewSikaLord(string _fansName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0031: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_009d: Expected O, but got Unknown
		Hero val;
		do
		{
			val = SikaCreateHeroAtOccupation((Occupation)3);
			if (val.IsNoncombatant)
			{
				val.SetName(new TextObject("无名氏", (Dictionary<string, object>)null), new TextObject("无名氏", (Dictionary<string, object>)null));
				val.ChangeState((CharacterStates)6);
				KillCharacterAction.ApplyByMurder(val, (Hero)null, false);
				val.EncyclopediaText = new TextObject("无名氏", (Dictionary<string, object>)null);
				Traverse.Create((object)val).Method("set_HiddenInEncylopedia", new object[1] { true }).GetValue();
			}
		}
		while (val.IsNoncombatant);
		val.SetName(new TextObject(_fansName, (Dictionary<string, object>)null), new TextObject(_fansName, (Dictionary<string, object>)null));
		return val;
	}

	private static void SikaAddRandomVarianceToTraits(Hero hero)
	{
		foreach (TraitObject item in TraitObject.All)
		{
			if (item != DefaultTraits.Honor && item != DefaultTraits.Mercy && item != DefaultTraits.Generosity && item != DefaultTraits.Valor && item != DefaultTraits.Calculating)
			{
				continue;
			}
			int num = hero.CharacterObject.GetTraitLevel(item);
			float num2 = MBRandom.RandomFloat;
			if (hero.IsPreacher && item == DefaultTraits.Generosity)
			{
				num2 = 0.5f;
			}
			if (hero.IsMerchant && item == DefaultTraits.Calculating)
			{
				num2 = 0.5f;
			}
			if ((double)num2 < 0.25)
			{
				num--;
				if (num < -1)
				{
					num = -1;
				}
			}
			if ((double)num2 > 0.75)
			{
				num++;
				if (num > 1)
				{
					num = 1;
				}
			}
			if (hero.IsGangLeader && (item == DefaultTraits.Mercy || item == DefaultTraits.Honor) && num > 0)
			{
				num = 0;
			}
			num = MBMath.ClampInt(num, item.MinValue, item.MaxValue);
			hero.SetTraitLevel(item, num);
		}
	}
}
