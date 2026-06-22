using System;
using TaleWorlds.Core;

namespace StoryCamera.Utils;

public class SBEAgentOrigin : IAgentOriginBase
{
	private readonly UniqueTroopDescriptor _descriptor;

	private readonly bool _isPlayerSide;

	private bool _isRemoved;

	public IBattleCombatant CustomBattleCombatant { get; private set; }

	IBattleCombatant IAgentOriginBase.BattleCombatant => CustomBattleCombatant;

	public BasicCharacterObject Troop { get; private set; }

	public int Rank { get; private set; }

	public Banner Banner => CustomBattleCombatant.Banner;

	public bool IsUnderPlayersCommand => _isPlayerSide;

	public uint FactionColor => CustomBattleCombatant.BasicCulture.Color;

	public uint FactionColor2 => CustomBattleCombatant.BasicCulture.Color2;

	public int Seed => Troop.GetDefaultFaceSeed(Rank);

	public int UniqueSeed
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			UniqueTroopDescriptor descriptor = _descriptor;
			return ((UniqueTroopDescriptor)(ref descriptor)).UniqueSeed;
		}
	}

	public SBEAgentOrigin(IBattleCombatant customBattleCombatant, BasicCharacterObject characterObject, bool isPlayerSide, int rank = -1, UniqueTroopDescriptor uniqueNo = default(UniqueTroopDescriptor))
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		CustomBattleCombatant = customBattleCombatant;
		Troop = characterObject;
		_descriptor = (UniqueTroopDescriptor)((!((UniqueTroopDescriptor)(ref uniqueNo)).IsValid) ? new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed) : uniqueNo);
		Rank = ((rank == -1) ? MBRandom.RandomInt(10000) : rank);
		_isPlayerSide = isPlayerSide;
	}

	public void SetWounded()
	{
		if (!_isRemoved)
		{
			_isRemoved = true;
		}
	}

	public void SetKilled()
	{
		if (!_isRemoved)
		{
			_isRemoved = true;
		}
	}

	public void SetRouted()
	{
		if (!_isRemoved)
		{
			_isRemoved = true;
		}
	}

	public void OnAgentRemoved(float agentHealth)
	{
	}

	void IAgentOriginBase.OnScoreHit(BasicCharacterObject victim, BasicCharacterObject captain, int damage, bool isFatal, bool isTeamKill, WeaponComponentData attackerWeapon)
	{
	}

	public void SetBanner(Banner banner)
	{
		throw new NotImplementedException();
	}
}
