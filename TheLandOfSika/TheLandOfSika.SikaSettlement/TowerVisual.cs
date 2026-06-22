using System;
using System.Collections.ObjectModel;
using SandBox;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TheLandOfSika.SikaSettlement;

public class TowerVisual : IPartyVisual
{
	public WatchTower WatchTower { get; private set; }

	public MatrixFrame CircleLocalFrame { get; set; }

	public GameEntity Entity { get; private set; }

	public IMapEntity MapEntity => (IMapEntity)(object)WatchTower;

	bool IPartyVisual.EntityMoving { get; set; }

	public TowerVisual(WatchTower watchTower)
	{
		WatchTower = watchTower;
	}

	public MatrixFrame GetAttackerBatteringRamSiegeEngineFrameAtIndex(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return MatrixFrame.Identity;
	}

	public int GetAttackerBatteringRamSiegeEngineFrameCount()
	{
		return 0;
	}

	public MatrixFrame GetAttackerRangedSiegeEngineFrameAtIndex(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return MatrixFrame.Identity;
	}

	public int GetAttackerRangedSiegeEngineFrameCount()
	{
		return 0;
	}

	public MatrixFrame GetAttackerTowerSiegeEngineFrameAtIndex(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return MatrixFrame.Identity;
	}

	public int GetAttackerTowerSiegeEngineFrameCount()
	{
		return 0;
	}

	public MatrixFrame GetBreacableWallFrameAtIndex(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return MatrixFrame.Identity;
	}

	public int GetBreacableWallFrameCount()
	{
		return 0;
	}

	public MatrixFrame GetDefenderSiegeEngineFrameAtIndex(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return MatrixFrame.Identity;
	}

	public int GetDefenderSiegeEngineFrameCount()
	{
		return 0;
	}

	public MatrixFrame GetFrame()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return Entity.GetFrame();
	}

	public MatrixFrame GetGlobalFrame()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return Entity.GetGlobalFrame();
	}

	public IMapEntity GetMapEntity()
	{
		return (IMapEntity)(object)WatchTower;
	}

	public ReadOnlyCollection<MatrixFrame> GetSiegeCamp1GlobalFrames()
	{
		return null;
	}

	public ReadOnlyCollection<MatrixFrame> GetSiegeCamp2GlobalFrames()
	{
		return null;
	}

	public bool IsVisibleOrFadingOut()
	{
		return true;
	}

	public void OnBesieged(Vec3 soundPosition)
	{
	}

	public void OnPartyRemoved()
	{
	}

	public void OnPartySizeChanged()
	{
	}

	public void OnSiegeLifted()
	{
	}

	public void OnStartup(PartyBase party)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Entity = GameEntity.Instantiate(((MapScene)Campaign.Current.MapSceneWrapper).Scene, "empire_tower_a", true);
		MatrixFrame val = default(MatrixFrame);
		MatrixFrame globalFrame = PartyBase.MainParty.Visuals.GetGlobalFrame();
		((MatrixFrame)(ref globalFrame)).Scale(new Vec3(0.1f, 0.1f, 0.1f, -1f));
		if (!MapScreen.VisualsOfEntities.ContainsKey(Entity))
		{
			MapScreen.VisualsOfEntities.Add(Entity, (IPartyVisual)(object)this);
		}
		Entity.SetGlobalFrame(ref globalFrame);
	}

	public void RefreshLevelMask(PartyBase party)
	{
	}

	public void RefreshWallState(PartyBase party)
	{
	}

	public void ReleaseResources()
	{
	}

	public void SetFrame(ref MatrixFrame frame)
	{
		Entity.SetFrame(ref frame);
	}

	public void SetMapIconAsDirty()
	{
	}

	public void SetVisualVisible(bool visible)
	{
	}

	public void Tick(float realDt, float dt, PartyBase party)
	{
	}

	public void WallCountForEachLevel(out int level1WallCount, out int level2WallCount, out int level3WallCount)
	{
		level1WallCount = 0;
		level2WallCount = 0;
		level3WallCount = 0;
	}

	public void Tick(float realDt, float dt, PartyBase party, ref int dirtyPartiesCount, ref PartyBase[] dirtyPartiesList)
	{
		throw new NotImplementedException();
	}

	public void ValidateIsDirty(PartyBase party, float realDt, float dt)
	{
		throw new NotImplementedException();
	}

	public void TickFadingState(float realDt, float dt)
	{
		throw new NotImplementedException();
	}
}
