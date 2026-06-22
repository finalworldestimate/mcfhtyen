using System;
using System.Collections.Generic;
using SettlementSelfBuild.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TheLandOfSika.SikaSettlement;

public class SikaTowerBehaviour : CampaignBehaviorBase
{
	public static bool isloaded_2;

	public override void RegisterEvents()
	{
		CampaignEvents.TickEvent.AddNonSerializedListener((object)this, (Action<float>)TickEvent);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<bool>("_elfSikaStart", ref isloaded_2);
	}

	public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
	{
	}

	private void TickEvent(float dt)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!isloaded_2)
		{
			isloaded_2 = true;
			string templateSettlementName = "castle_village_EW3_1";
			Vec2 pos = default(Vec2);
			((Vec2)(ref pos))._002Ector(184f, 752f);
			TextObject val = new TextObject("{=strTheLandOfSikaOhtersText1301}Elin Village", (Dictionary<string, object>)null);
			SikaSettlementBehavior.CreateSpecialAmbitionSettlement("elf", pos, templateSettlementName, ((object)val).ToString());
			Vec2 pos2 = default(Vec2);
			((Vec2)(ref pos2))._002Ector(386f, 306f);
			TextObject val2 = new TextObject("{=strTheLandOfSikaOhtersText1302}Hidden Cabin", (Dictionary<string, object>)null);
			SikaSettlementBehavior.CreateSpecialAmbitionSettlement("witch", pos2, templateSettlementName, ((object)val2).ToString());
		}
	}
}
