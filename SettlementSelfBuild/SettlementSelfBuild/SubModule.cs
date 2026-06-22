using System.Collections.Generic;
using HarmonyLib;
using SettlementSelfBuild.Behaviors;
using SettlementSelfBuild.SettlementData;
using SettlementSelfBuild.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SettlementSelfBuild;

public class SubModule : MBSubModuleBase
{
	public static string DefaultTemplateVillageSettlement = "castle_village_EW3_1";

	public static string DefaultTemplateSettlement = "town_EW3";

	public static bool IsSikaLoaded = false;

	protected override void OnSubModuleLoad()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Harmony val = new Harmony("DarkKnight.MB2.TheLandOfSika");
		val.PatchAll();
	}

	protected override void OnApplicationTick(float dt)
	{
		if (Campaign.Current != null && Campaign.Current.MapSceneWrapper != null && !IsSikaLoaded)
		{
			Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().loadSikaSettlementEntity();
			IsSikaLoaded = true;
		}
	}

	private void ConfirmbuildSettlementButton()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		string defaultTemplateSettlement = DefaultTemplateSettlement;
		string defaultTemplateVillageSettlement = DefaultTemplateVillageSettlement;
		Vec2 position2D = Campaign.Current.MainParty.Position2D;
		SikaSettlementBehavior.CreateAmbitionSettlement(position2D, defaultTemplateVillageSettlement);
		CharacterObject val = CharacterObject.Find("slave_sally");
		TextObject val2 = new TextObject("{=strQuestSystem004}Congratulations, master. You have successfully established your own settlement!", (Dictionary<string, object>)null);
		MBInformationManager.AddQuickInformation(val2, 100, (BasicCharacterObject)(object)val, "event:/ui/mission/multiplayer/roundstart");
	}

	private void CancelbuildSettlementButton()
	{
	}

	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		((MBSubModuleBase)this).OnGameStart(game, gameStarterObject);
		if (game.GameType is Campaign)
		{
			MBObjectManager.Instance.RegisterType<SikaSettlementComponent>("SikaSettlementComponent", "SikaSettlementComponents", 999u, true, false);
			AddBehaviors((CampaignGameStarter)(object)((gameStarterObject is CampaignGameStarter) ? gameStarterObject : null));
			AddModels((CampaignGameStarter)(object)((gameStarterObject is CampaignGameStarter) ? gameStarterObject : null));
			IsSikaLoaded = false;
		}
	}

	public override void OnGameEnd(Game game)
	{
		if (game.GameType is Campaign)
		{
			Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData = new SikaSettlementData();
		}
	}

	private void AddBehaviors(CampaignGameStarter gameInitializer)
	{
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SikaSettlementBehavior());
	}

	private void AddModels(CampaignGameStarter campaignStarter)
	{
	}
}
