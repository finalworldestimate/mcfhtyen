using System;
using System.Collections.Generic;
using System.IO;
using BaseOverhaul;
using BaseOverhaul.GameData;
using BaseOverhaul.SceneMissionLogic;
using BaseOverhaul.Utils;
using HarmonyLib;
using Newtonsoft.Json;
using QuestSystem.QuestManager;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;
using TheLandOfSika.Behaviors;
using TheLandOfSika.CustomGameModels;
using TheLandOfSika.CustomGauntletUI;
using TheLandOfSika.CustomMissionLogic;
using TheLandOfSika.GameData;
using TheLandOfSika.GameManager;
using TheLandOfSika.SceneMissionLogic;
using TheLandOfSika.SikaSettlement;

namespace TheLandOfSika;

public class SubModule : MBSubModuleBase
{
	public static bool IsSika = true;

	public static bool _isLoadFinished = false;

	public static string new_map_name = "sika_main_map";

	public static bool SikaSandBoxMode = false;

	public static readonly string ConfigFilePath = Path.Combine(Path.GetDirectoryName(ModuleHelper.GetModuleFullPath("TheLandOfSika") + "ModuleData/"), "config.json");

	private int test = 0;

	public static bool IsSikaDiplomacy = false;

	private Scene _scene;

	private MBAgentRendererSceneController _agentRendererSceneController;

	private Dictionary<string, uint> _sceneLevels;

	private int _battleTerrainIndexMapWidth;

	private int _battleTerrainIndexMapHeight;

	private byte[] _battleTerrainIndexMap;

	private readonly Vec2 _terrainSize = new Vec2(848f, 848f);

	private Kingdom kingdom = null;

	private float ThinkDuration = 0f;

	private bool Thinking = false;

	private Vec2 go_to = new Vec2(0f, 0f);

	private AiBehavior current_ai;

	private AiBehavior last_ai;

	public static SikaConfig sikaConfig { get; private set; }

	public MapPatchData GetMapPatchAtPosition(Vec2 position)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		_scene = Scene.CreateNewScene(false, false, (DecalAtlasGroup)0, "MapScene");
		MBMapScene.GetBattleSceneIndexMap(_scene, ref _battleTerrainIndexMap, ref _battleTerrainIndexMapWidth, ref _battleTerrainIndexMapHeight);
		if (_battleTerrainIndexMap != null)
		{
			float x = position.x;
			Vec2 terrainSize = _terrainSize;
			int num = MathF.Floor(x / ((Vec2)(ref terrainSize)).X * (float)_battleTerrainIndexMapWidth);
			float y = position.y;
			terrainSize = _terrainSize;
			int num2 = MathF.Floor(y / ((Vec2)(ref terrainSize)).Y * (float)_battleTerrainIndexMapHeight);
			num = MBMath.ClampIndex(num, 0, _battleTerrainIndexMapWidth);
			int num3 = (MBMath.ClampIndex(num2, 0, _battleTerrainIndexMapHeight) * _battleTerrainIndexMapWidth + num) * 2;
			byte sceneIndex = _battleTerrainIndexMap[num3];
			byte b = _battleTerrainIndexMap[num3 + 1];
			Vec2 normalizedCoordinates = default(Vec2);
			((Vec2)(ref normalizedCoordinates))._002Ector((float)(b & 0xF) / 15f, (float)((b >> 4) & 0xF) / 15f);
			return new MapPatchData
			{
				sceneIndex = sceneIndex,
				normalizedCoordinates = normalizedCoordinates
			};
		}
		return default(MapPatchData);
	}

	protected override void OnSubModuleLoad()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Harmony val = new Harmony("DarkKnight.MB2.TheLandOfSika");
		val.PatchAll();
		foreach (string item in new List<string> { "ui_charactercreation_vanilla", "ui_charactercreation_3", "ui_charactercreation_4", "encounter_escape", "encounter_escape_fail_male", "encounter_lose", "encounter_win" })
		{
			LoadPNG(item);
		}
		InitizlizeMenu();
	}

	private void InitizlizeMenu()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		List<InitialStateOption> list = ReflectUtils.ReflectField<List<InitialStateOption>>("_initialStateOptions", Module.CurrentModule);
		list.RemoveAll((InitialStateOption x) => x.Id == "ContinueCampaign" || x.Id == "StoryModeNewGame" || x.Id == "CustomBattle" || x.Id == "SandBoxNewGame");
		TextObject reasonText = new TextObject("You shouldn't see this line.", (Dictionary<string, object>)null);
		InitialStateOption val = new InitialStateOption("TheLandOfSika", new TextObject("{=strTheLandOfSika}The Land Of Sika", (Dictionary<string, object>)null), 2, (Action)delegate
		{
			StartSikaSandBox();
		}, (Func<ValueTuple<bool, TextObject>>)(() => (false, reasonText)));
		Module.CurrentModule.AddInitialStateOption(val);
	}

	private void StartSikaSandBox()
	{
		MBGameManager.StartNewGame((MBGameManager)(object)new SikaSandBoxGameManager());
	}

	private void dsad(bool IsComplete)
	{
	}

	protected override void OnApplicationTick(float dt)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		if (SikaExtensionDataMethod.GlobalSoundEvent != null && SikaExtensionDataMethod.TempTime != null && SikaExtensionDataMethod.TempTime.Check(MBCommon.GetApplicationTime()))
		{
			SikaExtensionDataMethod.GlobalSoundEvent.Stop();
			SikaExtensionDataMethod.GlobalSoundEvent = null;
			SikaExtensionDataMethod.TempTime = null;
		}
		GameStateManager current = GameStateManager.Current;
		GameState obj = ((current != null) ? current.ActiveState : null);
		MapState val;
		if ((val = (MapState)(object)((obj is MapState) ? obj : null)) != null && PlayerEncounter.Current == null && Input.IsKeyPressed((InputKey)22) && !val.AtMenu && !((GameState)val).IsMenuState)
		{
			GameMenu.ActivateGameMenu("PlayerPartyMenu");
		}
		if (Input.IsKeyPressed((InputKey)16) && QuestResourceTool.questResourceTool != null && GameStateManager.Current.ActiveState != null && !GameStateManager.Current.ActiveState.IsMenuState && !GameStateManager.Current.ActiveState.IsMusicMenuState && !MBCommon.IsPaused && Mission.Current != null && (int)Mission.Current.Mode != 2 && !Mission.Current.IsInPhotoMode && QuestResourceTool.questResourceTool != null && QuestResourceTool.questResourceTool.QuestState > 1)
		{
			ToolCreationScreen.CreateVMLayer();
		}
		if (Input.IsKeyPressed((InputKey)73))
		{
			InformationManager.DisplayMessage(new InformationMessage(GetMapPatchAtPosition(MobileParty.MainParty.Position2D).sceneIndex.ToString()));
		}
	}

	private void action22()
	{
		ScreenManager.PushScreen((ScreenBase)(object)new SikaSettlementScreen());
	}

	private void LoadPNG(string Name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		new SpriteData("SikaSpriteData").Load(UIResourceManager.UIResourceDepot);
		SpriteData spriteData = UIResourceManager.SpriteData;
		Texture val = Texture.LoadTextureFromPath(Name + ".png", ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/GauntletUI");
		val.PreloadTexture(true);
		Texture item = new Texture((ITexture)new EngineTexture(val));
		SpriteCategory val2 = spriteData.SpriteCategories[Name];
		val2.SpriteSheets.Add(item);
		val2.Load((ITwoDimensionResourceContext)(object)UIResourceManager.ResourceContext, UIResourceManager.UIResourceDepot);
		UIResourceManager.BrushFactory.Initialize();
	}

	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		((MBSubModuleBase)this).OnGameStart(game, gameStarterObject);
		if (game.GameType is Campaign)
		{
			SikaSandBoxMode = true;
			CampaignGameStarter campaignStarter = (CampaignGameStarter)gameStarterObject;
			AddModels(campaignStarter);
			AddBehaviors((CampaignGameStarter)(object)((gameStarterObject is CampaignGameStarter) ? gameStarterObject : null));
			if (!_isLoadFinished)
			{
			}
			_isLoadFinished = true;
		}
	}

	public override void OnGameEnd(Game game)
	{
		if (game.GameType is Campaign)
		{
			QuestMeetSikaKnight.questMeetSikaKnight = null;
			QuestPlayerHouse.questPlayerHouse = null;
			QuestRaisingLord.questRaisingLord = null;
			QuestResourceTool.questResourceTool = null;
			QuestSikaLord.questSikaLord = null;
			QuestWiseSage.questWiseSage = null;
			SikaQuestFirst.sikaQuestFirst = null;
			QuestBanditXiang.questBanditXiang = null;
			QuestBlueIce.questBlueIce = null;
			SikaQuestPlayerSettlement.sikaQuestPlayerSettlement = null;
			SikaQuestSaveSlaves.sikaQuestSaveSlaves = null;
			SikaQuestSecretLetter.sikaQuestSecretLetter = null;
			SikaQuestFirst.SikaStoryBeginLog = null;
			SikaQuestFirst.SikaStoryBanditLog = null;
			QuestSikaLord.questSikaLord = null;
			QuestMysteriousWitch.questMysteriousWitch = null;
			QuestSikaHistoryKajer.questSikaHistoryKajer = null;
			QuestMysteriousWitch.questMysteriousWitch = null;
			QuestElinVillage.questElinVillage = null;
			QuestBanishLand.questBanishLand = null;
			CustomGameSetting.customGameSetting = new CustomGameSetting();
			GameResourcesData.instance = new GameResourcesData();
			GameSelfSettlementData.instance = new GameSelfSettlementData();
			SikaConfig.sikaConfig = new SikaConfig();
			SpecialClanBehavior.ClanParties = new Dictionary<string, List<MobileParty>>();
			SikaTowerBehaviour.isloaded_2 = false;
		}
	}

	private void AddBehaviors(CampaignGameStarter gameInitializer)
	{
		IsSikaDiplomacy = true;
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SikaDiplomacyBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new CommonBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SettlementMenuBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SpecialClanBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SikaTowerBehaviour());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SikaKingdomBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SpecialClanKingdomBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new SikaTownExtentionBehavior());
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new PlayerLogicBehavior());
	}

	private void AddModels(CampaignGameStarter campaignStarter)
	{
		campaignStarter.AddModel((GameModel)(object)new CustomAgentChangeModel());
		campaignStarter.AddModel((GameModel)(object)new CustomCalculateDamage());
		campaignStarter.AddModel((GameModel)(object)new CustomCharacterStatsModel());
		campaignStarter.AddModel((GameModel)(object)new CustomFoodConsumtionModel());
		campaignStarter.AddModel((GameModel)(object)new CustomMoraleModel());
		campaignStarter.AddModel((GameModel)(object)new CustomPartyHeal());
		campaignStarter.AddModel((GameModel)(object)new CustomPartySpeedModel());
		campaignStarter.AddModel((GameModel)(object)new CustomPartyTrainingModel());
		campaignStarter.AddModel((GameModel)(object)new CustomPartyTroopUpgradeModel());
		campaignStarter.AddModel((GameModel)(object)new CustomPartyVisibility());
		campaignStarter.AddModel((GameModel)(object)new CustomPartyWage());
		campaignStarter.AddModel((GameModel)(object)new CustomRansomValueCalculationModel());
		campaignStarter.AddModel((GameModel)(object)new SikaBattleMoraleModel());
		campaignStarter.AddModel((GameModel)(object)new CustomDefaultEncounterModel());
	}

	private static void LoadConfig()
	{
		if (File.Exists(ConfigFilePath))
		{
			try
			{
				sikaConfig = JsonConvert.DeserializeObject<SikaConfig>(File.ReadAllText(ConfigFilePath));
			}
			catch
			{
				throw new Exception("Config Encounter Errors.");
			}
		}
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (SikaSandBoxMode && (int)Mission.Current.CombatType == 0)
		{
			switch (mission.GetMissionType())
			{
			case TorchFlagSetting.MissionType.FieldBattle:
				mission.AddMissionBehavior((MissionBehavior)(object)new SpecialLootLogic());
				mission.AddMissionBehavior((MissionBehavior)(object)new BattleResourcesLogic());
				break;
			case TorchFlagSetting.MissionType.Siege:
				mission.AddMissionBehavior((MissionBehavior)(object)new SpecialLootLogic());
				mission.AddMissionBehavior((MissionBehavior)(object)new BattleResourcesLogic());
				break;
			case TorchFlagSetting.MissionType.Hideout:
				break;
			case TorchFlagSetting.MissionType.Tournament:
				break;
			case TorchFlagSetting.MissionType.TownVisit:
				break;
			case TorchFlagSetting.MissionType.VillageVisit:
				mission.AddMissionBehavior((MissionBehavior)(object)new CollectResourcesMissionLogic());
				break;
			case TorchFlagSetting.MissionType.CustomBattle:
				break;
			case TorchFlagSetting.MissionType.Unknown:
				mission.AddMissionBehavior((MissionBehavior)(object)new SikaKnightHallMissionLogic());
				break;
			}
		}
	}

	private void chatDialog()
	{
	}
}
