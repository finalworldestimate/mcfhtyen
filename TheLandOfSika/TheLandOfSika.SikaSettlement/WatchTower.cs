using System;
using System.Collections.Generic;
using System.Linq;
using SettlementSelfBuild.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace TheLandOfSika.SikaSettlement;

public class WatchTower : IMapEntity
{
	[SaveableField(113)]
	public bool _isVisible;

	public static List<WatchTower> watchTowers = new List<WatchTower>();

	private IPartyVisual _visuals;

	public Vec2 Position { get; private set; }

	public IFaction Owner { get; private set; }

	public Vec2 InteractionPosition => Position;

	public TextObject Name { get; private set; }

	public bool IsMobileEntity => true;

	public IMapEntity AttachedEntity { get; set; }

	public IPartyVisual PartyVisual => _visuals;

	public bool ShowCircleAroundEntity => true;

	Vec2 IMapEntity.InteractionPosition => Position;

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			if (_isVisible != value)
			{
				_isVisible = value;
			}
		}
	}

	public static WatchTower CreateWatchtower(IFaction owner, Vec2 position)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		WatchTower watchTower = new WatchTower
		{
			Position = position,
			Name = new TextObject("{=*}{FACTION_NAME} Watch Tower", (Dictionary<string, object>)null),
			_isVisible = true
		};
		watchTower.Owner = owner;
		watchTower.Name.SetTextVariable("FACTION_NAME", owner.Name);
		TowerVisual visuals = new TowerVisual(watchTower);
		watchTower._visuals = (IPartyVisual)(object)visuals;
		watchTowers.Add(watchTower);
		return watchTower;
	}

	public static void recreatesettlemtn()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementTemplateMapping2 == null)
		{
			return;
		}
		Dictionary<string, Vec2> settlementTemplateMapping = Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementTemplateMapping2;
		foreach (KeyValuePair<string, Vec2> item in settlementTemplateMapping)
		{
			string id = item.Key;
			Vec2 value = item.Value;
			Clan owner = ((IEnumerable<Clan>)Clan.All).Where((Clan x) => x != null && ((MBObjectBase)x).StringId.Equals(id)).First();
			WatchTower watchTower = CreateWatchtower((IFaction)(object)owner, value);
			watchTower.OnStart();
		}
	}

	public void OnStart()
	{
		_visuals.OnStartup((PartyBase)null);
	}

	public bool IsAllyOf(IFaction faction)
	{
		return !IsEnemyOf(faction);
	}

	public bool IsEnemyOf(IFaction faction)
	{
		return Owner.IsAtWarWith(faction);
	}

	public bool IsMainEntity()
	{
		return false;
	}

	public void OnHover()
	{
	}

	public bool OnMapClick(bool followModifierUsed)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (IsVisible)
		{
			MobileParty.MainParty.SetMoveGoToPoint(InteractionPosition);
			return true;
		}
		return false;
	}

	public void OnOpenEncyclopedia()
	{
	}

	public void GetMountAndHarnessVisualIdsForPartyIcon(out string mountStringId, out string harnessStringId)
	{
		throw new NotImplementedException();
	}

	public void OnPartyInteraction(MobileParty mobileParty)
	{
		if (mobileParty == MobileParty.MainParty)
		{
			GameMenu.ActivateGameMenu("SikaBanditLeaderParty");
		}
	}
}
