using System;
using System.Runtime.CompilerServices;
using StoryCamera.MistyForest.Globals;
using StoryCamera.SceneUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;

namespace StoryCamera.MistyForest.Behaviors;

public class cs : CampaignBehaviorBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static OnConditionDelegate _003C_003E9__3_0;

		public static OnConsequenceDelegate _003C_003E9__3_1;

		internal bool _003CMenuItems2_003Eb__3_0(MenuCallbackArgs args)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			args.optionLeaveType = (LeaveType)13;
			return true;
		}

		internal void _003CMenuItems2_003Eb__3_1(MenuCallbackArgs args)
		{
			Achieve.SceneUIOne();
		}
	}

	public override void RegisterEvents()
	{
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	public static void fb()
	{
		GlobalDatas.MistyForest.SceneEnvironment("mistyforest_001");
	}

	private void MenuItems2(CampaignGameStarter campaignGameSystemStarter)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__3_0;
		if (obj == null)
		{
			OnConditionDelegate val = delegate(MenuCallbackArgs args)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				args.optionLeaveType = (LeaveType)13;
				return true;
			};
			_003C_003Ec._003C_003E9__3_0 = val;
			obj = (object)val;
		}
		object obj2 = _003C_003Ec._003C_003E9__3_1;
		if (obj2 == null)
		{
			OnConsequenceDelegate val2 = delegate
			{
				Achieve.SceneUIOne();
			};
			_003C_003Ec._003C_003E9__3_1 = val2;
			obj2 = (object)val2;
		}
		campaignGameSystemStarter.AddGameMenuOption("town", "recruit_custom_volunteers", "第一个大场景测试", (OnConditionDelegate)obj, (OnConsequenceDelegate)obj2, false, 5, false);
	}
}
