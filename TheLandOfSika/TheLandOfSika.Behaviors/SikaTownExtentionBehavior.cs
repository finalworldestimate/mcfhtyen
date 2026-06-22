using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace TheLandOfSika.Behaviors;

internal class SikaTownExtentionBehavior : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConditionDelegate _003C_003E9__2_0;

		public static OnConsequenceDelegate _003C_003E9__2_1;

		internal bool _003CSikaMenuExtention_003Eb__2_0(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)18;
			return true;
		}

		internal void _003CSikaMenuExtention_003Eb__2_1(MenuCallbackArgs args)
		{
			int wallLevel = Settlement.CurrentSettlement.Town.GetWallLevel();
			CampaignMission.OpenIndoorMission("sikaknighthall", wallLevel, Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("house_1"), (CharacterObject)null);
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener((object)this, (Action<CampaignGameStarter>)SikaMenuExtention);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void SikaMenuExtention(CampaignGameStarter campaignGameSystemStarter)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		TextObject val = new TextObject("{=strTheLandOfSikaMenu1201}Sika Church", (Dictionary<string, object>)null);
		string text = ((object)val).ToString();
		object obj = _003C_003Ec._003C_003E9__2_0;
		if (obj == null)
		{
			OnConditionDelegate val2 = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)18;
				return true;
			};
			_003C_003Ec._003C_003E9__2_0 = val2;
			obj = (object)val2;
		}
		object obj2 = _003C_003Ec._003C_003E9__2_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val3 = delegate
			{
				int wallLevel = Settlement.CurrentSettlement.Town.GetWallLevel();
				CampaignMission.OpenIndoorMission("sikaknighthall", wallLevel, Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("house_1"), (CharacterObject)null);
			};
			_003C_003Ec._003C_003E9__2_1 = val3;
			obj2 = (object)val3;
		}
		campaignGameSystemStarter.AddGameMenuOption("town", "sikaknightmanager", text, (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, 5, false);
	}
}
