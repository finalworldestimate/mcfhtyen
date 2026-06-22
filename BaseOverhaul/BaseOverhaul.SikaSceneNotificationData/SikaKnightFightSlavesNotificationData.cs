using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace BaseOverhaul.SikaSceneNotificationData;

public class SikaKnightFightSlavesNotificationData : SceneNotificationData
{
	private const int NumberOfCharacters = 17;

	private readonly CampaignTime _creationCampaignTime;

	public bool PlayerWantsToRestore { get; }

	public override string SceneID => "scn_war_scene";

	public override TextObject TitleText
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			GameTexts.SetVariable("PLAYER_WANTS_RESTORE", PlayerWantsToRestore ? 1 : 0);
			GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(_creationCampaignTime));
			CampaignTime creationCampaignTime = _creationCampaignTime;
			GameTexts.SetVariable("YEAR", ((CampaignTime)(ref creationCampaignTime)).GetYear);
			return GameTexts.FindText("str_declare_dragon_banner", (string)null);
		}
	}

	public override IEnumerable<SceneNotificationCharacter> GetSceneNotificationCharacters()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		List<SceneNotificationCharacter> list = new List<SceneNotificationCharacter>();
		IOrderedEnumerable<Hero> clanHeroesPool = from h in (IEnumerable<Hero>)Hero.MainHero.Clan.Heroes
			where !h.IsChild && h.IsAlive && h != Hero.MainHero
			orderby h.Level
			select h;
		for (int num = 0; num < 18; num++)
		{
			SceneNotificationCharacter characterAtIndex = GetCharacterAtIndex(num, clanHeroesPool);
			list.Add(characterAtIndex);
		}
		return list;
	}

	public override IEnumerable<Banner> GetBanners()
	{
		return new List<Banner> { Hero.MainHero.ClanBanner };
	}

	public SikaKnightFightSlavesNotificationData(bool playerWantsToRestore)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		PlayerWantsToRestore = playerWantsToRestore;
		_creationCampaignTime = CampaignTime.Now;
	}

	private SceneNotificationCharacter GetCharacterAtIndex(int index, IOrderedEnumerable<Hero> clanHeroesPool)
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		string text = string.Empty;
		switch (index)
		{
		case 0:
			text = "battanian_picked_warrior";
			num = 0;
			break;
		case 1:
			text = "imperial_infantryman";
			break;
		case 2:
			text = "imperial_veteran_infantryman";
			break;
		case 3:
			text = "sturgian_warrior";
			num = 1;
			break;
		case 4:
			text = "imperial_menavliaton";
			break;
		case 5:
			text = "sturgian_ulfhednar";
			num = 2;
			break;
		case 6:
			text = "aserai_recruit";
			break;
		case 7:
			text = "aserai_skirmisher";
			break;
		case 8:
			text = "aserai_veteran_faris";
			break;
		case 9:
			text = "imperial_legionary";
			num = 3;
			break;
		case 10:
			text = "mountain_bandits_bandit";
			break;
		case 11:
			text = "mountain_bandits_chief";
			break;
		case 12:
			text = "forest_people_tier_3";
			num = 4;
			break;
		case 13:
			text = "mountain_bandits_raider";
			break;
		case 14:
			flag = true;
			break;
		case 15:
			text = "vlandian_pikeman";
			break;
		case 16:
			text = "vlandian_voulgier";
			break;
		case 17:
			flag = true;
			flag2 = true;
			break;
		}
		uint num2 = uint.MaxValue;
		uint num3 = uint.MaxValue;
		CharacterObject val;
		if (flag)
		{
			val = CharacterObject.PlayerCharacter;
			num2 = Hero.MainHero.MapFaction.Color;
			num3 = Hero.MainHero.MapFaction.Color2;
		}
		else if (num != -1 && clanHeroesPool.ElementAtOrDefault(num) != null)
		{
			Hero val2 = clanHeroesPool.ElementAtOrDefault(num);
			val = val2.CharacterObject;
			num2 = val2.MapFaction.Color;
			num3 = val2.MapFaction.Color2;
		}
		else
		{
			val = MBObjectManager.Instance.GetObject<CharacterObject>(text);
		}
		Equipment val3 = val.FirstBattleEquipment.Clone(false);
		EquipmentElement val4 = val3[(EquipmentIndex)10];
		if (((EquipmentElement)(ref val4)).IsEmpty)
		{
			ItemObject defaultHorseItem = CampaignSceneNotificationHelper.GetDefaultHorseItem();
			val3[(EquipmentIndex)10] = new EquipmentElement(defaultHorseItem, (ItemModifier)null, (ItemObject)null, false);
		}
		CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref val3, true, false);
		if (flag2)
		{
			new SceneNotificationCharacter((BasicCharacterObject)(object)val, val3, default(BodyProperties), false, num2, num3, true);
		}
		return new SceneNotificationCharacter((BasicCharacterObject)(object)val, val3, default(BodyProperties), false, num2, num3, false);
	}
}
