using System;
using System.Collections.Generic;
using System.ComponentModel;
using BaseOverhaul.GameData;
using StoryCamera.ComponentSystem.Base;
using StoryCamera.InstanceZonesSystem.Abstracts;
using StoryCamera.InstanceZonesSystem.Interfaces;
using StoryCamera.InstanceZonesSystem.Save.Globals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.InstanceZonesSystem.Realization;

internal class InstanceZones : ABInstanceZones
{
	public static InstanceZones Current { get; private set; }

	public SaveFunction saveFunction { get; private set; }

	public int victoryTimes { get; private set; } = 1;

	public string InstanceZonesPlot { get; private set; }

	private InstanceZones()
	{
		SaveGlobals.SaveDatas.Add(this);
		saveFunction = new SaveFunction(this);
	}

	public InstanceZones(string componentizationId)
		: base(componentizationId)
	{
		SaveGlobals.SaveDatas.Add(this);
		saveFunction = new SaveFunction(this);
	}

	public InstanceZones(string componentizationId, int allowList)
		: base(componentizationId, allowList)
	{
		SaveGlobals.SaveDatas.Add(this);
		saveFunction = new SaveFunction(this);
	}

	public InstanceZones(string componentizationId, int allowList, RelayDeviceBase relayDeviceBase)
		: base(componentizationId, allowList, relayDeviceBase)
	{
		SaveGlobals.SaveDatas.Add(this);
		saveFunction = new SaveFunction(this);
	}

	public InstanceZones SetInstanceZonesPlot(string instanceZonesPlot)
	{
		InstanceZonesPlot = instanceZonesPlot;
		return this;
	}

	public string GetInstanceZonesPlot()
	{
		return InstanceZonesPlot;
	}

	public override IFInstanceZones Success()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		base.Success();
		victoryTimes++;
		Hero.MainHero.HitPoints = (int)Agent.Main.Health;
		TextObject val = new TextObject("{=strMistyForest007}Elimination Completed!", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strMistyForest008}By the following of this powerful leader, the closer Devour Demons are eliminated, it's time to leave this place.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strMistyForest009}Leave", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strMistyForest009}Leave", (Dictionary<string, object>)null);
		InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)Mission.Current.EndMission, (Action)Mission.Current.EndMission, "", 0f, (Action)null);
		InformationManager.ShowInquiry(val5, true, false);
		GameResourcesData.instance.PlayerChaosStone++;
		TextObject val6 = new TextObject("{=strMistyForest010}The surrounding Devour Demons should be cleaned up for now, you get a ChaosStone, time to leave.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Green));
		Clear();
		Current = null;
		saveFunction.Save();
		return this;
	}

	public void EventOver(object sender, PropertyChangedEventArgs e)
	{
		Over();
	}

	public override IFInstanceZones Over()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		base.Over();
		TextObject val = new TextObject("{=strMistyForest011}Serious injured and retreat", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strMistyForest012}You find out the surrounding Devour Demons become more and more, it's too dangerous, time to retreat.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strMistyForest013}Confirm retreat", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strMistyForest013}Confirm retreat", (Dictionary<string, object>)null);
		InquiryData val5 = new InquiryData(((object)val).ToString(), ((object)val2).ToString(), true, false, ((object)val3).ToString(), ((object)val4).ToString(), (Action)Mission.Current.EndMission, (Action)Mission.Current.EndMission, "", 0f, (Action)null);
		InformationManager.ShowInquiry(val5, true, false);
		TextObject val6 = new TextObject("{=strMistyForest014}You are seriously injured.", (Dictionary<string, object>)null);
		InformationManager.DisplayMessage(new InformationMessage(((object)val6).ToString(), Colors.Red));
		Clear();
		Current = null;
		saveFunction.Save();
		return this;
	}

	public override IFInstanceZones SceneEnvironment(string sceneId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		base.SceneEnvironment(sceneId);
		InformationManager.DisplayMessage(new InformationMessage(InstanceZonesPlot, Colors.Green));
		Current = this;
		return this;
	}

	public void Initialize()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		Agent.Main.OnAgentHealthChanged += new OnAgentHealthChangedDelegate(MainAgentDie);
	}

	public void MainAgentDie(Agent agent, float oldHealth, float newHealth)
	{
		if (agent.Health < 1f)
		{
			Over();
		}
	}

	public void SetVictoryTimes(int VictoryTimes)
	{
		victoryTimes = VictoryTimes;
	}
}
