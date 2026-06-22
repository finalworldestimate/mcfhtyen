using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using BaseOverhaul.GameData;
using Helpers;
using SandBox;
using SettlementSelfBuild.SettlementData;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SettlementSelfBuild.Behaviors;

public class SikaSettlementBehavior : CampaignBehaviorBase
{
	public SikaSettlementData NewSettlementsData = new SikaSettlementData();

	public SikaSettlementData anotherData;

	public override void RegisterEvents()
	{
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)SettlementDailyEvent);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<SikaSettlementData>("_NewSettlementsData", ref NewSettlementsData);
		anotherData = NewSettlementsData;
	}

	public void SettlementDailyEvent()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		Settlement val = Settlement.Find("MySettlement_0");
		if (val != null)
		{
			switch (MBRandom.RandomInt(1, 10))
			{
			case 10:
			{
				ItemRosterElement val6 = default(ItemRosterElement);
				((ItemRosterElement)(ref val6))._002Ector(DefaultItems.Grain, 1, (ItemModifier)null);
				val.ItemRoster.Add(val6);
				break;
			}
			case 9:
			{
				ItemRosterElement val5 = default(ItemRosterElement);
				((ItemRosterElement)(ref val5))._002Ector(DefaultItems.Meat, 1, (ItemModifier)null);
				val.ItemRoster.Add(val5);
				break;
			}
			case 8:
			{
				ItemRosterElement val4 = default(ItemRosterElement);
				((ItemRosterElement)(ref val4))._002Ector(DefaultItems.HardWood, 1, (ItemModifier)null);
				val.ItemRoster.Add(val4);
				break;
			}
			case 7:
			{
				ItemRosterElement val3 = default(ItemRosterElement);
				((ItemRosterElement)(ref val3))._002Ector(DefaultItems.IronOre, 1, (ItemModifier)null);
				val.ItemRoster.Add(val3);
				break;
			}
			case 6:
			{
				ItemRosterElement val2 = default(ItemRosterElement);
				((ItemRosterElement)(ref val2))._002Ector(DefaultItems.Tools, 1, (ItemModifier)null);
				val.ItemRoster.Add(val2);
				break;
			}
			}
		}
	}

	public void loadSikaSettlementEntity()
	{
		if (anotherData != null)
		{
			CreateSettlementGameEntityWhenLoading(anotherData);
		}
	}

	public void EarlyLoad()
	{
		FieldInfo field = typeof(CampaignBehaviorManager).GetField("_campaignBehaviorDataStore", BindingFlags.Instance | BindingFlags.NonPublic);
		object value = field.GetValue(Campaign.Current.CampaignBehaviorManager);
		Type type = Assembly.GetAssembly(typeof(CampaignBehaviorManager)).GetTypes().FirstOrDefault((Type t) => t.Name == "CampaignBehaviorDataStore");
		type.GetMethod("LoadBehaviorData", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(value, new object[1] { this });
	}

	public static void CreateTownSettlement(Vec2 pos, string templateSettlementName)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		string text = $"MySettlement_{Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.NewSettlementId++}";
		Settlement val = ((IEnumerable<Settlement>)Campaign.Current.Settlements).FirstOrDefault((Settlement s) => ((MBObjectBase)s).StringId == templateSettlementName);
		if (val == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("Settlement " + templateSettlementName + " is not found!"));
			return;
		}
		Vec2 val2 = val.GatePosition - val.Position2D;
		Vec2 gatePos = pos + val2;
		CreateSettlementGameEntity(text, pos, templateSettlementName);
		CreateTownSettlementData(text, pos, gatePos, Clan.PlayerClan);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementTemplateMapping[text] = templateSettlementName;
	}

	public static void CreateVillageSettlement(Vec2 pos, string templateSettlementName)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		string text = $"MySettlement_{Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.NewSettlementId++}";
		Settlement val = ((IEnumerable<Settlement>)Campaign.Current.Settlements).FirstOrDefault((Settlement s) => ((MBObjectBase)s).StringId == templateSettlementName);
		if (val == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("Settlement " + templateSettlementName + " is not found!"));
			return;
		}
		Vec2 val2 = val.GatePosition - val.Position2D;
		Vec2 gatePos = pos + val2;
		CreateSettlementGameEntity(text, pos, templateSettlementName);
		CreateVillageSettlementData(text, pos, gatePos, Clan.PlayerClan);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementTemplateMapping[text] = templateSettlementName;
	}

	public static void CreateAmbitionSettlement(Vec2 pos, string templateSettlementName)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		string text = $"MySettlement_{Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.NewSettlementId++}";
		Settlement val = ((IEnumerable<Settlement>)Campaign.Current.Settlements).FirstOrDefault((Settlement s) => ((MBObjectBase)s).StringId == templateSettlementName);
		if (val == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("Settlement " + templateSettlementName + " is not found!"));
			return;
		}
		Vec2 val2 = val.GatePosition - val.Position2D;
		Vec2 gatePos = pos + val2;
		CreateSettlementGameEntity(text, pos, templateSettlementName);
		TextObject val3 = new TextObject("{=strSettlementSelf005}’s Settlement", (Dictionary<string, object>)null);
		string name = ((object)Hero.MainHero.Name)?.ToString() + ((object)val3).ToString();
		CreateSikaSettlementData(text, name, pos, gatePos, Clan.PlayerClan);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementTemplateMapping[text] = templateSettlementName;
	}

	public static void CreateSpecialAmbitionSettlement(string id, Vec2 pos, string templateSettlementName, string settlmentname)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		Settlement val = ((IEnumerable<Settlement>)Campaign.Current.Settlements).FirstOrDefault((Settlement s) => ((MBObjectBase)s).StringId == templateSettlementName);
		if (val == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("Settlement " + templateSettlementName + " is not found!"));
			return;
		}
		Vec2 val2 = val.GatePosition - val.Position2D;
		Vec2 gatePos = pos + val2;
		CreateSpecialSettlementGameEntity(id, pos, templateSettlementName);
		TextObject val3 = new TextObject(settlmentname, (Dictionary<string, object>)null);
		string name = ((object)val3).ToString();
		CreateSpecialSikaSettlementData(id, name, pos, gatePos, CampaignData.NeutralFaction);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementTemplateMapping[id] = templateSettlementName;
	}

	private static void CreateSettlementGameEntity(string id, Vec2 pos, string templateSettlementName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Scene scene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
		float terrainHeight = scene.GetTerrainHeight(pos, true);
		Vec3 origin = ((Vec2)(ref pos)).ToVec3(terrainHeight);
		GameEntity campaignEntityWithName = scene.GetCampaignEntityWithName(templateSettlementName);
		GameEntity val = GameEntity.CopyFromPrefab(campaignEntityWithName);
		val.Name = id;
		campaignEntityWithName.Root.AddChild(val, true);
		MatrixFrame globalFrame = val.GetGlobalFrame();
		globalFrame.origin = origin;
		val.SetGlobalFrame(ref globalFrame);
		List<GameEntity> list = new List<GameEntity>();
		val.GetChildrenRecursive(ref list);
		list.Add(val);
		foreach (GameEntity item in list)
		{
			item.EntityFlags = (EntityFlags)(item.EntityFlags & -32769);
			GameEntityPhysicsExtensions.SetPhysicsState(item, true, true);
		}
	}

	private static void CreateSpecialSettlementGameEntity(string id, Vec2 pos, string templateSettlementName)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame val = default(MatrixFrame);
		Scene scene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
		float terrainHeight = scene.GetTerrainHeight(pos, true);
		Vec3 origin = ((Vec2)(ref pos)).ToVec3(terrainHeight);
		GameEntity campaignEntityWithName = scene.GetCampaignEntityWithName(templateSettlementName);
		GameEntity val2 = GameEntity.CopyFromPrefab(campaignEntityWithName);
		val2.Name = id;
		campaignEntityWithName.Root.AddChild(val2, true);
		MatrixFrame globalFrame = val2.GetGlobalFrame();
		globalFrame.origin = origin;
		val2.SetGlobalFrame(ref globalFrame);
		List<GameEntity> list = new List<GameEntity>();
		val2.GetChildrenRecursive(ref list);
		list.Add(val2);
		foreach (GameEntity item in list)
		{
			item.EntityFlags = (EntityFlags)(item.EntityFlags & -32769);
			GameEntityPhysicsExtensions.SetPhysicsState(item, true, true);
		}
	}

	private static void CreateTownSettlementData(string id, Vec2 pos, Vec2 gatePos, Clan clan)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		string text = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n            <Settlements>\r\n              <Settlement id=\"{id}\" name=\"{{=*}}{id}\" posX=\"{pos.x}\" posY=\"{pos.y}\" culture=\"Culture.empire\" prosperity=\"4700\" gate_posX=\"{gatePos.x}\" gate_posY=\"{gatePos.y}\" text=\"{{=wKMo2CUP}}Diathma, the city of the Divine Decree, was erected by an imperial general on the ruins of a Dryatic shrine overlooking Lake Laconis. It was the last stand of the Dryatics, the northernmost of the Palaic peoples, who rebelled against the Empire and were overcome. According to legend they were pushed back into the shallows of the lake and fought until they were exhausted and the bloody waters engulfed them.\">\r\n                <Components>\r\n                  <Town id=\"{id}\" is_castle=\"false\" level=\"1\" background_crop_position=\"0.0\" background_mesh=\"menu_empire_seaside_1\" wait_mesh=\"wait_empire_town\" gate_rotation=\"0.408\" />\r\n                </Components>\r\n                <Locations complex_template=\"LocationComplexTemplate.town_complex\">\r\n                  <Location id=\"center\" scene_name=\"empire_town_l\" scene_name_1=\"empire_town_l\" scene_name_2=\"empire_town_l\" scene_name_3=\"empire_town_l\" />\r\n                  <Location id=\"arena\" scene_name=\"arena_empire_a\" />\r\n                  <Location id=\"tavern\" scene_name=\"empire_house_c_tavern_a\" />\r\n                  <Location id=\"lordshall\" scene_name_1=\"empire_castle_keep_a_l1_interior\" scene_name_2=\"empire_castle_keep_a_l2_interior\" scene_name_3=\"empire_castle_keep_a_l3_interior\" />\r\n                  <Location id=\"prison\" scene_name=\"empire_dungeon_a\" />\r\n                  <Location id=\"house_1\" scene_name=\"empire_house_d_interior_house\" />\r\n                  <Location id=\"house_2\" scene_name=\"empire_house_d_interior_house\" />\r\n                  <Location id=\"house_3\" scene_name=\"empire_house_d_interior_house\" />\r\n                </Locations>\r\n                <CommonAreas>\r\n                  <Area type=\"Backstreet\" name=\"{{=a0MVffcN}}Backstreet\" />\r\n                  <Area type=\"Clearing\" name=\"{{=LWHIVshb}}Clearing\" />\r\n                  <Area type=\"Waterfront\" name=\"{{=Rr1cy5Sk}}Waterfront\" />\r\n                </CommonAreas>\r\n              </Settlement>\r\n            </Settlements>\r\n            ";
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		XmlNode firstChild = xmlDocument.ChildNodes[1].FirstChild;
		Settlement val = (Settlement)MBObjectManager.Instance.CreateObjectFromXmlNode(firstChild);
		val.Town.OwnerClan = clan;
		AddSettlementToList(val);
		val.Party.OnGameInitialized();
		val.OnGameCreated();
		UpdateSettlementRange(val);
		val.Party.UpdateVisibilityAndInspected(0f, false);
		BuildingsCampaignBehavior_OnNewGameCreated(val);
		UrbanCharactersCampaignBehavior_OnNewGameCreated(val);
		AmbitionOnNewGameCreatedPartialFollowUpEnd(val);
		for (int i = 0; i < 100; i++)
		{
			WorkshopsCampaignBehavior_OnNewGameCreatedPartialFollowUp(val, i);
			CommonAreaCampaignBehavior_OnNewGameCreatedPartialFollowUp(val, i);
			UrbanCharactersCampaignBehavior_OnNewGameCreatedPartialFollowUp(val, i);
		}
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementSpecs.Add(text);
	}

	private static void CreateVillageSettlementData(string id, Vec2 pos, Vec2 gatePos, Clan clan)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		string text = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n            <Settlements>\r\n              <Settlement id=\"{id}\" name=\"{{=*}}{id}\" posX=\"{pos.x}\" posY=\"{pos.y}\" culture=\"Culture.empire\" text=\"{{=wKMo2CUP}}Diathma, the city of the Divine Decree, was erected by an imperial general on the ruins of a Dryatic shrine overlooking Lake Laconis. It was the last stand of the Dryatics, the northernmost of the Palaic peoples, who rebelled against the Empire and were overcome. According to legend they were pushed back into the shallows of the lake and fought until they were exhausted and the bloody waters engulfed them.\">\r\n                <Components>\r\n                  <Village id=\"{id}\" village_type=\"VillageType.silk_plant\" hearth=\"322\" gate_rotation=\"0.008\" trade_bound=\"Settlement.castle_EN1\" bound=\"Settlement.castle_EN1\" background_crop_position=\"0.0\" background_mesh=\"gui_bg_village_empire\" wait_mesh=\"wait_empire_village\" castle_background_mesh=\"gui_bg_castle_empire\"/>\r\n                </Components>\r\n                <Locations complex_template=\"LocationComplexTemplate.village_complex\">\r\n                  < Location id = \"village_center\" scene_name = \"empire_village_003\" max_prosperity = \"70\" />\r\n                </Locations>\r\n                <CommonAreas>\r\n                  <Area type=\"Pasture\" name=\"{{=fOUsLdZR}}Pasture\" />\r\n                  <Area type=\"Thicket\" name=\"{{=66Mzk0NZ}}Thicket\" />\r\n                  <Area type=\"Bog\" name=\"{{=iXA5SttU}}Bog\" />\r\n                </CommonAreas>\r\n              </Settlement>\r\n            </Settlements>\r\n            ";
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		XmlNode firstChild = xmlDocument.ChildNodes[1].FirstChild;
		Settlement val = (Settlement)MBObjectManager.Instance.CreateObjectFromXmlNode(firstChild);
		AddSettlementToList(val);
		val.OnGameCreated();
		UpdateSettlementRange(val);
		BuildingsCampaignBehavior_OnNewGameCreated(val);
		UrbanCharactersCampaignBehavior_OnNewGameCreated(val);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementSpecs.Add(text);
	}

	private static void CreateSikaSettlementData(string id, string name, Vec2 pos, Vec2 gatePos, Clan clan)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		string text = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n            <Settlements>\r\n              <Settlement id=\"{id}\" name=\"{{=*}}{name}\" owner=\"Faction.player_faction\" posX =\"{pos.x}\" posY=\"{pos.y}\" culture=\"Culture.{((MBObjectBase)clan.Culture).StringId}\" text =\"{{=wKMo2CUP}}Diathma, the city of the Divine Decree, was erected by an imperial general on the ruins of a Dryatic shrine overlooking Lake Laconis. It was the last stand of the Dryatics, the northernmost of the Palaic peoples, who rebelled against the Empire and were overcome. According to legend they were pushed back into the shallows of the lake and fought until they were exhausted and the bloody waters engulfed them.\" >\r\n                <Components>\r\n                  <SikaSettlementComponent id=\"{id}\" hearth=\"322\" gate_rotation=\"0.008\" background_crop_position=\"0.0\" background_mesh=\"gui_bg_village_empire\" wait_mesh=\"wait_empire_village\" />\r\n                </Components>\r\n                <Locations complex_template=\"LocationComplexTemplate.player_settlement_complex\">\r\n                </Locations>\r\n              </Settlement>\r\n            </Settlements>\r\n            ";
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		XmlNode firstChild = xmlDocument.ChildNodes[1].FirstChild;
		object obj = MBObjectManager.Instance.CreateObjectFromXmlNode(firstChild);
		Settlement val = (Settlement)obj;
		val.Party.Visuals.OnStartup(val.Party);
		val.Party.SetCustomOwner(Hero.MainHero);
		GameSelfSettlementData.instance.PlayerSettlementName = name;
		GameSelfSettlementData.instance.PlayerSettlementVillageLevel = 1;
		GameSelfSettlementData.instance.PlayerSettlementFarmlandLevel = 1;
		GameSelfSettlementData.instance.PlayerSettlementLoggingYardLevel = 1;
		GameSelfSettlementData.instance.PlayerSettlementQuarryLevel = 1;
		AddSettlementToList(val);
		val.OnGameCreated();
		UpdateSettlementRange(val);
		ItemRosterElement val2 = default(ItemRosterElement);
		((ItemRosterElement)(ref val2))._002Ector(DefaultItems.Grain, 100, (ItemModifier)null);
		ItemRosterElement val3 = default(ItemRosterElement);
		((ItemRosterElement)(ref val3))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("mule"), 10, (ItemModifier)null);
		val.ItemRoster.Add(val2);
		val.ItemRoster.Add(val3);
		GameSelfSettlementData.instance.playerSettlementMobileParty = new MobileParty();
		GameSelfSettlementData.instance.playerSettlementMobileParty.SetCustomName(new TextObject("{=strQuestPartyName010}Garrsion Troops", (Dictionary<string, object>)null));
		GameSelfSettlementData.instance.playerSettlementMobileParty.AddElementToMemberRoster(CharacterObject.Find("pru_t0_inf_01"), 1, false);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementSpecs.Add(text);
	}

	private static void CreateSpecialSikaSettlementData(string id, string name, Vec2 pos, Vec2 gatePos, Clan clan)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		string text = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n            <Settlements>\r\n              <Settlement id=\"{id}\" name=\"{{=*}}{name}\" owner=\"Faction.neutral\" posX =\"{pos.x}\" posY=\"{pos.y}\" culture=\"Culture.{((MBObjectBase)clan.Culture).StringId}\" text =\"{{=wKMo2CUP}}Diathma, the city of the Divine Decree, was erected by an imperial general on the ruins of a Dryatic shrine overlooking Lake Laconis. It was the last stand of the Dryatics, the northernmost of the Palaic peoples, who rebelled against the Empire and were overcome. According to legend they were pushed back into the shallows of the lake and fought until they were exhausted and the bloody waters engulfed them.\" >\r\n                <Components>\r\n                  <SikaSettlementComponent id=\"{id}\" hearth=\"322\" gate_rotation=\"0.008\" background_crop_position=\"0.0\" background_mesh=\"gui_bg_village_empire\" wait_mesh=\"wait_empire_village\" />\r\n                </Components>\r\n                <Locations complex_template=\"LocationComplexTemplate.player_settlement_complex\">\r\n                </Locations>\r\n              </Settlement>\r\n            </Settlements>\r\n            ";
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		XmlNode firstChild = xmlDocument.ChildNodes[1].FirstChild;
		object obj = MBObjectManager.Instance.CreateObjectFromXmlNode(firstChild);
		Settlement val = (Settlement)obj;
		AddSettlementToList(val);
		val.OnGameCreated();
		UpdateSettlementRange(val);
		ItemRosterElement val2 = default(ItemRosterElement);
		((ItemRosterElement)(ref val2))._002Ector(DefaultItems.Grain, 100, (ItemModifier)null);
		ItemRosterElement val3 = default(ItemRosterElement);
		((ItemRosterElement)(ref val3))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("mule"), 10, (ItemModifier)null);
		val.ItemRoster.Add(val2);
		val.ItemRoster.Add(val3);
		Campaign.Current.GetCampaignBehavior<SikaSettlementBehavior>().NewSettlementsData.SettlementSpecs.Add(text);
	}

	public static void LoadSettlementSpec(string spec)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(spec);
		XmlNode firstChild = xmlDocument.ChildNodes[1].FirstChild;
		Settlement val = (Settlement)MBObjectManager.Instance.CreateObjectFromXmlNode(firstChild);
		if (GameSelfSettlementData.instance != null && GameSelfSettlementData.instance.PlayerSettlementName != null)
		{
			val.Name = new TextObject(GameSelfSettlementData.instance.PlayerSettlementName, (Dictionary<string, object>)null);
		}
	}

	public static void CreateSettlementGameEntityWhenLoading(SikaSettlementData data)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in data.SettlementTemplateMapping)
		{
			string key = item.Key;
			string value = item.Value;
			Settlement val = MBObjectManager.Instance.GetObject<Settlement>(key);
			if (key.Contains("elf") || key.Contains("witch"))
			{
				CreateSpecialSettlementGameEntity(key, val.Position2D, value);
			}
			else
			{
				CreateSettlementGameEntity(key, val.Position2D, value);
			}
		}
	}

	private static void UpdateSettlementRange(Settlement settlement)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if ((double)settlement.Position2D.x < (double)Campaign.Current.MinSettlementX)
		{
			Campaign.Current.MinSettlementX = settlement.Position2D.x;
		}
		if ((double)settlement.Position2D.y < (double)Campaign.Current.MinSettlementY)
		{
			Campaign.Current.MinSettlementY = settlement.Position2D.y;
		}
		if ((double)settlement.Position2D.x > (double)Campaign.Current.MaxSettlementX)
		{
			Campaign.Current.MaxSettlementX = settlement.Position2D.x;
		}
		if ((double)settlement.Position2D.y > (double)Campaign.Current.MaxSettlementY)
		{
			Campaign.Current.MaxSettlementY = settlement.Position2D.y;
		}
	}

	private static void AddSettlementToList(Settlement settlement)
	{
		if (settlement.IsTown)
		{
			List<Town> list = (List<Town>)typeof(Campaign).GetField("_towns", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Campaign.Current);
			list.Add(settlement.Town);
		}
		if (settlement.IsCastle)
		{
			List<Town> list2 = (List<Town>)typeof(Campaign).GetField("_castles", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Campaign.Current);
			list2.Add(settlement.Town);
		}
		if (settlement.IsVillage)
		{
			List<Village> list3 = (List<Village>)typeof(Campaign).GetField("_villages", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Campaign.Current);
			list3.Add(settlement.Village);
		}
		if (settlement.IsHideout)
		{
			List<Hideout> list4 = (List<Hideout>)typeof(Campaign).GetField("_hideouts", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Campaign.Current);
			list4.Add(settlement.Hideout);
		}
	}

	private static void BuildingsCampaignBehavior_OnNewGameCreated(Settlement settlement)
	{
		BuildDevelopmentsAtGameStart(settlement);
	}

	private static void BuildDevelopmentsAtGameStart(Settlement settlement)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Invalid comparison between Unknown and I4
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Invalid comparison between Unknown and I4
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Invalid comparison between Unknown and I4
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		Town town = settlement.Town;
		if (town == null)
		{
			return;
		}
		bool haveBuilding = false;
		int level = 0;
		if (((SettlementComponent)town).IsTown)
		{
			foreach (BuildingType item in BuildingType.All)
			{
				if ((int)item.BuildingLocation != 0 || item == DefaultBuildingTypes.Fortifications)
				{
					continue;
				}
				GetBuildingProbability(out haveBuilding, out level);
				if (haveBuilding)
				{
					if (level > 3)
					{
						level = 3;
					}
					town.Buildings.Add(new Building(item, town, 0f, level));
				}
			}
			foreach (BuildingType item2 in BuildingType.All)
			{
				BuildingType buildingType = item2;
				if (!town.Buildings.Any((Building k) => k.BuildingType == buildingType) && (int)buildingType.BuildingLocation == 0)
				{
					town.Buildings.Add(new Building(buildingType, town, 0f, 0));
				}
			}
		}
		else if (((SettlementComponent)town).IsCastle)
		{
			foreach (BuildingType item3 in BuildingType.All)
			{
				if ((int)item3.BuildingLocation != 1 || item3 == DefaultBuildingTypes.Wall)
				{
					continue;
				}
				GetBuildingProbability(out haveBuilding, out level);
				if (haveBuilding)
				{
					if (level > 3)
					{
						level = 3;
					}
					town.Buildings.Add(new Building(item3, town, 0f, level));
				}
			}
			foreach (BuildingType item4 in BuildingType.All)
			{
				BuildingType buildingType2 = item4;
				if (!town.Buildings.Any((Building k) => k.BuildingType == buildingType2) && (int)buildingType2.BuildingLocation == 1)
				{
					town.Buildings.Add(new Building(buildingType2, town, 0f, 0));
				}
			}
		}
		int num = MBRandom.RandomInt(1, 4);
		int num2 = 1;
		foreach (BuildingType item5 in BuildingType.All)
		{
			if ((int)item5.BuildingLocation == 2)
			{
				Building val = new Building(item5, town, 0f, 1);
				town.Buildings.Add(val);
				if (num2 == num)
				{
					val.IsCurrentlyDefault = true;
				}
				num2++;
			}
		}
		foreach (Building item6 in town.Buildings.OrderByDescending((Building k) => k.CurrentLevel))
		{
			if (item6.CurrentLevel != 3 && item6.CurrentLevel != item6.BuildingType.StartLevel && (int)item6.BuildingType.BuildingLocation != 2)
			{
				town.BuildingsInProgress.Enqueue(item6);
			}
		}
	}

	private static void GetBuildingProbability(out bool haveBuilding, out int level)
	{
		level = MBRandom.RandomInt(0, 7);
		if (level < 4)
		{
			haveBuilding = false;
			return;
		}
		haveBuilding = true;
		level -= 3;
	}

	private static void WorkshopsCampaignBehavior_OnNewGameCreatedPartialFollowUp(Settlement settlement, int i)
	{
		if (i >= 10)
		{
			if (i == 10)
			{
				InitializeWorkshops(settlement);
				BuildWorkshopsAtGameStart(settlement);
			}
			if (i % 5 == 0)
			{
				RunTownShopsAtGameStart(settlement);
			}
		}
	}

	private static void InitializeWorkshops(Settlement settlement)
	{
		if (settlement.IsTown)
		{
			settlement.Town.InitializeWorkshops(4);
		}
	}

	private static void BuildWorkshopsAtGameStart(Settlement settlement)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (settlement.IsTown)
		{
			Town val = (Town)settlement.SettlementComponent;
			BuildArtisanWorkshop(val);
			for (int i = 1; i < val.Workshops.Length; i++)
			{
				BuildWorkshopForHero(SelectRandomOwner(val), i, changeOwnerName: true);
			}
		}
	}

	private static void BuildArtisanWorkshop(Town town)
	{
		Hero val = ((IEnumerable<Hero>)((SettlementComponent)town).Settlement.Notables).FirstOrDefault((Hero x) => x.IsArtisan) ?? ((IEnumerable<Hero>)((SettlementComponent)town).Settlement.Notables).FirstOrDefault();
		if (val != null)
		{
			WorkshopType val2 = WorkshopType.Find("artisans");
			town.Workshops[0].SetWorkshop(val, val2, Campaign.Current.Models.WorkshopModel.GetInitialCapital(1), false, 0, 1, (TextObject)null);
		}
	}

	private static void BuildWorkshopForHero(Hero ownerHero, int shopIndex, bool changeOwnerName)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		Settlement bornSettlement = ownerHero.BornSettlement;
		WorkshopType val = DecideBestWorkshopType(ownerHero.BornSettlement, shopIndex);
		if (val == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < bornSettlement.Town.Workshops.Length; i++)
		{
			if (bornSettlement.Town.Workshops[i].WorkshopType == null)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			bornSettlement.Town.Workshops[num].SetWorkshop(ownerHero, val, Campaign.Current.Models.WorkshopModel.GetInitialCapital(1), true, 0, 1, (TextObject)null);
			if (changeOwnerName)
			{
				TextObject val2 = new TextObject("", (Dictionary<string, object>)null);
				TextObject val3 = new TextObject("", (Dictionary<string, object>)null);
				NameGenerator.Current.GenerateHeroNameAndHeroFullName(ownerHero, ref val3, ref val2, true);
				ownerHero.CharacterObject.HeroObject.SetName(val2, val3);
			}
		}
	}

	private static Hero SelectRandomOwner(Town town)
	{
		Hero result = null;
		Settlement settlement = ((SettlementComponent)town).Settlement;
		float num = 0f;
		foreach (Hero notable in settlement.Notables)
		{
			int numberOfOwnedWorkshop = GetNumberOfOwnedWorkshop(notable, town);
			float num2 = notable.Power / (float)Math.Pow(10.0, numberOfOwnedWorkshop);
			num += num2;
		}
		float num3 = num * MBRandom.RandomFloat;
		foreach (Hero notable2 in settlement.Notables)
		{
			int numberOfOwnedWorkshop2 = GetNumberOfOwnedWorkshop(notable2, town);
			float num4 = notable2.Power / (float)Math.Pow(10.0, numberOfOwnedWorkshop2);
			num3 -= num4;
			if ((double)num3 < 0.0)
			{
				result = notable2;
				break;
			}
		}
		return result;
	}

	private static WorkshopType DecideBestWorkshopType(Settlement currentSettlement, int shopIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<ItemCategory, float> dictionary = new Dictionary<ItemCategory, float>();
		float num = Campaign.AverageDistanceBetweenTwoFortifications * 3f;
		foreach (Settlement item2 in Settlement.All)
		{
			if (!item2.IsVillage)
			{
				continue;
			}
			Vec2 position2D = item2.Village.TradeBound.Position2D;
			float num2 = ((Vec2)(ref position2D)).Distance(currentSettlement.Position2D);
			if (!((double)num2 < (double)num))
			{
				continue;
			}
			Village village = item2.Village;
			foreach (var production in village.VillageType.Productions)
			{
				ItemCategory val = production.Item1.ItemCategory;
				float item = production.Item2;
				if (val == DefaultItemCategories.Cow || val == DefaultItemCategories.Sheep || val == DefaultItemCategories.Hog)
				{
					val = DefaultItemCategories.Hides;
				}
				float num3 = ((currentSettlement != village.TradeBound) ? ((num - num2) / num) : 3f) * item;
				if (dictionary.TryGetValue(val, out var value))
				{
					dictionary[val] = value + num3;
				}
				else
				{
					dictionary.Add(val, num3);
				}
			}
		}
		float num4 = 0f;
		foreach (WorkshopType item3 in WorkshopType.All)
		{
			if (!item3.IsHidden)
			{
				float num5 = FindTotalInputDensityScore(currentSettlement, item3, dictionary);
				num4 += num5;
			}
		}
		float num6 = 1f;
		float num7 = num4 * num6;
		WorkshopType result = null;
		foreach (WorkshopType item4 in WorkshopType.All)
		{
			if (!item4.IsHidden)
			{
				float num8 = FindTotalInputDensityScore(currentSettlement, item4, dictionary);
				num7 -= num8;
				if ((double)num7 < 0.0)
				{
					result = item4;
					break;
				}
			}
		}
		return result;
	}

	private static int GetNumberOfOwnedWorkshop(Hero notable, Town town)
	{
		return town.Workshops.Count((Workshop t) => ((SettlementArea)t).Owner == notable);
	}

	private static float FindTotalInputDensityScore(Settlement bornSettlement, WorkshopType workshop, IDictionary<ItemCategory, float> productionDict)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = 0; i < bornSettlement.Town.Workshops.Length; i++)
		{
			if (bornSettlement.Town.Workshops[i].WorkshopType == workshop)
			{
				num++;
			}
		}
		float num2 = 0f;
		foreach (Production production in workshop.Productions)
		{
			Production current = production;
			num2 += ((Production)(ref current)).ConversionSpeed;
		}
		float num3 = 0f;
		foreach (Production production2 in workshop.Productions)
		{
			Production current2 = production2;
			foreach (var input in ((Production)(ref current2)).Inputs)
			{
				ItemCategory item = input.Item1;
				float num4 = ((item != DefaultItemCategories.Hides) ? Campaign.Current.Models.VillageProductionCalculatorModel.CalculateProductionSpeedOfItemCategory(item) : 3f);
				if (productionDict.TryGetValue(item, out var value))
				{
					num3 += (float)((double)value / (double)num4 * ((double)((Production)(ref current2)).ConversionSpeed / (double)num2));
				}
			}
		}
		return (float)Math.Pow(num3 * ((float)workshop.Frequency * (float)(1.0 / ((1.0 + (double)num) * (1.0 + (double)num) * (1.0 + (double)num)))), 0.800000011920929);
	}

	private static void RunTownShopsAtGameStart(Settlement settlement)
	{
		if (settlement.IsTown)
		{
			Town town = settlement.Town;
			WorkshopsCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<WorkshopsCampaignBehavior>();
			MethodInfo method = typeof(WorkshopsCampaignBehavior).GetMethod("RunTownWorkshop", BindingFlags.Instance | BindingFlags.NonPublic);
			Workshop[] workshops = town.Workshops;
			foreach (Workshop val in workshops)
			{
				method.Invoke(campaignBehavior, new object[3] { town, val, true });
			}
		}
	}

	private static void CommonAreaCampaignBehavior_OnNewGameCreatedPartialFollowUp(Settlement settlement, int i)
	{
		List<Settlement> list = ((IEnumerable<Settlement>)Campaign.Current.Settlements).Where((Settlement s) => s.IsTown || s.IsVillage).ToList();
		int count = list.Count;
		int num = count / 100 + ((count % 100 > i) ? 1 : 0);
		int num2 = count / 100 * i;
		for (int num3 = 0; num3 < i; num3++)
		{
			num2 += ((count % 100 > num3) ? 1 : 0);
		}
		for (int num4 = 0; num4 < num; num4++)
		{
			if (num2 + num4 == list.Count - 1)
			{
				DistributeCommonAreaAtGameStart(settlement);
			}
		}
	}

	private static void DistributeCommonAreaAtGameStart(Settlement settlement)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (CommonArea commonArea in settlement.CommonAreas)
		{
			if (commonArea.CommonAreaPartyComponent == null && (int)commonArea.State == 0)
			{
				float num2 = 0f;
				List<Hero> list = ((IEnumerable<Hero>)settlement.Notables).ToList();
				foreach (Hero item in list)
				{
					if ((settlement.IsTown && item.IsGangLeader) || (settlement.IsVillage && item.IsGangLeader))
					{
						num2 += 0.14f;
					}
				}
				float num3 = 1f;
				foreach (Hero item2 in list)
				{
					if ((settlement.IsTown && item2.IsGangLeader) || (settlement.IsVillage && item2.IsGangLeader))
					{
						num3 -= 0.14f;
						if ((double)num3 <= 0.0)
						{
							DistributeCommonAreaInternal(commonArea, item2);
							break;
						}
					}
				}
			}
			num++;
		}
	}

	private static void DistributeCommonAreaInternal(CommonArea commonArea, Hero hero)
	{
		Debug.Print("ALLEY : " + (object)((SettlementArea)commonArea).Settlement.Name, 0, (DebugColor)0, 32768uL);
		if (hero.Clan != null && hero.Clan.IsMinorFaction)
		{
			Debug.Print("ALLEY OF MINOR FACTION : " + ((object)((SettlementArea)commonArea).Settlement.Name)?.ToString() + " (" + ((object)hero.Name)?.ToString() + ")", 0, (DebugColor)0, 16384uL);
		}
		CommonAreaPartyComponent.CreateCommonAreaParty("troops_of_" + ((MBObjectBase)hero).StringId + "_1", ((SettlementArea)commonArea).Settlement, hero, commonArea, 1f);
	}

	private static void UrbanCharactersCampaignBehavior_OnNewGameCreated(Settlement settlement)
	{
		SpawnUrbanCharactersAtGameStart(settlement);
	}

	private static void UrbanCharactersCampaignBehavior_OnNewGameCreatedPartialFollowUp(Settlement settlement, int i)
	{
		if (i != 1)
		{
			return;
		}
		SetInitialRelationsBetweenNotablesAndLords(settlement);
		int num = 50;
		for (int j = 0; j < num; j++)
		{
			foreach (Hero notable in settlement.Notables)
			{
				if (notable.IsNotable)
				{
					UpdateNotableSupport(notable);
				}
			}
		}
	}

	private static void SpawnUrbanCharactersAtGameStart(Settlement settlement)
	{
		if (settlement.IsTown)
		{
			int targetNotableCountForSettlement = Campaign.Current.Models.NotableSpawnModel.GetTargetNotableCountForSettlement(settlement, (Occupation)17);
			for (int i = 0; i < targetNotableCountForSettlement; i++)
			{
				HeroCreator.CreateHeroAtOccupation((Occupation)17, settlement);
			}
			int targetNotableCountForSettlement2 = Campaign.Current.Models.NotableSpawnModel.GetTargetNotableCountForSettlement(settlement, (Occupation)18);
			for (int j = 0; j < targetNotableCountForSettlement2; j++)
			{
				HeroCreator.CreateHeroAtOccupation((Occupation)18, settlement);
			}
			int targetNotableCountForSettlement3 = Campaign.Current.Models.NotableSpawnModel.GetTargetNotableCountForSettlement(settlement, (Occupation)21);
			for (int k = 0; k < targetNotableCountForSettlement3; k++)
			{
				HeroCreator.CreateHeroAtOccupation((Occupation)21, settlement);
			}
		}
		else if (settlement.IsVillage)
		{
			int targetNotableCountForSettlement4 = Campaign.Current.Models.NotableSpawnModel.GetTargetNotableCountForSettlement(settlement, (Occupation)22);
			for (int l = 0; l < targetNotableCountForSettlement4; l++)
			{
				HeroCreator.CreateHeroAtOccupation((Occupation)22, settlement);
			}
			int targetNotableCountForSettlement5 = Campaign.Current.Models.NotableSpawnModel.GetTargetNotableCountForSettlement(settlement, (Occupation)20);
			for (int m = 0; m < targetNotableCountForSettlement5; m++)
			{
				HeroCreator.CreateHeroAtOccupation((Occupation)20, settlement);
			}
		}
	}

	public static void SetInitialRelationsBetweenNotablesAndLords(Settlement settlement)
	{
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < settlement.Notables.Count; i++)
		{
			Hero val = settlement.Notables[i];
			if (!val.IsNotable)
			{
				continue;
			}
			foreach (Hero lord in settlement.MapFaction.Lords)
			{
				if (lord == val || lord != lord.Clan.Leader || lord.MapFaction != settlement.MapFaction)
				{
					continue;
				}
				float chanceOfConflict = (float)((double)HeroHelper.NPCPersonalityClashWithNPC(val, lord) * 0.00999999977648258 * 2.5);
				float randomFloat = MBRandom.RandomFloat;
				float num = Campaign.MapDiagonal;
				foreach (Settlement settlement2 in lord.Clan.Settlements)
				{
					float num2;
					if (settlement != settlement2)
					{
						Vec2 position2D = settlement2.Position2D;
						num2 = ((Vec2)(ref position2D)).Distance(settlement.Position2D);
					}
					else
					{
						num2 = 0f;
					}
					float num3 = num2;
					if ((double)num3 < (double)num)
					{
						num = num3;
					}
				}
				float num4 = (((double)num < 100.0) ? ((float)(1.0 - (double)num / 100.0)) : 0f);
				float num5 = (float)((double)num4 * (double)MBRandom.RandomFloat + (1.0 - (double)num4));
				if ((double)MBRandom.RandomFloat < 0.200000002980232)
				{
					num5 = (float)(1.0 / (0.5 + 0.5 * (double)num5));
				}
				float num6 = randomFloat * num5;
				if ((double)num6 > 1.0)
				{
					num6 = 1f;
				}
				DetermineRelation(val, lord, num6, chanceOfConflict);
			}
			for (int j = i + 1; j < settlement.Notables.Count; j++)
			{
				Hero val2 = settlement.Notables[j];
				if (val2.IsNotable)
				{
					float chanceOfConflict2 = (float)((double)HeroHelper.NPCPersonalityClashWithNPC(val, val) * 0.00999999977648258 * 2.5);
					float randomValue = MBRandom.RandomFloat;
					if (val.CharacterObject.Occupation == val2.CharacterObject.Occupation)
					{
						randomValue = (float)(1.0 - 0.25 * (double)MBRandom.RandomFloat);
					}
					DetermineRelation(val, val2, randomValue, chanceOfConflict2);
				}
			}
		}
	}

	private static void DetermineRelation(Hero hero1, Hero hero2, float randomValue, float chanceOfConflict)
	{
		float num = 0.3f;
		if ((double)randomValue < (double)num)
		{
			int num2 = (int)(((double)num - (double)randomValue) * ((double)num - (double)randomValue) / ((double)num * (double)num) * 100.0);
			if (num2 > 0)
			{
				ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero1, hero2, num2, true);
			}
		}
		else if (!((double)randomValue <= 1.0 - (double)chanceOfConflict))
		{
			int num3 = -(int)(((double)randomValue - (1.0 - (double)chanceOfConflict)) * ((double)randomValue - (1.0 - (double)chanceOfConflict)) / ((double)chanceOfConflict * (double)chanceOfConflict) * 100.0);
			if (num3 < 0)
			{
				ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero1, hero2, num3, true);
			}
		}
	}

	private static void UpdateNotableSupport(Hero notable)
	{
		if (notable.SupporterOf == null)
		{
			foreach (Clan nonBanditFaction in Clan.NonBanditFactions)
			{
				if (nonBanditFaction.Leader != null)
				{
					int relation = notable.GetRelation(nonBanditFaction.Leader);
					if (relation > 50 && (double)MBRandom.RandomFloat < (double)((float)(relation - 50) / 2000f))
					{
						notable.SupporterOf = nonBanditFaction;
					}
				}
			}
			return;
		}
		int relation2 = notable.GetRelation(notable.SupporterOf.Leader);
		if (relation2 < 0)
		{
			notable.SupporterOf = null;
		}
		else if (relation2 < 50 && !((double)MBRandom.RandomFloat >= (double)((float)(50 - relation2) / 500f)))
		{
			notable.SupporterOf = null;
		}
	}

	private static void AmbitionOnNewGameCreatedPartialFollowUpEnd(Settlement settlement)
	{
	}
}
