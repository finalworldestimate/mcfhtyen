using PetSystem.Behaviour;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace PetSystem;

public class SubModule : MBSubModuleBase
{
	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((MBSubModuleBase)this).OnGameStart(game, gameStarterObject);
		if (game.GameType is Campaign)
		{
			CampaignGameStarter val = (CampaignGameStarter)gameStarterObject;
			AddBehaviors((CampaignGameStarter)(object)((gameStarterObject is CampaignGameStarter) ? gameStarterObject : null));
		}
	}

	public override void OnGameEnd(Game game)
	{
		if (game.GameType is Campaign)
		{
			PetsData.PlayerPet = null;
		}
	}

	private void AddBehaviors(CampaignGameStarter gameInitializer)
	{
		gameInitializer.AddBehavior((CampaignBehaviorBase)(object)new PetBehaiour());
	}
}
