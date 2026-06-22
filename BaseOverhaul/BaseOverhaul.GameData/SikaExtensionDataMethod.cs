using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem;

namespace BaseOverhaul.GameData;

public class SikaExtensionDataMethod
{
	public static SoundEvent GlobalSoundEvent;

	public static MissionTimer GlobalMissionTimer;

	public static Timer TempTime;

	public static SikaExtensionDataMethod instance = new SikaExtensionDataMethod();

	[SaveableField(1)]
	public List<TroopRosterElement> _TempPlayerTroops = new List<TroopRosterElement>();

	public static void SikaTroopsCutCopy()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		foreach (TroopRosterElement item in PartyBase.MainParty.MemberRoster.GetTroopRoster())
		{
			if (!((BasicCharacterObject)item.Character).IsPlayerCharacter)
			{
				instance._TempPlayerTroops.Add(item);
			}
		}
		PartyBase.MainParty.MemberRoster.RemoveIf((Predicate<TroopRosterElement>)((TroopRosterElement t) => !((BasicCharacterObject)t.Character).IsPlayerCharacter));
	}

	public static void SikaTroopsCopyBack()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		foreach (TroopRosterElement tempPlayerTroop in instance._TempPlayerTroops)
		{
			TroopRosterElement current = tempPlayerTroop;
			PartyBase.MainParty.MemberRoster.AddToCounts(current.Character, ((TroopRosterElement)(ref current)).Number, false, ((TroopRosterElement)(ref current)).WoundedNumber, ((TroopRosterElement)(ref current)).Xp, true, -1);
		}
	}
}
