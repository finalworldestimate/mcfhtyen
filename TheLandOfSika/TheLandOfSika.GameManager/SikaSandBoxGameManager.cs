using System;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem.Load;
using TheLandOfSika.GameManagerBaseOverhaul.Utils;

namespace TheLandOfSika.GameManager;

public class SikaSandBoxGameManager : SandBoxGameManager
{
	private int _seed = 1234;

	public SikaSandBoxGameManager()
	{
		_seed = (int)DateTime.Now.Ticks & 0xFFFF;
	}

	public SikaSandBoxGameManager(LoadResult loadedGameResult)
	{
	}

	protected override void DoLoadingForGameManager(GameManagerLoadingSteps gameManagerLoadingStep, out GameManagerLoadingSteps nextStep)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)gameManagerLoadingStep != 3)
		{
			((SandBoxGameManager)this).DoLoadingForGameManager(gameManagerLoadingStep, ref nextStep);
			return;
		}
		MBGlobals.InitializeReferences();
		MBDebug.Print("Initializing new game begin...", 0, (DebugColor)12, 17592186044416uL);
		Campaign val = new Campaign((CampaignGameMode)1);
		Game.CreateGame((GameType)(object)val, (GameManagerBase)(object)this);
		val.SetLoadingParameters((GameLoadingType)1);
		MBDebug.Print("Initializing new game end...", 0, (DebugColor)12, 17592186044416uL);
		Game.Current.DoLoading();
		nextStep = (GameManagerLoadingSteps)4;
	}

	public override void OnLoadFinished()
	{
		LaunchSikaModeCharacterCreation();
		((MBGameManager)this).IsLoaded = true;
	}

	private void LaunchSikaModeCharacterCreation()
	{
		CharacterCreationState val = Game.Current.GameStateManager.CreateState<CharacterCreationState>(new object[1]
		{
			new CustomSandboxCharacterCreationContent()
		});
		Game.Current.GameStateManager.CleanAndPushState((GameState)(object)val, 0);
	}
}
