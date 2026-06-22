using System.Collections.Generic;
using BaseOverhaul.GameData;
using BaseOverhaul.Utils;
using PetSystem.PetManagment;
using QuestSystem.QuestManager;
using SettlementSelfBuild.SettlementData;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Resolvers;
using TheLandOfSika.GameData;

namespace TheLandOfSika.SaveSystem;

internal class SaveTypeDefiner : SaveableTypeDefiner
{
	public SaveTypeDefiner()
		: base(88888888)
	{
	}

	protected override void DefineClassTypes()
	{
		((SaveableTypeDefiner)this).DefineClassTypes();
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaPartyComponent), 1, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaQuestFirst), 2, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaQuestPlayerSettlement), 3, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaQuestSaveSlaves), 4, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaQuestSecretLetter), 5, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaSettlementData), 7, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(PetsData), 8, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestMeetSikaKnight), 9, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestPlayerHouse), 10, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaConfig), 11, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(GameResourcesData), 12, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(GameEntity), 13, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(SikaExtensionDataMethod), 14, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestResourceTool), 15, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestSikaLord), 16, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestWiseSage), 17, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(GameSelfSettlementData), 18, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(CustomGameSetting), 19, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestBlueIce), 20, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestBanditXiang), 21, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestSikaHistoryKajer), 22, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestMysteriousWitch), 23, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestElinVillage), 24, (IObjectResolver)null);
		((SaveableTypeDefiner)this).AddClassDefinition(typeof(QuestBanishLand), 25, (IObjectResolver)null);
	}

	protected override void DefineContainerDefinitions()
	{
		((SaveableTypeDefiner)this).DefineGenericClassDefinitions();
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<Town, CampaignTime>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<GameEntity, int>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(List<PetsData>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<int, bool>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<string, List<MobileParty>>));
		((SaveableTypeDefiner)this).ConstructContainerDefinition(typeof(Dictionary<string, Vec2>));
	}
}
