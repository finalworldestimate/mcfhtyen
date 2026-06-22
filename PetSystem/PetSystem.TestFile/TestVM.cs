using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;

namespace PetSystem.TestFile;

public class TestVM : ViewModel
{
	private CharacterViewModel _characterModel;

	[DataSourceProperty]
	public CharacterViewModel CharacterModel
	{
		get
		{
			return _characterModel;
		}
		set
		{
			if (value != _characterModel)
			{
				_characterModel = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "CharacterModel");
			}
		}
	}

	public TestVM()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		CharacterModel = new CharacterViewModel((StanceTypes)0);
		CharacterModel.FillFrom((BasicCharacterObject)(object)Hero.MainHero.CharacterObject, -1);
		CharacterViewModel characterModel = CharacterModel;
		IFaction mapFaction = MobileParty.MainParty.Party.MapFaction;
		characterModel.ArmorColor1 = ((mapFaction != null) ? mapFaction.Color : 0u);
		CharacterViewModel characterModel2 = CharacterModel;
		IFaction mapFaction2 = MobileParty.MainParty.Party.MapFaction;
		characterModel2.ArmorColor2 = ((mapFaction2 != null) ? mapFaction2.Color2 : 0u);
	}
}
