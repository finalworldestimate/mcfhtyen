using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(PlayerEncounter))]
public class CustomGetBattleSceneForMapPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("GetBattleSceneForMapPatch")]
	public static bool GetBattleSceneForMapPatch_Prefix(MapPatchData mapPatch, ref string __result)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		Vec2 position2D = MobileParty.MainParty.Position2D;
		List<TerrainType> environmentTerrainTypes = Campaign.Current.MapSceneWrapper.GetEnvironmentTerrainTypes(position2D);
		List<SingleplayerBattleSceneData> list = new List<SingleplayerBattleSceneData>();
		foreach (TerrainType terrainType in environmentTerrainTypes)
		{
			List<SingleplayerBattleSceneData> collection = GameSceneDataManager.Instance.SingleplayerBattleScenes.Where((SingleplayerBattleSceneData x) => ((object)((SingleplayerBattleSceneData)(ref x)).Terrain/*cast due to constrained. prefix*/).Equals((object)terrainType)).ToList();
			List<SingleplayerBattleSceneData> collection2 = GameSceneDataManager.Instance.SingleplayerBattleScenes.Where((SingleplayerBattleSceneData x) => ((SingleplayerBattleSceneData)(ref x)).TerrainTypes.Contains(terrainType)).ToList();
			list.AddRange(collection);
			list.AddRange(collection2);
		}
		List<SingleplayerBattleSceneData> list2 = GameSceneDataManager.Instance.SingleplayerBattleScenes.Where(delegate(SingleplayerBattleSceneData scene)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			SingleplayerBattleSceneData val2 = scene;
			return ((SingleplayerBattleSceneData)(ref val2)).MapIndices.Contains(mapPatch.sceneIndex);
		}).ToList();
		SingleplayerBattleSceneData val;
		string sceneID;
		if (Extensions.IsEmpty<SingleplayerBattleSceneData>((IEnumerable<SingleplayerBattleSceneData>)list2))
		{
			val = Extensions.GetRandomElement<SingleplayerBattleSceneData>((IReadOnlyList<SingleplayerBattleSceneData>)list);
			sceneID = ((SingleplayerBattleSceneData)(ref val)).SceneID;
		}
		else if ((double)MBRandom.RandomFloat <= 0.5)
		{
			if (list2.Count() > 1)
			{
				val = Extensions.GetRandomElement<SingleplayerBattleSceneData>((IReadOnlyList<SingleplayerBattleSceneData>)list2);
				sceneID = ((SingleplayerBattleSceneData)(ref val)).SceneID;
			}
			else
			{
				val = list[0];
				sceneID = ((SingleplayerBattleSceneData)(ref val)).SceneID;
			}
		}
		else if (Extensions.IsEmpty<SingleplayerBattleSceneData>((IEnumerable<SingleplayerBattleSceneData>)list))
		{
			val = Extensions.GetRandomElement<SingleplayerBattleSceneData>((IReadOnlyList<SingleplayerBattleSceneData>)list);
			sceneID = ((SingleplayerBattleSceneData)(ref val)).SceneID;
		}
		else
		{
			val = Extensions.GetRandomElement<SingleplayerBattleSceneData>(GameSceneDataManager.Instance.SingleplayerBattleScenes);
			sceneID = ((SingleplayerBattleSceneData)(ref val)).SceneID;
		}
		__result = sceneID;
		return false;
	}
}
