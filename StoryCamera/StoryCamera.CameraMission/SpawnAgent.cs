using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using SandBox.Objects.AnimationPoints;
using SandBox.Objects.Usables;
using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.MountAndBlade.Source.Objects;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.CameraMission;

public class SpawnAgent : MissionLogic
{
	private const float PercentageForCheckPairedUsableMachinesFirst = 0.7f;

	private const float PassageUsageDeltaTime = 30f;

	private static readonly uint[] _tournamentTeamColors = new uint[11]
	{
		4294110933u, 4290269521u, 4291535494u, 4286151096u, 4290286497u, 4291600739u, 4291868275u, 4287285710u, 4283204487u, 4287282028u,
		4290300789u
	};

	private static readonly uint[] _empireHeroClothColors = new uint[13]
	{
		4291528279u, 4290276438u, 4290269521u, 4284852366u, 4286228910u, 4283542194u, 4286151096u, 4284963729u, 4288833640u, 4288572253u,
		4287586439u, 4285745029u, 4286071139u
	};

	private static readonly uint[] _sturgiaHeroClothColors = new uint[13]
	{
		4290289001u, 4288652894u, 4287868002u, 4285442652u, 4287080046u, 4284842410u, 4285047948u, 4283010986u, 4282619302u, 4285512133u,
		4290148171u, 4290086464u, 4291270999u
	};

	private static readonly uint[] _aseraiHeroClothColors = new uint[15]
	{
		4290276438u, 4290148171u, 4291528279u, 4282880383u, 4289758794u, 4281434977u, 4290879574u, 4292654718u, 4291735684u, 4290285174u,
		4290475610u, 4288438863u, 4290472789u, 4283397725u, 4283144585u
	};

	private static readonly uint[] _vlandiaHeroClothColors = new uint[14]
	{
		4289761132u, 4289958756u, 4290610530u, 4290085254u, 4288438646u, 4288115639u, 4284835242u, 4285571727u, 4288569965u, 4286230451u,
		4290080353u, 4288911473u, 4287930717u, 4284918381u
	};

	private static readonly uint[] _battaniaHeroClothColors = new uint[13]
	{
		4285839483u, 4287282028u, 4288129365u, 4290221889u, 4289887020u, 4288977744u, 4289499237u, 4290220376u, 4291855694u, 4288832825u,
		4281894195u, 4286027611u, 4285364809u
	};

	private static readonly uint[] _khuzaitHeroClothColors = new uint[12]
	{
		4286362809u, 4285633960u, 4285642139u, 4289629300u, 4290874464u, 4289626441u, 4289100112u, 4290356599u, 4291141740u, 4291539052u,
		4290227326u, 4291016062u
	};

	private static readonly uint[] _villagerClothColors = new uint[35]
	{
		4292860590u, 4291351206u, 4289117081u, 4288460959u, 4287541416u, 4288922566u, 4292654718u, 4289243320u, 4290286483u, 4290288531u,
		4290156159u, 4291136871u, 4289233774u, 4291205980u, 4291735684u, 4292722283u, 4293119406u, 4293911751u, 4294110933u, 4291535494u,
		4289955192u, 4289631650u, 4292133587u, 4288785593u, 4286288275u, 4286222496u, 4287601851u, 4286622134u, 4285898909u, 4285638289u,
		4289830302u, 4287593853u, 4289957781u, 4287071646u, 4284445583u
	};

	private static int _disabledFaceId = -1;

	private static int _disabledFaceIdForAnimals = 1;

	private readonly Dictionary<string, List<UsableMachine>> _usablePoints;

	private readonly Dictionary<string, List<UsableMachine>> _pairedUsablePoints;

	private List<UsableMachine> _disabledPassages;

	private readonly Location _previousLocation;

	private readonly Location _currentLocation;

	private readonly string _playerSpecialSpawnTag;

	private BasicMissionTimer _checkPossibleQuestTimer;

	private float _passageUsageTime;

	public List<UsableMachine> TownPassageProps
	{
		get
		{
			_usablePoints.TryGetValue("npc_passage", out var value);
			return value;
		}
	}

	public bool HasPassages()
	{
		List<UsableMachine> value;
		return _usablePoints.TryGetValue("npc_passage", out value) && value.Count > 0;
	}

	public SpawnAgent(string playerSpecialSpawnTag = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		_previousLocation = (((int)Campaign.Current.GameMode == 1) ? Campaign.Current.GameMenuManager.PreviousLocation : null);
		if (_previousLocation != null && !_currentLocation.LocationsOfPassages.Contains(_previousLocation))
		{
			Debug.FailedAssert(string.Concat("No passage from ", _previousLocation.DoorName, " to ", _currentLocation.DoorName), "C:\\Develop\\mb3\\Source\\Bannerlord\\SandBox\\Source\\Missions\\SpawnAgent.cs", ".ctor", 79);
			_previousLocation = null;
		}
		_usablePoints = new Dictionary<string, List<UsableMachine>>();
		_pairedUsablePoints = new Dictionary<string, List<UsableMachine>>();
		_disabledPassages = new List<UsableMachine>();
		_checkPossibleQuestTimer = new BasicMissionTimer();
		_playerSpecialSpawnTag = playerSpecialSpawnTag;
	}

	public override void OnCreated()
	{
		if (_currentLocation != null)
		{
			CampaignMission.Current.Location = _currentLocation;
		}
	}

	public override void EarlyStart()
	{
		_passageUsageTime = ((MissionBehavior)this).Mission.CurrentTime + 30f;
		InitializePairedUsableObjects();
		((MissionBehavior)this).Mission.SetReportStuckAgentsMode(true);
	}

	public override void AfterStart()
	{
		Mission.Current.Teams.Add((BattleSideEnum)1, uint.MaxValue, uint.MaxValue, (Banner)null, true, false, true);
		Mission.Current.Teams.Player = ((ReadOnlyCollection<Team>)(object)Mission.Current.Teams)[0];
		Mission.Current.PlayerTeam = Mission.Current.Teams.Player;
		Mission.Current.Teams.Add((BattleSideEnum)0, uint.MaxValue, uint.MaxValue, (Banner)null, true, false, true);
		Mission.Current.Teams.ReflectionAttribute<TeamCollection, Team>("PlayerEnemy", ((ReadOnlyCollection<Team>)(object)Mission.Current.Teams)[1]);
		Mission.Current.PlayerTeam.SetIsEnemyOf(Mission.Current.PlayerEnemyTeam, true);
		Mission.Current.PlayerEnemyTeam.SetIsEnemyOf(Mission.Current.PlayerTeam, true);
		SpawnPlayer();
	}

	public Agent SpawnTroop(IAgentOriginBase troopOrigin, bool isPlayerSide, bool hasFormation, bool spawnWithHorse, bool isReinforcement, bool enforceSpawningOnInitialPoint, int formationTroopCount, int formationTroopIndex, bool isAlarmed, bool wieldInitialWeapons, bool forceDismounted, Vec3? initialPosition, Vec2? initialDirection, string specialActionSet = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		BasicCharacterObject troop = troopOrigin.Troop;
		Team agentTeam = Mission.GetAgentTeam(troopOrigin, isPlayerSide);
		if (troop.IsPlayerCharacter && !forceDismounted)
		{
			spawnWithHorse = true;
		}
		AgentBuildData obj = new AgentBuildData(troop).ClothingColor1(((MissionBehavior)this).Mission.PlayerTeam.Color).ClothingColor2(((MissionBehavior)this).Mission.PlayerTeam.Color2).TroopOrigin((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, GetPlayerCharacter(), -1, default(UniqueTroopDescriptor), false));
		EquipmentElement val = troop.Equipment[(EquipmentIndex)10];
		AgentBuildData val2 = obj.MountKey(MountCreationKey.GetRandomMountKeyString(((EquipmentElement)(ref val)).Item, troop.GetMountKeySeed())).Controller((ControllerType)1).Team(agentTeam)
			.Banner(troopOrigin.Banner)
			.ClothingColor1(agentTeam.Color);
		if (!troop.IsPlayerCharacter)
		{
			MatrixFrame val3 = MatrixFrame.Identity;
			GameEntity val4 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_special_000");
			if ((NativeObject)(object)val4 != (NativeObject)null)
			{
				val3 = val4.GetGlobalFrame();
				((Mat3)(ref val3.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
			if (_playerSpecialSpawnTag != null)
			{
				GameEntity val5 = null;
				UsableMachine val6 = GetAllUsablePointsWithTag(_playerSpecialSpawnTag).FirstOrDefault();
				if (val6 != null)
				{
					StandingPoint val7 = val6.StandingPoints.FirstOrDefault();
					val5 = ((val7 != null) ? ((ScriptComponentBehavior)val7).GameEntity : null);
				}
				if ((NativeObject)(object)val5 == (NativeObject)null)
				{
					val5 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag(_playerSpecialSpawnTag);
				}
				if ((NativeObject)(object)val5 != (NativeObject)null)
				{
					val3 = val5.GetGlobalFrame();
					((Mat3)(ref val3.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				}
			}
			val2.IsReinforcement(isReinforcement).InitialPosition(ref val3.origin);
		}
		if (initialPosition.HasValue)
		{
			Vec3 value = initialPosition.Value;
			val2.InitialPosition(ref value);
			Vec2 value2 = initialDirection.Value;
			val2.InitialDirection(ref value2);
		}
		if (spawnWithHorse)
		{
			val = troop.Equipment[(EquipmentIndex)10];
			val2.MountKey(MountCreationKey.GetRandomMountKeyString(((EquipmentElement)(ref val)).Item, troop.GetMountKeySeed()));
		}
		if (hasFormation)
		{
			Formation formation = agentTeam.GetFormation(troop.GetFormationClass());
			val2.Formation(formation);
			val2.FormationTroopCount(formationTroopCount).FormationTroopIndex(formationTroopIndex);
		}
		if (isPlayerSide && troop == Game.Current.PlayerTroop)
		{
			val2.Controller((ControllerType)2);
		}
		Agent val8 = Mission.Current.SpawnAgent(val2, false, 0);
		if (val8.Character.IsHero)
		{
			val8.SetAgentFlags((AgentFlag)(val8.GetAgentFlags() | 0x800000));
		}
		if (val8.IsAIControlled && isAlarmed)
		{
			val8.SetWatchState((WatchState)2);
		}
		if (wieldInitialWeapons)
		{
			val8.WieldInitialWeapons((WeaponWieldActionType)2);
		}
		if (!string.IsNullOrEmpty(specialActionSet))
		{
			AnimationSystemData val9 = MonsterExtensions.FillAnimationSystemData(val2.AgentMonster, MBGlobals.GetActionSet(specialActionSet), val8.Character.GetStepSize(), false);
			val8.SetActionSet(ref val9);
		}
		val8.AddComponent((AgentComponent)new HumanAIComponent(val8));
		return val8;
	}

	public override void OnRenderingStarted()
	{
	}

	public override void OnMissionTick(float dt)
	{
		float currentTime = ((MissionBehavior)this).Mission.CurrentTime;
		if (currentTime > _passageUsageTime)
		{
			_passageUsageTime = currentTime + 30f;
			if (PlayerEncounter.LocationEncounter != null && LocationComplex.Current != null)
			{
				LocationComplex.Current.AgentPassageUsageTick();
			}
		}
		List<Agent> list = Mission.Current.AllAgents.ToList();
	}

	public override void OnRemoveBehavior()
	{
		if (LocationComplex.Current == null)
		{
			return;
		}
		foreach (Location listOfLocation in LocationComplex.Current.GetListOfLocations())
		{
			if (listOfLocation.StringId == "center" || listOfLocation.StringId == "village_center" || listOfLocation.StringId == "lordshall" || listOfLocation.StringId == "prison" || listOfLocation.StringId == "tavern")
			{
				listOfLocation.RemoveAllCharacters((Predicate<LocationCharacter>)((LocationCharacter x) => !((BasicCharacterObject)x.Character).IsHero));
			}
		}
	}

	public override void OnAgentCreated(Agent agent)
	{
		((MissionBehavior)this).OnAgentCreated(agent);
	}

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
	{
		foreach (Agent agent in ((MissionBehavior)this).Mission.Agents)
		{
			CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
			if (component != null)
			{
				component.OnAgentRemoved(affectedAgent);
			}
		}
	}

	private void InitializePairedUsableObjects()
	{
		Dictionary<string, List<UsableMachine>> dictionary = new Dictionary<string, List<UsableMachine>>();
		foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
		{
			foreach (UsableMachine item in usablePoint.Value)
			{
				foreach (StandingPoint standingPoint in item.StandingPoints)
				{
					AnimationPoint val;
					if ((val = (AnimationPoint)(object)((standingPoint is AnimationPoint) ? standingPoint : null)) == null || !((NativeObject)(object)val.PairEntity != (NativeObject)null))
					{
						continue;
					}
					if (_pairedUsablePoints.ContainsKey(usablePoint.Key))
					{
						if (!_pairedUsablePoints[usablePoint.Key].Contains(item))
						{
							_pairedUsablePoints[usablePoint.Key].Add(item);
						}
					}
					else
					{
						_pairedUsablePoints.Add(usablePoint.Key, new List<UsableMachine> { item });
					}
					if (dictionary.ContainsKey(usablePoint.Key))
					{
						dictionary[usablePoint.Key].Add(item);
						continue;
					}
					dictionary.Add(usablePoint.Key, new List<UsableMachine> { item });
				}
			}
		}
		foreach (KeyValuePair<string, List<UsableMachine>> item2 in dictionary)
		{
			foreach (KeyValuePair<string, List<UsableMachine>> usablePoint2 in _usablePoints)
			{
				foreach (UsableMachine item3 in dictionary[item2.Key])
				{
					usablePoint2.Value.Remove(item3);
				}
			}
		}
	}

	private void GetAllProps()
	{
		Debug.Print("****************** Start Spawn Point Info (" + ((MissionBehavior)this).Mission.SceneName + ") ******************", 0, (DebugColor)12, 32768uL);
		GameEntity val = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("navigation_mesh_deactivator");
		if ((NativeObject)(object)val != (NativeObject)null)
		{
			NavigationMeshDeactivator firstScriptOfType = val.GetFirstScriptOfType<NavigationMeshDeactivator>();
			_disabledFaceId = firstScriptOfType.DisableFaceWithId;
			_disabledFaceIdForAnimals = firstScriptOfType.DisableFaceWithIdForAnimals;
		}
		_usablePoints.Clear();
		foreach (UsableMachine item in MBExtensions.FindAllWithType<UsableMachine>((IEnumerable<MissionObject>)((MissionBehavior)this).Mission.MissionObjects))
		{
			string[] tags = ((ScriptComponentBehavior)item).GameEntity.Tags;
			foreach (string key in tags)
			{
				if (!_usablePoints.ContainsKey(key))
				{
					_usablePoints.Add(key, new List<UsableMachine>());
				}
				_usablePoints[key].Add(item);
			}
		}
		if (Settlement.CurrentSettlement.IsTown || Settlement.CurrentSettlement.IsVillage)
		{
			foreach (AreaMarker item2 in MBExtensions.FindAllWithType<AreaMarker>((IEnumerable<MissionObject>)((MissionBehavior)this).Mission.ActiveMissionObjects).ToList())
			{
				string tag = item2.Tag;
				List<UsableMachine> usableMachinesInRange = item2.GetUsableMachinesInRange(item2.Tag.Contains("workshop") ? "unaffected_by_area" : null);
				if (!_usablePoints.ContainsKey(tag))
				{
					_usablePoints.Add(tag, new List<UsableMachine>());
				}
				foreach (UsableMachine item3 in usableMachinesInRange)
				{
					foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
					{
						if (usablePoint.Value.Contains(item3))
						{
							usablePoint.Value.Remove(item3);
						}
					}
					if (((ScriptComponentBehavior)item3).GameEntity.HasTag("hold_tag_always"))
					{
						string text = ((ScriptComponentBehavior)item3).GameEntity.Tags[0] + "_" + item2.Tag;
						((ScriptComponentBehavior)item3).GameEntity.AddTag(text);
						if (!_usablePoints.ContainsKey(text))
						{
							_usablePoints.Add(text, new List<UsableMachine>());
							_usablePoints[text].Add(item3);
						}
						else
						{
							_usablePoints[text].Add(item3);
						}
					}
				}
				if (_usablePoints.ContainsKey(tag))
				{
					usableMachinesInRange.RemoveAll((UsableMachine x) => _usablePoints[tag].Contains(x));
					if (usableMachinesInRange.Any())
					{
						_usablePoints[tag].AddRange(usableMachinesInRange);
					}
				}
				foreach (UsableMachine item4 in item2.GetUsableMachinesWithTagInRange("unaffected_by_area"))
				{
					string key2 = ((ScriptComponentBehavior)item4).GameEntity.Tags[0];
					foreach (KeyValuePair<string, List<UsableMachine>> usablePoint2 in _usablePoints)
					{
						if (usablePoint2.Value.Contains(item4))
						{
							usablePoint2.Value.Remove(item4);
						}
					}
					if (_usablePoints.ContainsKey(key2))
					{
						_usablePoints[key2].Add(item4);
						continue;
					}
					_usablePoints.Add(key2, new List<UsableMachine>());
					_usablePoints[key2].Add(item4);
				}
			}
		}
		DisableUnavailableWaypoints();
		RemoveDeactivatedUsablePlacesFromList();
		Debug.Print("****************** End Spawn Point Info ******************", 0, (DebugColor)12, 32768uL);
	}

	[Conditional("DEBUG")]
	public void DetectMissingEntities()
	{
		if (CampaignMission.Current.Location == null || Utilities.CommandLineArgumentExists("CampaignGameplayTest"))
		{
			return;
		}
		IEnumerable<LocationCharacter> characterList = CampaignMission.Current.Location.GetCharacterList();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (LocationCharacter item in characterList)
		{
			if (item.SpecialTargetTag != null && !item.IsHidden)
			{
				if (dictionary.ContainsKey(item.SpecialTargetTag))
				{
					dictionary[item.SpecialTargetTag]++;
				}
				else
				{
					dictionary.Add(item.SpecialTargetTag, 1);
				}
			}
		}
		foreach (KeyValuePair<string, int> item2 in dictionary)
		{
			string key = item2.Key;
			int value = item2.Value;
			int num = 0;
			if (_usablePoints.ContainsKey(key))
			{
				num += _usablePoints[key].Count;
				foreach (UsableMachine item3 in _usablePoints[key])
				{
					num += GetPointCountOfUsableMachine(item3, checkForUnusedOnes: false);
				}
			}
			if (_pairedUsablePoints.ContainsKey(key))
			{
				num += _pairedUsablePoints[key].Count;
				foreach (UsableMachine item4 in _pairedUsablePoints[key])
				{
					num += GetPointCountOfUsableMachine(item4, checkForUnusedOnes: false);
				}
			}
			if (num < value)
			{
				_ = "Trying to spawn " + value + " npc with \"" + key + "\" but there are " + num + " suitable spawn points in scene " + ((MissionBehavior)this).Mission.SceneName;
				if (TestCommonBase.BaseInstance != null)
				{
					bool isTestEnabled = TestCommonBase.BaseInstance.IsTestEnabled;
				}
			}
		}
	}

	public void RemoveDeactivatedUsablePlacesFromList()
	{
		Dictionary<string, List<UsableMachine>> dictionary = new Dictionary<string, List<UsableMachine>>();
		foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
		{
			foreach (UsableMachine item in usablePoint.Value)
			{
				if (item.IsDeactivated)
				{
					if (dictionary.ContainsKey(usablePoint.Key))
					{
						dictionary[usablePoint.Key].Add(item);
						continue;
					}
					dictionary.Add(usablePoint.Key, new List<UsableMachine>());
					dictionary[usablePoint.Key].Add(item);
				}
			}
		}
		foreach (KeyValuePair<string, List<UsableMachine>> item2 in dictionary)
		{
			foreach (UsableMachine item3 in item2.Value)
			{
				_usablePoints[item2.Key].Remove(item3);
			}
		}
	}

	private Dictionary<string, int> FindUnusedUsablePointCount()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
		{
			int num = 0;
			foreach (UsableMachine item in usablePoint.Value)
			{
				num += GetPointCountOfUsableMachine(item, checkForUnusedOnes: true);
			}
			if (num > 0)
			{
				dictionary.Add(usablePoint.Key, num);
			}
		}
		foreach (KeyValuePair<string, List<UsableMachine>> pairedUsablePoint in _pairedUsablePoints)
		{
			int num2 = 0;
			foreach (UsableMachine item2 in pairedUsablePoint.Value)
			{
				num2 += GetPointCountOfUsableMachine(item2, checkForUnusedOnes: true);
			}
			if (num2 > 0)
			{
				if (!dictionary.ContainsKey(pairedUsablePoint.Key))
				{
					dictionary.Add(pairedUsablePoint.Key, num2);
				}
				else
				{
					dictionary[pairedUsablePoint.Key] += num2;
				}
			}
		}
		return dictionary;
	}

	private CharacterObject GetPlayerCharacter()
	{
		CharacterObject val = CharacterObject.PlayerCharacter;
		if (val == null)
		{
			val = Game.Current.ObjectManager.GetObject<CharacterObject>("main_hero_for_perf");
		}
		return val;
	}

	public void SpawnPlayer(bool civilianEquipment = false, bool noHorses = false, bool noWeapon = false, bool wieldInitialWeapons = false, bool hasTorch = false, bool isStealth = false, string spawnTag = "")
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected O, but got Unknown
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Invalid comparison between Unknown and I4
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Expected O, but got Unknown
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Invalid comparison between Unknown and I4
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Campaign.Current.GameMode != 1)
		{
			civilianEquipment = false;
		}
		MatrixFrame val = MatrixFrame.Identity;
		GameEntity val2 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_special_000");
		if ((NativeObject)(object)val2 != (NativeObject)null)
		{
			val = val2.GetGlobalFrame();
			((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
		}
		bool flag = (int)Campaign.Current.GameMode == 1 && PlayerEncounter.IsActive && (Settlement.CurrentSettlement.IsTown || Settlement.CurrentSettlement.IsCastle) && !Campaign.Current.IsNight && CampaignMission.Current.Location.StringId == "center" && !PlayerEncounter.LocationEncounter.IsInsideOfASettlement;
		bool flag2 = false;
		LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
		TownEncounter val3 = (TownEncounter)(object)((locationEncounter is TownEncounter) ? locationEncounter : null);
		if (val3 != null)
		{
			flag2 = val3.IsAmbush;
		}
		bool flag3 = false;
		if (_playerSpecialSpawnTag != null)
		{
			GameEntity val4 = null;
			UsableMachine val5 = GetAllUsablePointsWithTag(_playerSpecialSpawnTag).FirstOrDefault();
			if (val5 != null)
			{
				StandingPoint val6 = val5.StandingPoints.FirstOrDefault();
				val4 = ((val6 != null) ? ((ScriptComponentBehavior)val6).GameEntity : null);
			}
			if ((NativeObject)(object)val4 == (NativeObject)null)
			{
				val4 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag(_playerSpecialSpawnTag);
			}
			if ((NativeObject)(object)val4 != (NativeObject)null)
			{
				val = val4.GetGlobalFrame();
				((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
		}
		else if (CampaignMission.Current.Location == null)
		{
			noHorses = true;
			GameEntity val7 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sika_special_000");
			if ((NativeObject)(object)val7 != (NativeObject)null)
			{
				val = val7.GetGlobalFrame();
				((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
			else
			{
				val.origin.x = (val.origin.y = 550f);
			}
		}
		else if (CampaignMission.Current.Location.StringId == "arena")
		{
			GameEntity val8 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("sp_player_near_arena_master");
			if ((NativeObject)(object)val8 != (NativeObject)null)
			{
				val = val8.GetGlobalFrame();
				((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
		}
		else if (_previousLocation != null)
		{
			val = GetSpawnFrameOfPassage(_previousLocation);
			((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			noHorses = true;
			flag3 = true;
		}
		else if (flag && !flag2)
		{
			GameEntity val9 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag(isStealth ? "sp_player_stealth" : "spawnpoint_player_outside");
			if ((NativeObject)(object)val9 != (NativeObject)null)
			{
				val = val9.GetGlobalFrame();
				((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
		}
		else if (!flag2)
		{
			GameEntity val10 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("spawnpoint_player");
			if ((NativeObject)(object)val10 != (NativeObject)null)
			{
				val = val10.GetGlobalFrame();
				((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
		}
		else
		{
			GameEntity val11 = ((MissionBehavior)this).Mission.Scene.FindEntityWithTag("ambush_spot");
			if ((NativeObject)(object)val11 != (NativeObject)null)
			{
				val = val11.GetGlobalFrame();
				((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
		}
		if (PlayerEncounter.LocationEncounter is TownEncounter)
		{
			PlayerEncounter.LocationEncounter.IsInsideOfASettlement = true;
		}
		CharacterObject playerCharacter = GetPlayerCharacter();
		AgentBuildData val12 = new AgentBuildData((BasicCharacterObject)(object)playerCharacter).Team(((MissionBehavior)this).Mission.PlayerTeam).InitialPosition(ref val.origin);
		Vec2 val13 = ((Vec3)(ref val.rotation.f)).AsVec2;
		val13 = ((Vec2)(ref val13)).Normalized();
		AgentBuildData obj = val12.InitialDirection(ref val13).CivilianEquipment(civilianEquipment).NoHorses(true)
			.NoWeapons(false)
			.ClothingColor1(((MissionBehavior)this).Mission.PlayerTeam.Color)
			.ClothingColor2(((MissionBehavior)this).Mission.PlayerTeam.Color2)
			.TroopOrigin((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, GetPlayerCharacter(), -1, default(UniqueTroopDescriptor), false));
		EquipmentElement val14 = ((BasicCharacterObject)playerCharacter).Equipment[(EquipmentIndex)10];
		AgentBuildData val15 = obj.MountKey(MountCreationKey.GetRandomMountKeyString(((EquipmentElement)(ref val14)).Item, ((BasicCharacterObject)playerCharacter).GetMountKeySeed())).Controller((ControllerType)2);
		Hero heroObject = playerCharacter.HeroObject;
		if (((heroObject != null) ? heroObject.ClanBanner : null) != null)
		{
			val15.Banner(playerCharacter.HeroObject.ClanBanner);
		}
		if ((int)Campaign.Current.GameMode != 1)
		{
			val15.TroopOrigin((IAgentOriginBase)new SimpleAgentOrigin((BasicCharacterObject)(object)CharacterObject.PlayerCharacter, -1, (Banner)null, default(UniqueTroopDescriptor)));
		}
		if (isStealth)
		{
			val15.Equipment(GetStealthEquipmentForPlayer());
		}
		else if (Campaign.Current.IsMainHeroDisguised)
		{
			Equipment defaultEquipment = MBObjectManager.Instance.GetObject<MBEquipmentRoster>("npc_disguised_hero_equipment_template").DefaultEquipment;
			Equipment firstCivilianEquipment = CharacterObject.PlayerCharacter.FirstCivilianEquipment;
			for (EquipmentIndex val16 = (EquipmentIndex)0; (int)val16 < 5; val16 = (EquipmentIndex)(val16 + 1))
			{
				val14 = firstCivilianEquipment[val16];
				ItemObject item = ((EquipmentElement)(ref val14)).Item;
				defaultEquipment.AddEquipmentToSlotWithoutAgent(val16, new EquipmentElement(item, (ItemModifier)null, (ItemObject)null, false));
			}
			val15.Equipment(defaultEquipment);
		}
		Agent val17 = ((MissionBehavior)this).Mission.SpawnAgent(val15, false, 0);
		hasTorch = false;
		if (hasTorch)
		{
			ItemObject val18 = Game.Current.ObjectManager.GetObject<ItemObject>("torch");
			ItemModifier val19 = null;
			IAgentOriginBase origin = val17.Origin;
			MissionWeapon val20 = default(MissionWeapon);
			((MissionWeapon)(ref val20))._002Ector(val18, val19, (origin != null) ? origin.Banner : null);
			val17.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val20);
		}
		if (wieldInitialWeapons || hasTorch)
		{
			val17.WieldInitialWeapons((WeaponWieldActionType)2);
		}
		if (flag3)
		{
			((MissionBehavior)this).Mission.MakeSound(MiscSoundContainer.SoundCodeMovementFoleyDoorClose, val.origin, true, false, -1, -1);
		}
		hasTorch = false;
		for (int i = 0; i < 3; i++)
		{
			Agent.Main.AgentVisuals.GetSkeleton().TickAnimations(0.1f, Agent.Main.AgentVisuals.GetGlobalFrame(), true);
		}
		val17.UseGameObject((UsableMissionObject)(object)((UsableMachine)val2.Parent.GetFirstScriptOfType<Chair>()).StandingPoints.First(), -1);
	}

	public Agent SpawnAgents(CharacterObject characterObject, Team team, Vec3 vec3, Vec2 vec2, bool civilianEquipment = false, bool noHorses = false, bool noWeapon = false, bool wieldInitialWeapons = false, bool hasTorch = false, bool isStealth = false, string spawnTag = "")
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		AgentBuildData val = new AgentBuildData((BasicCharacterObject)(object)characterObject).Team(team).InitialPosition(ref vec3);
		Vec2 val2 = vec2;
		val2 = ((Vec2)(ref val2)).Normalized();
		AgentBuildData obj = val.InitialDirection(ref val2).CivilianEquipment(civilianEquipment).NoHorses(noHorses)
			.NoWeapons(noWeapon)
			.ClothingColor1(((MissionBehavior)this).Mission.PlayerTeam.Color)
			.ClothingColor2(((MissionBehavior)this).Mission.PlayerTeam.Color2)
			.TroopOrigin((IAgentOriginBase)new PartyAgentOrigin(PartyBase.MainParty, GetPlayerCharacter(), -1, default(UniqueTroopDescriptor), false));
		EquipmentElement val3 = ((BasicCharacterObject)characterObject).Equipment[(EquipmentIndex)10];
		AgentBuildData val4 = obj.MountKey(MountCreationKey.GetRandomMountKeyString(((EquipmentElement)(ref val3)).Item, ((BasicCharacterObject)characterObject).GetMountKeySeed())).Controller((ControllerType)1);
		Hero heroObject = characterObject.HeroObject;
		if (((heroObject != null) ? heroObject.ClanBanner : null) != null)
		{
			val4.Banner(characterObject.HeroObject.ClanBanner);
		}
		if ((int)Campaign.Current.GameMode != 1)
		{
			val4.TroopOrigin((IAgentOriginBase)new SimpleAgentOrigin((BasicCharacterObject)(object)characterObject, -1, (Banner)null, default(UniqueTroopDescriptor)));
		}
		if (isStealth)
		{
			val4.Equipment(GetStealthEquipmentForPlayer());
		}
		else if (Campaign.Current.IsMainHeroDisguised)
		{
			Equipment defaultEquipment = MBObjectManager.Instance.GetObject<MBEquipmentRoster>("npc_disguised_hero_equipment_template").DefaultEquipment;
			Equipment firstCivilianEquipment = characterObject.FirstCivilianEquipment;
			for (EquipmentIndex val5 = (EquipmentIndex)0; (int)val5 < 5; val5 = (EquipmentIndex)(val5 + 1))
			{
				val3 = firstCivilianEquipment[val5];
				ItemObject item = ((EquipmentElement)(ref val3)).Item;
				defaultEquipment.AddEquipmentToSlotWithoutAgent(val5, new EquipmentElement(item, (ItemModifier)null, (ItemObject)null, false));
			}
			val4.Equipment(defaultEquipment);
		}
		Agent val6 = ((MissionBehavior)this).Mission.SpawnAgent(val4, false, 0);
		hasTorch = false;
		if (hasTorch)
		{
			ItemObject val7 = Game.Current.ObjectManager.GetObject<ItemObject>("torch");
			ItemModifier val8 = null;
			IAgentOriginBase origin = val6.Origin;
			MissionWeapon val9 = default(MissionWeapon);
			((MissionWeapon)(ref val9))._002Ector(val7, val8, (origin != null) ? origin.Banner : null);
			val6.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val9);
		}
		if (wieldInitialWeapons || hasTorch)
		{
			val6.WieldInitialWeapons((WeaponWieldActionType)2);
		}
		val6.SetTeam(team, true);
		val6.AddComponent((AgentComponent)new HumanAIComponent(val6));
		return val6;
	}

	private Equipment GetStealthEquipmentForPlayer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Equipment val = new Equipment();
		val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)6, new EquipmentElement(Game.Current.ObjectManager.GetObject<ItemObject>("ragged_robes"), (ItemModifier)null, (ItemObject)null, false));
		val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)5, new EquipmentElement(Game.Current.ObjectManager.GetObject<ItemObject>("pilgrim_hood"), (ItemModifier)null, (ItemObject)null, false));
		val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)7, new EquipmentElement(Game.Current.ObjectManager.GetObject<ItemObject>("ragged_boots"), (ItemModifier)null, (ItemObject)null, false));
		val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)8, new EquipmentElement(Game.Current.ObjectManager.GetObject<ItemObject>("ragged_armwraps"), (ItemModifier)null, (ItemObject)null, false));
		for (int i = 0; i < 5; i++)
		{
			EquipmentElement equipmentFromSlot = ((BasicCharacterObject)CharacterObject.PlayerCharacter).Equipment.GetEquipmentFromSlot((EquipmentIndex)i);
			if (((EquipmentElement)(ref equipmentFromSlot)).Item != null)
			{
				val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)i, new EquipmentElement(((EquipmentElement)(ref equipmentFromSlot)).Item, (ItemModifier)null, (ItemObject)null, false));
			}
			else if (i >= 0 && i <= 3)
			{
				val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)i, new EquipmentElement(Game.Current.ObjectManager.GetObject<ItemObject>("throwing_stone"), (ItemModifier)null, (ItemObject)null, false));
			}
		}
		return val;
	}

	private MatrixFrame GetSpawnFrameOfPassage(Location location)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		MatrixFrame result = MatrixFrame.Identity;
		UsableMachine val = TownPassageProps.FirstOrDefault((UsableMachine x) => ((Passage)x).ToLocation == location) ?? _disabledPassages.FirstOrDefault((UsableMachine x) => ((Passage)x).ToLocation == location);
		if (val != null)
		{
			MatrixFrame globalFrame = ((ScriptComponentBehavior)val.PilotStandingPoint).GameEntity.GetGlobalFrame();
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			globalFrame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(globalFrame.origin, (BodyFlags)6402441);
			((Mat3)(ref globalFrame.rotation)).RotateAboutUp((float)Math.PI);
			result = globalFrame;
		}
		return result;
	}

	public void DisableUnavailableWaypoints()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		bool isNight = Campaign.Current.IsNight;
		string text = "";
		int num = 0;
		foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
		{
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < usablePoint.Value.Count; i++)
			{
				UsableMachine val = usablePoint.Value[i];
				Mission current2 = Mission.Current;
				Vec3 globalPosition = ((ScriptComponentBehavior)val).GameEntity.GlobalPosition;
				if (!current2.IsPositionInsideBoundaries(((Vec3)(ref globalPosition)).AsVec2))
				{
					foreach (StandingPoint standingPoint in val.StandingPoints)
					{
						((UsableMissionObject)standingPoint).IsDeactivated = true;
						num++;
					}
				}
				if (val is Chair)
				{
					foreach (StandingPoint standingPoint2 in val.StandingPoints)
					{
						Vec3 origin = ((ScriptComponentBehavior)standingPoint2).GameEntity.GetGlobalFrame().origin;
						PathFaceRecord nullFaceRecord = PathFaceRecord.NullFaceRecord;
						((MissionBehavior)this).Mission.Scene.GetNavMeshFaceIndex(ref nullFaceRecord, origin, true);
						if (!((PathFaceRecord)(ref nullFaceRecord)).IsValid() || (_disabledFaceId != -1 && nullFaceRecord.FaceGroupIndex == _disabledFaceId))
						{
							((UsableMissionObject)standingPoint2).IsDeactivated = true;
							num2++;
						}
					}
				}
				else if (val is Passage)
				{
					Passage val2 = (Passage)(object)((val is Passage) ? val : null);
					if (val2.ToLocation != null && val2.ToLocation.CanPlayerSee())
					{
						continue;
					}
					foreach (StandingPoint standingPoint3 in ((UsableMachine)val2).StandingPoints)
					{
						((UsableMissionObject)standingPoint3).IsDeactivated = true;
					}
					((UsableMachine)val2).Disable();
					_disabledPassages.Add(val);
					Location toLocation = val2.ToLocation;
					usablePoint.Value.RemoveAt(i);
					i--;
					num3++;
				}
				else
				{
					if (!(val is UsablePlace))
					{
						continue;
					}
					foreach (StandingPoint standingPoint4 in val.StandingPoints)
					{
						Vec3 origin2 = ((ScriptComponentBehavior)standingPoint4).GameEntity.GetGlobalFrame().origin;
						PathFaceRecord nullFaceRecord2 = PathFaceRecord.NullFaceRecord;
						((MissionBehavior)this).Mission.Scene.GetNavMeshFaceIndex(ref nullFaceRecord2, origin2, true);
						if (!((PathFaceRecord)(ref nullFaceRecord2)).IsValid() || (_disabledFaceId != -1 && nullFaceRecord2.FaceGroupIndex == _disabledFaceId) || (isNight && ((ScriptComponentBehavior)val).GameEntity.HasTag("disable_at_night")) || (!isNight && ((ScriptComponentBehavior)val).GameEntity.HasTag("enable_at_night")))
						{
							((UsableMissionObject)standingPoint4).IsDeactivated = true;
							num4++;
						}
					}
				}
			}
			if (num4 + num2 + num3 > 0)
			{
				text = text + "_____________________________________________\n\"" + usablePoint.Key + "\" :\n";
				if (num4 > 0)
				{
					text = text + "Disabled standing point : " + num4 + "\n";
				}
				if (num2 > 0)
				{
					text = text + "Disabled chair use point : " + num2 + "\n";
				}
				if (num3 > 0)
				{
					text = text + "Disabled passage info : " + num3 + "\n";
				}
			}
		}
		Debug.Print(text, 0, (DebugColor)12, 32768uL);
	}

	public void SpawnLocationCharacters(string overridenTagValue = null, bool hasTorch = false)
	{
		Dictionary<string, int> dictionary = FindUnusedUsablePointCount();
		IEnumerable<LocationCharacter> characterList = CampaignMission.Current.Location.GetCharacterList();
		((CampaignEventReceiver)CampaignEventDispatcher.Instance).LocationCharactersAreReadyToSpawn(dictionary);
		foreach (LocationCharacter item in characterList)
		{
			if (!IsAlreadySpawned(item.AgentOrigin) && !item.IsHidden)
			{
				if (!string.IsNullOrEmpty(overridenTagValue))
				{
					item.SpecialTargetTag = overridenTagValue;
				}
				hasTorch = false;
				SetAgentExcludeFaceGroupIdAux(SpawnLocationCharacter(item, hasTorch), _disabledFaceId);
			}
		}
		foreach (Agent agent in ((MissionBehavior)this).Mission.Agents)
		{
			SimulateAgent(agent);
		}
		((CampaignEventReceiver)CampaignEventDispatcher.Instance).LocationCharactersSimulated();
	}

	private bool IsAlreadySpawned(IAgentOriginBase agentOrigin)
	{
		return Mission.Current != null && Mission.Current.Agents.Any((Agent x) => x.Origin == agentOrigin);
	}

	public Agent SpawnLocationCharacter(LocationCharacter locationCharacter, bool hasTorch = false)
	{
		hasTorch = false;
		Agent val = SpawnWanderingAgent(locationCharacter);
		if (locationCharacter.IsVisualTracked)
		{
			VisualTrackerMissionBehavior missionBehavior = Mission.Current.GetMissionBehavior<VisualTrackerMissionBehavior>();
			if (missionBehavior != null)
			{
				missionBehavior.RegisterLocalOnlyObject((ITrackableBase)(object)val);
			}
		}
		return val;
	}

	public void SimulateAgent(Agent agent)
	{
		if (!agent.IsHuman)
		{
			return;
		}
		AgentNavigator agentNavigator = agent.GetComponent<CampaignAgentComponent>().AgentNavigator;
		int num = MBRandom.RandomInt(35, 50);
		agent.PreloadForRendering();
		for (int i = 0; i < num; i++)
		{
			if (agentNavigator != null)
			{
				agentNavigator.Tick(0.1f, true);
			}
			if (agent.IsUsingGameObject)
			{
				agent.CurrentlyUsedGameObject.SimulateTick(0.1f);
			}
		}
	}

	public void SpawnThugs(bool hasTorch = false)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<LocationCharacter> characterList = CampaignMission.Current.Location.GetCharacterList();
		List<MatrixFrame> list = (from x in ((MissionBehavior)this).Mission.Scene.FindEntitiesWithTag("spawnpoint_thug")
			select x.GetGlobalFrame()).ToList();
		int num = 0;
		foreach (LocationCharacter item in characterList)
		{
			if ((int)item.CharacterRelation == 2)
			{
				SetAgentExcludeFaceGroupIdAux(SpawnWanderingAgent(item, list[num % list.Count], hasTorch: false), _disabledFaceId);
				num++;
			}
		}
	}

	private void GetFrameForFollowingAgent(Agent followedAgent, out MatrixFrame frame)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		frame = followedAgent.Frame;
		ref Vec3 origin = ref frame.origin;
		origin += -(frame.rotation.f * 1.5f);
	}

	private void SpawnCharactersAccompanyingPlayer(bool hasTorch, bool noHorse)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = PlayerEncounter.LocationEncounter.CharactersAccompanyingPlayer.Any((AccompanyingCharacter c) => c.IsFollowingPlayerAtMissionStart);
		foreach (AccompanyingCharacter item in PlayerEncounter.LocationEncounter.CharactersAccompanyingPlayer)
		{
			bool flag2 = ((BasicCharacterObject)item.LocationCharacter.Character).IsHero && item.LocationCharacter.Character.HeroObject.IsWounded;
			if ((!_currentLocation.GetCharacterList().Contains(item.LocationCharacter) && flag2) || !item.CanEnterLocation(_currentLocation))
			{
				continue;
			}
			_currentLocation.AddCharacter(item.LocationCharacter);
			if (item.IsFollowingPlayerAtMissionStart || (!flag && num == 0))
			{
				WorldFrame worldFrame = ((MissionBehavior)this).Mission.MainAgent.GetWorldFrame();
				ref WorldPosition origin = ref worldFrame.Origin;
				Vec2 asVec = ((WorldPosition)(ref worldFrame.Origin)).AsVec2;
				Vec3 val = worldFrame.Rotation.f * 1f + worldFrame.Rotation.s * (float)(num % 2 * 2 - 1) * (1f + (float)(num >> 1)) * 1f;
				((WorldPosition)(ref origin)).SetVec2(asVec + ((Vec3)(ref val)).AsVec2);
				hasTorch = false;
				SpawnWanderingAgent(item.LocationCharacter, ((WorldFrame)(ref worldFrame)).ToGroundMatrixFrame(), hasTorch, noHorse).SetTeam(((MissionBehavior)this).Mission.PlayerTeam, true);
				num++;
			}
			else
			{
				hasTorch = false;
				SpawnWanderingAgent(item.LocationCharacter).SetTeam(((MissionBehavior)this).Mission.PlayerTeam, true);
			}
			foreach (Agent agent in ((MissionBehavior)this).Mission.Agents)
			{
				LocationCharacter locationCharacter = CampaignMission.Current.Location.GetLocationCharacter(agent.Origin);
				AccompanyingCharacter accompanyingCharacter = PlayerEncounter.LocationEncounter.GetAccompanyingCharacter(locationCharacter);
				if (agent.GetComponent<CampaignAgentComponent>().AgentNavigator != null && accompanyingCharacter != null)
				{
					DailyBehaviorGroup behaviorGroup = agent.GetComponent<CampaignAgentComponent>().AgentNavigator.GetBehaviorGroup<DailyBehaviorGroup>();
					if (item.IsFollowingPlayerAtMissionStart)
					{
						(((AgentBehaviorGroup)behaviorGroup).GetBehavior<FollowAgentBehavior>() ?? ((AgentBehaviorGroup)behaviorGroup).AddBehavior<FollowAgentBehavior>()).SetTargetAgent(Agent.Main);
						((AgentBehaviorGroup)behaviorGroup).SetScriptedBehavior<FollowAgentBehavior>();
					}
					else
					{
						((AgentBehaviorGroup)behaviorGroup).Behaviors.Clear();
					}
				}
			}
		}
	}

	public void FadeoutExitingLocationCharacter(LocationCharacter locationCharacter)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and O
		foreach (Agent agent in Mission.Current.Agents)
		{
			if ((object)(CharacterObject)agent.Character == locationCharacter.Character)
			{
				agent.FadeOut(false, true);
				break;
			}
		}
	}

	public void SpawnEnteringLocationCharacter(LocationCharacter locationCharacter, Location fromLocation)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		if (fromLocation != null)
		{
			MissionWeapon val5 = default(MissionWeapon);
			foreach (UsableMachine townPassageProp in TownPassageProps)
			{
				Passage val = (Passage)(object)((townPassageProp is Passage) ? townPassageProp : null);
				if (val.ToLocation == fromLocation)
				{
					MatrixFrame globalFrame = ((ScriptComponentBehavior)((UsableMachine)val).PilotStandingPoint).GameEntity.GetGlobalFrame();
					((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					globalFrame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(globalFrame.origin, (BodyFlags)6402441);
					Vec3 f = globalFrame.rotation.f;
					((Vec3)(ref f)).Normalize();
					ref Vec3 origin = ref globalFrame.origin;
					origin -= 0.3f * f;
					((Mat3)(ref globalFrame.rotation)).RotateAboutUp((float)Math.PI);
					Agent val2 = SpawnWanderingAgent(locationCharacter, globalFrame, hasTorch: false);
					SetAgentExcludeFaceGroupIdAux(val2, _disabledFaceId);
					if (!CampaignMission.Current.Location.IsIndoor && Campaign.Current.IsNight)
					{
						ItemObject val3 = Game.Current.ObjectManager.GetObject<ItemObject>("torch");
						ItemModifier val4 = null;
						IAgentOriginBase origin2 = val2.Origin;
						((MissionWeapon)(ref val5))._002Ector(val3, val4, (origin2 != null) ? origin2.Banner : null);
						val2.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val5);
						val2.TryToWieldWeaponInSlot((EquipmentIndex)4, (WeaponWieldActionType)1, true);
					}
					((MissionBehavior)this).Mission.MakeSound(MiscSoundContainer.SoundCodeMovementFoleyDoorClose, globalFrame.origin, true, false, -1, -1);
					val2.FadeIn();
					break;
				}
			}
			return;
		}
		SpawnLocationCharacter(locationCharacter);
	}

	public Agent SpawnHiddenLocationCharacter(LocationCharacter locationCharacter, MatrixFrame spawnFrame)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Agent val = SpawnWanderingAgent(locationCharacter, spawnFrame, hasTorch: false);
		val.FadeIn();
		return val;
	}

	public void SpawnGuardsForSneakCaught()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		List<GameEntity> list = ((MissionBehavior)this).Mission.Scene.FindEntitiesWithTag("spawnpoint_npc_sneak").ToList();
		IEnumerable<LocationCharacter> characterList = CampaignMission.Current.Location.GetCharacterList();
		int num = 0;
		foreach (LocationCharacter item in characterList)
		{
			if ((int)item.Character.Occupation == 2)
			{
				MatrixFrame frame = list[num].GetFrame();
				Mission mission = ((MissionBehavior)this).Mission;
				AgentBuildData val = new AgentBuildData((BasicCharacterObject)(object)item.Character).TroopOrigin((IAgentOriginBase)new SimpleAgentOrigin((BasicCharacterObject)(object)item.Character, -1, (Banner)null, default(UniqueTroopDescriptor))).Team(((MissionBehavior)this).Mission.PlayerEnemyTeam).InitialPosition(ref frame.origin);
				Vec2 val2 = ((Vec3)(ref frame.rotation.f)).AsVec2;
				val2 = ((Vec2)(ref val2)).Normalized();
				mission.SpawnAgent(val.InitialDirection(ref val2), false, 0);
				num++;
				if (num >= list.Count)
				{
					break;
				}
			}
		}
	}

	public void SpawnGuards()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		List<GameEntity> list = ((MissionBehavior)this).Mission.Scene.FindEntitiesWithTag("sp_guard").ToList();
		int num = 0;
		foreach (LocationCharacter character in CampaignMission.Current.Location.GetCharacterList())
		{
			if ((int)character.Character.Occupation == 2 || (int)character.Character.Occupation == 24)
			{
				if (num >= list.Count)
				{
					break;
				}
				SetAgentExcludeFaceGroupIdAux(SpawnWanderingAgent(character, list[num].GetGlobalFrame(), Campaign.Current.IsNight), _disabledFaceId);
				num++;
			}
		}
	}

	private static void SimulateAnimalAnimations(Agent agent)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		int num = 10 + MBRandom.RandomInt(90);
		for (int i = 0; i < num; i++)
		{
			agent.TickActionChannels(0.1f);
			Vec3 val = agent.ComputeAnimationDisplacement(0.1f);
			if (((Vec3)(ref val)).LengthSquared > 0f)
			{
				agent.TeleportToPosition(agent.Position + val);
			}
			agent.AgentVisuals.GetSkeleton().TickAnimations(0.1f, agent.AgentVisuals.GetGlobalFrame(), true);
		}
	}

	public static void SpawnSheeps()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_sheep"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("sheep"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static void SpawnCows()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_cow"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("cow"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static void SpawnGeese()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_goose"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("goose"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static void SpawnChicken()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_chicken"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("chicken"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static void SpawnHogs()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_hog"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("hog"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static void SpawnCats()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_cat"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("cat"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static void SpawnDogs()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		ItemRosterElement val = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_dog").ToList())
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			((ItemRosterElement)(ref val))._002Ector(Game.Current.ObjectManager.GetObject<ItemObject>("dog"), 0, (ItemModifier)null);
			((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			Mission current2 = Mission.Current;
			ItemRosterElement val2 = val;
			ItemRosterElement val3 = default(ItemRosterElement);
			Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
			Agent val4 = current2.SpawnMonster(val2, val3, ref globalFrame.origin, ref asVec, -1);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceId);
			SetAgentExcludeFaceGroupIdAux(val4, _disabledFaceIdForAnimals);
			AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val4);
			SimulateAnimalAnimations(val4);
		}
	}

	public static List<Agent> SpawnHorses()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		List<Agent> list = new List<Agent>();
		ItemRosterElement val2 = default(ItemRosterElement);
		foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("sp_horse"))
		{
			MatrixFrame globalFrame = item.GetGlobalFrame();
			string text = item.Tags[1];
			ItemObject val = MBObjectManager.Instance.GetObject<ItemObject>(text);
			((ItemRosterElement)(ref val2))._002Ector(val, 1, (ItemModifier)null);
			ItemRosterElement val3 = default(ItemRosterElement);
			if (val.HasHorseComponent)
			{
				((Mat3)(ref globalFrame.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				Mission current2 = Mission.Current;
				ItemRosterElement val4 = val2;
				ItemRosterElement val5 = val3;
				Vec2 asVec = ((Vec3)(ref globalFrame.rotation.f)).AsVec2;
				Agent val6 = current2.SpawnMonster(val4, val5, ref globalFrame.origin, ref asVec, -1);
				AnimalSpawnSettings.CheckAndSetAnimalAgentFlags(item, val6);
				SimulateAnimalAnimations(val6);
				list.Add(val6);
			}
		}
		return list;
	}

	public IEnumerable<string> GetAllSpawnTags()
	{
		return _usablePoints.Keys.ToList().Concat(_pairedUsablePoints.Keys.ToList());
	}

	public List<UsableMachine> GetAllUsablePointsWithTag(string tag)
	{
		List<UsableMachine> list = new List<UsableMachine>();
		List<UsableMachine> value = new List<UsableMachine>();
		if (_usablePoints.TryGetValue(tag, out value))
		{
			list.AddRange(value);
		}
		List<UsableMachine> value2 = new List<UsableMachine>();
		if (_pairedUsablePoints.TryGetValue(tag, out value2))
		{
			list.AddRange(value2);
		}
		return list;
	}

	public Agent SpawnWanderingAgent(LocationCharacter locationCharacter)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		MatrixFrame val = MatrixFrame.Identity;
		if (locationCharacter.SpecialTargetTag != null)
		{
			List<UsableMachine> allUsablePointsWithTag = GetAllUsablePointsWithTag(locationCharacter.SpecialTargetTag);
			if (allUsablePointsWithTag.Count > 0)
			{
				foreach (UsableMachine item in allUsablePointsWithTag)
				{
					if (GetSpawnFrameFromUsableMachine(item, out var frame))
					{
						val = frame;
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			List<UsableMachine> allUsablePointsWithTag2 = GetAllUsablePointsWithTag("npc_common_limited");
			if (allUsablePointsWithTag2.Count > 0)
			{
				foreach (UsableMachine item2 in allUsablePointsWithTag2)
				{
					if (GetSpawnFrameFromUsableMachine(item2, out var frame2))
					{
						val = frame2;
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			List<UsableMachine> allUsablePointsWithTag3 = GetAllUsablePointsWithTag("npc_common");
			if (allUsablePointsWithTag3.Count > 0)
			{
				foreach (UsableMachine item3 in allUsablePointsWithTag3)
				{
					if (GetSpawnFrameFromUsableMachine(item3, out var frame3))
					{
						val = frame3;
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag && _usablePoints.Count > 0)
		{
			foreach (KeyValuePair<string, List<UsableMachine>> item4 in _usablePoints.Where(delegate(KeyValuePair<string, List<UsableMachine>> x)
			{
				KeyValuePair<string, List<UsableMachine>> keyValuePair = x;
				return keyValuePair.Value.Count > 0;
			}))
			{
				foreach (UsableMachine item5 in item4.Value)
				{
					if (GetSpawnFrameFromUsableMachine(item5, out var frame4))
					{
						val = frame4;
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag && _pairedUsablePoints.Count > 0)
		{
			foreach (KeyValuePair<string, List<UsableMachine>> item6 in _pairedUsablePoints.Where(delegate(KeyValuePair<string, List<UsableMachine>> x)
			{
				KeyValuePair<string, List<UsableMachine>> keyValuePair = x;
				return keyValuePair.Value.Count > 0;
			}))
			{
				foreach (UsableMachine item7 in item6.Value)
				{
					if (GetSpawnFrameFromUsableMachine(item7, out var frame5))
					{
						val = frame5;
						flag = true;
						break;
					}
				}
			}
		}
		val.rotation.f.z = 0f;
		((Vec3)(ref val.rotation.f)).Normalize();
		val.rotation.u = Vec3.Up;
		val.rotation.s = Vec3.CrossProduct(val.rotation.f, val.rotation.u);
		((Mat3)(ref val.rotation)).OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
		return SpawnWanderingAgent(locationCharacter, val, hasTorch: true);
	}

	private bool GetSpawnFrameFromUsableMachine(UsableMachine usableMachine, out MatrixFrame frame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		frame = MatrixFrame.Identity;
		StandingPoint randomElementWithPredicate = Extensions.GetRandomElementWithPredicate<StandingPoint>((IReadOnlyList<StandingPoint>)usableMachine.StandingPoints, (Func<StandingPoint, bool>)((StandingPoint x) => !((UsableMissionObject)x).IsDeactivated && !((MissionObject)x).IsDisabled));
		if (randomElementWithPredicate != null)
		{
			frame = ((ScriptComponentBehavior)randomElementWithPredicate).GameEntity.GetGlobalFrame();
			return true;
		}
		return false;
	}

	private Agent SpawnWanderingAgent(LocationCharacter locationCharacter, MatrixFrame spawnPointFrame, bool hasTorch, bool noHorses = true)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		Team val = Team.Invalid;
		CharacterRelations characterRelation = locationCharacter.CharacterRelation;
		CharacterRelations val2 = characterRelation;
		switch ((int)val2)
		{
		case 0:
			val = Team.Invalid;
			break;
		case 1:
			val = ((MissionBehavior)this).Mission.PlayerAllyTeam;
			break;
		case 2:
			val = ((MissionBehavior)this).Mission.PlayerEnemyTeam;
			break;
		}
		spawnPointFrame.origin.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(spawnPointFrame.origin, (BodyFlags)6402441);
		(uint, uint) randomAgentSettlementColor = GetRandomAgentSettlementColor(locationCharacter.Character);
		AgentBuildData val3 = LocationCharacterMissionExtensions.GetAgentBuildData(locationCharacter).Team(val).InitialPosition(ref spawnPointFrame.origin);
		Vec2 val4 = ((Vec3)(ref spawnPointFrame.rotation.f)).AsVec2;
		val4 = ((Vec2)(ref val4)).Normalized();
		AgentBuildData val5 = val3.InitialDirection(ref val4).ClothingColor1(randomAgentSettlementColor.Item1).ClothingColor2(randomAgentSettlementColor.Item2)
			.CivilianEquipment(locationCharacter.UseCivilianEquipment)
			.NoHorses(noHorses);
		CharacterObject character = locationCharacter.Character;
		Banner val6;
		if (character == null)
		{
			val6 = null;
		}
		else
		{
			Hero heroObject = character.HeroObject;
			if (heroObject == null)
			{
				val6 = null;
			}
			else
			{
				Clan clan = heroObject.Clan;
				val6 = ((clan != null) ? clan.Banner : null);
			}
		}
		AgentBuildData val7 = val5.Banner(val6);
		Agent val8 = ((MissionBehavior)this).Mission.SpawnAgent(val7, false, 0);
		SetAgentExcludeFaceGroupIdAux(val8, _disabledFaceId);
		hasTorch = false;
		if (hasTorch)
		{
			ItemObject val9 = Game.Current.ObjectManager.GetObject<ItemObject>("torch");
			ItemModifier val10 = null;
			IAgentOriginBase origin = val8.Origin;
			MissionWeapon val11 = default(MissionWeapon);
			((MissionWeapon)(ref val11))._002Ector(val9, val10, (origin != null) ? origin.Banner : null);
			val8.EquipWeaponWithNewEntity((EquipmentIndex)4, ref val11);
			val8.TryToWieldWeaponInSlot((EquipmentIndex)4, (WeaponWieldActionType)1, true);
		}
		AnimationSystemData val12 = MonsterExtensions.FillAnimationSystemData(val7.AgentMonster, MBGlobals.GetActionSet(locationCharacter.ActionSetCode), ((BasicCharacterObject)locationCharacter.Character).GetStepSize(), false);
		val8.SetActionSet(ref val12);
		val8.GetComponent<CampaignAgentComponent>().CreateAgentNavigator(locationCharacter);
		return val8;
	}

	private static void SetAgentExcludeFaceGroupIdAux(Agent agent, int _disabledFaceId)
	{
		if (_disabledFaceId != -1)
		{
			agent.SetAgentExcludeStateForFaceGroupId(_disabledFaceId, true);
		}
	}

	public static uint GetRandomTournamentTeamColor(int teamIndex)
	{
		return _tournamentTeamColors[teamIndex % _tournamentTeamColors.Length];
	}

	public static (uint, uint) GetRandomAgentSettlementColor(CharacterObject character)
	{
		if (((BasicCharacterObject)character).IsHero)
		{
			if (character.HeroObject.Clan == CharacterObject.PlayerCharacter.HeroObject.Clan)
			{
				return (Clan.PlayerClan.Color, Clan.PlayerClan.Color2);
			}
			return ((MBObjectBase)((character.HeroObject.CurrentSettlement != null) ? character.HeroObject.CurrentSettlement.Culture : character.Culture)).StringId switch
			{
				"empire" => (_empireHeroClothColors[MBRandom.RandomInt(_empireHeroClothColors.Length)], _empireHeroClothColors[MBRandom.RandomInt(_empireHeroClothColors.Length)]), 
				"sturgia" => (_sturgiaHeroClothColors[MBRandom.RandomInt(_sturgiaHeroClothColors.Length)], _sturgiaHeroClothColors[MBRandom.RandomInt(_sturgiaHeroClothColors.Length)]), 
				"aserai" => (_aseraiHeroClothColors[MBRandom.RandomInt(_aseraiHeroClothColors.Length)], _aseraiHeroClothColors[MBRandom.RandomInt(_aseraiHeroClothColors.Length)]), 
				"vlandia" => (_vlandiaHeroClothColors[MBRandom.RandomInt(_vlandiaHeroClothColors.Length)], _vlandiaHeroClothColors[MBRandom.RandomInt(_vlandiaHeroClothColors.Length)]), 
				"battania" => (_battaniaHeroClothColors[MBRandom.RandomInt(_battaniaHeroClothColors.Length)], _battaniaHeroClothColors[MBRandom.RandomInt(_battaniaHeroClothColors.Length)]), 
				"khuzait" => (_khuzaitHeroClothColors[MBRandom.RandomInt(_khuzaitHeroClothColors.Length)], _khuzaitHeroClothColors[MBRandom.RandomInt(_khuzaitHeroClothColors.Length)]), 
				_ => (_empireHeroClothColors[MBRandom.RandomInt(_empireHeroClothColors.Length)], _empireHeroClothColors[MBRandom.RandomInt(_empireHeroClothColors.Length)]), 
			};
		}
		return (_villagerClothColors[MBRandom.RandomInt(_villagerClothColors.Length)], _villagerClothColors[MBRandom.RandomInt(_villagerClothColors.Length)]);
	}

	public UsableMachine FindUnusedPointWithTagForAgent(Agent agent, string tag)
	{
		if (MBRandom.RandomFloat < 0.7f)
		{
			return FindUnusedPointForAgent(agent, _pairedUsablePoints, tag) ?? FindUnusedPointForAgent(agent, _usablePoints, tag);
		}
		return FindUnusedPointForAgent(agent, _usablePoints, tag) ?? FindUnusedPointForAgent(agent, _pairedUsablePoints, tag);
	}

	private UsableMachine FindUnusedPointForAgent(Agent agent, Dictionary<string, List<UsableMachine>> usableMachinesList, string primaryTag)
	{
		if (usableMachinesList.TryGetValue(primaryTag, out var value) && value.Count > 0)
		{
			int num = MBRandom.RandomInt(0, value.Count);
			for (int i = 0; i < value.Count; i++)
			{
				UsableMachine val = value[(num + i) % value.Count];
				if (!((MissionObject)val).IsDisabled && !val.IsDestroyed && val.IsStandingPointAvailableForAgent(agent))
				{
					return val;
				}
			}
		}
		return null;
	}

	public List<UsableMachine> FindAllUnusedPoints(Agent agent, string primaryTag)
	{
		List<UsableMachine> list = new List<UsableMachine>();
		List<UsableMachine> list2 = new List<UsableMachine>();
		_usablePoints.TryGetValue(primaryTag, out var value);
		_pairedUsablePoints.TryGetValue(primaryTag, out var value2);
		value2 = value2?.Distinct().ToList();
		if (value != null && value.Count > 0)
		{
			list.AddRange(value);
		}
		if (value2 != null && value2.Count > 0)
		{
			list.AddRange(value2);
		}
		if (list.Count > 0)
		{
			Predicate<StandingPoint> predicate = (StandingPoint x) => x != null;
			foreach (UsableMachine item in list)
			{
				List<StandingPoint> standingPoints = item.StandingPoints;
				Predicate<StandingPoint> match;
				if ((match = predicate) == null)
				{
					match = (predicate = (StandingPoint sp) => (((UsableMissionObject)sp).IsInstantUse || (!((UsableMissionObject)sp).HasUser && !((UsableMissionObject)sp).HasAIMovingTo)) && !((UsableMissionObject)sp).IsDisabledForAgent(agent));
				}
				if (standingPoints.Exists(match))
				{
					list2.Add(item);
				}
			}
		}
		return list2;
	}

	public void RemovePropReference(List<GameEntity> props)
	{
		foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
		{
			foreach (GameEntity prop in props)
			{
				if (prop.HasTag(usablePoint.Key))
				{
					UsableMachine firstScriptOfType = prop.GetFirstScriptOfType<UsableMachine>();
					usablePoint.Value.Remove(firstScriptOfType);
				}
			}
		}
		foreach (KeyValuePair<string, List<UsableMachine>> pairedUsablePoint in _pairedUsablePoints)
		{
			foreach (GameEntity prop2 in props)
			{
				if (prop2.HasTag(pairedUsablePoint.Key))
				{
					UsableMachine firstScriptOfType2 = prop2.GetFirstScriptOfType<UsableMachine>();
					pairedUsablePoint.Value.Remove(firstScriptOfType2);
				}
			}
		}
	}

	public void AddPropReference(List<GameEntity> props)
	{
		foreach (KeyValuePair<string, List<UsableMachine>> usablePoint in _usablePoints)
		{
			foreach (GameEntity prop in props)
			{
				UsableMachine firstScriptOfType = prop.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType != null && prop.HasTag(usablePoint.Key))
				{
					usablePoint.Value.Add(firstScriptOfType);
				}
			}
		}
	}

	public void TeleportTargetAgentNearReferenceAgent(Agent referenceAgent, Agent teleportAgent, bool teleportFollowers, bool teleportOpposite)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		Vec3 position = referenceAgent.Position;
		Vec3 lookDirection = referenceAgent.LookDirection;
		Vec3 val = position + ((Vec3)(ref lookDirection)).NormalizedCopy() * 4f;
		Vec3 val2;
		if (teleportOpposite)
		{
			val2 = val;
			val2.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(val2, (BodyFlags)6402441);
		}
		else
		{
			val2 = Mission.Current.GetRandomPositionAroundPoint(referenceAgent.Position, 2f, 4f, true);
			val2.z = ((MissionBehavior)this).Mission.Scene.GetGroundHeightAtPosition(val2, (BodyFlags)6402441);
		}
		WorldFrame val3 = default(WorldFrame);
		((WorldFrame)(ref val3))._002Ector(referenceAgent.Frame.rotation, new WorldPosition(((MissionBehavior)this).Mission.Scene, referenceAgent.Frame.origin));
		Vec3 val4 = default(Vec3);
		((Vec3)(ref val4))._002Ector(((WorldPosition)(ref val3.Origin)).AsVec2 - ((Vec3)(ref val2)).AsVec2, 0f, -1f);
		teleportAgent.LookDirection = ((Vec3)(ref val4)).NormalizedCopy();
		teleportAgent.TeleportToPosition(val2);
		if (!teleportFollowers || (int)teleportAgent.Controller != 2)
		{
			return;
		}
		foreach (Agent agent in ((MissionBehavior)this).Mission.Agents)
		{
			LocationCharacter locationCharacter = CampaignMission.Current.Location.GetLocationCharacter(agent.Origin);
			AccompanyingCharacter accompanyingCharacter = PlayerEncounter.LocationEncounter.GetAccompanyingCharacter(locationCharacter);
			if (agent.GetComponent<CampaignAgentComponent>().AgentNavigator != null && accompanyingCharacter != null && accompanyingCharacter.IsFollowingPlayerAtMissionStart)
			{
				GetFrameForFollowingAgent(teleportAgent, out var frame);
				agent.TeleportToPosition(frame.origin);
			}
		}
	}

	public static int GetPointCountOfUsableMachine(UsableMachine usableMachine, bool checkForUnusedOnes)
	{
		int num = 0;
		List<AnimationPoint> list = new List<AnimationPoint>();
		foreach (StandingPoint standingPoint in usableMachine.StandingPoints)
		{
			AnimationPoint val = (AnimationPoint)(object)((standingPoint is AnimationPoint) ? standingPoint : null);
			if (val != null && val.IsActive && !((UsableMissionObject)standingPoint).IsDeactivated && !((MissionObject)standingPoint).IsDisabled && !((UsableMissionObject)standingPoint).IsInstantUse && (!checkForUnusedOnes || (!((UsableMissionObject)standingPoint).HasUser && !((UsableMissionObject)standingPoint).HasAIMovingTo)))
			{
				List<AnimationPoint> alternatives = val.GetAlternatives();
				if (!alternatives.Any())
				{
					num++;
				}
				else if (!list.Contains(val) && (!checkForUnusedOnes || !alternatives.Any((AnimationPoint x) => ((UsableMissionObject)x).HasUser && ((UsableMissionObject)x).HasAIMovingTo)))
				{
					list.AddRange(alternatives);
					num++;
				}
			}
		}
		return num;
	}
}
