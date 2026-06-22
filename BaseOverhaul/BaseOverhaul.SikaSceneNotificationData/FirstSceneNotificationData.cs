using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace BaseOverhaul.SikaSceneNotificationData;

public class FirstSceneNotificationData : SceneNotificationData
{
	private readonly Action _onCloseAction;

	private readonly CampaignTime _creationCampaignTime;

	public Hero PlayerHero { get; }

	public override string SceneID => "first_scene_item_notification";

	public override TextObject TitleText
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(_creationCampaignTime));
			CampaignTime creationCampaignTime = _creationCampaignTime;
			GameTexts.SetVariable("YEAR", ((CampaignTime)(ref creationCampaignTime)).GetYear);
			return new TextObject("{=strSikaInformationScene1001}You received a letter from Vilken to the Sika Knight", (Dictionary<string, object>)null);
		}
	}

	public override void OnCloseAction()
	{
		((SceneNotificationData)this).OnCloseAction();
		_onCloseAction?.Invoke();
	}

	public FirstSceneNotificationData(Hero playerHero, Action onCloseAction = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		PlayerHero = playerHero;
		_creationCampaignTime = CampaignTime.Now;
		_onCloseAction = onCloseAction;
	}
}
