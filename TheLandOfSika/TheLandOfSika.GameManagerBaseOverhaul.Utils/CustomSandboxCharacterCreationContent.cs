using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.GameManagerBaseOverhaul.Utils;

public class CustomSandboxCharacterCreationContent : SandboxCharacterCreationContent
{
	protected enum SandboxAgeOptions
	{
		YoungAdult = 20,
		Adult = 30,
		MiddleAged = 40,
		Elder = 50
	}

	protected enum OccupationTypes
	{
		Artisan,
		Bard,
		Retainer,
		Merchant,
		Farmer,
		Hunter,
		Vagabond,
		Mercenary,
		Herder,
		Healer,
		NumberOfTypes
	}

	protected const int FocusToAddYouthStart = 2;

	protected const int FocusToAddAdultStart = 4;

	protected const int FocusToAddMiddleAgedStart = 6;

	protected const int FocusToAddElderlyStart = 8;

	protected const int AttributeToAddYouthStart = 1;

	protected const int AttributeToAddAdultStart = 2;

	protected const int AttributeToAddMiddleAgedStart = 3;

	protected const int AttributeToAddElderlyStart = 4;

	protected readonly Dictionary<string, Vec2> _startingPoints = new Dictionary<string, Vec2>
	{
		{
			"empire",
			new Vec2(497.443f, 272.244f)
		},
		{
			"sturgia",
			new Vec2(411.81f, 669.745f)
		},
		{
			"aserai",
			new Vec2(171.834f, 283.073f)
		},
		{
			"battania",
			new Vec2(220.828f, 648.592f)
		},
		{
			"khuzait",
			new Vec2(407.612f, 525.896f)
		},
		{
			"vlandia",
			new Vec2(289.612f, 246f)
		},
		{
			"japen",
			new Vec2(662.216f, 603.513f)
		},
		{
			"south",
			new Vec2(709.11f, 222.3f)
		}
	};

	protected SandboxAgeOptions _startingAge = (SandboxAgeOptions)20;

	protected OccupationTypes _familyOccupationType;

	protected TextObject _educationIntroductoryText = new TextObject("{=!}{EDUCATION_INTRO}", (Dictionary<string, object>)null);

	protected TextObject _youthIntroductoryText = new TextObject("{=!}{YOUTH_INTRO}", (Dictionary<string, object>)null);

	public override TextObject ReviewPageDescription => new TextObject("{=strTheLandOfSikaMenu1301}You have recalled everything. However, it's time to abandon the past and start a new journey. What stories are waiting for you in the new world this time? Time to explore the land of Sika!", (Dictionary<string, object>)null);

	public override IEnumerable<Type> CharacterCreationStages
	{
		get
		{
			yield return typeof(CharacterCreationCultureStage);
			yield return typeof(CharacterCreationFaceGeneratorStage);
			yield return typeof(CharacterCreationGenericStage);
			yield return typeof(CharacterCreationBannerEditorStage);
			yield return typeof(CharacterCreationClanNamingStage);
			yield return typeof(CharacterCreationReviewStage);
			yield return typeof(CharacterCreationOptionsStage);
		}
	}

	protected override void OnCultureSelected()
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 1;
		((CharacterCreationContentBase)this).SelectedParentType = 0;
	}

	public override int GetSelectedParentType()
	{
		return ((CharacterCreationContentBase)this).SelectedParentType;
	}

	public override void OnCharacterCreationFinalized()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		CultureObject culture = CharacterObject.PlayerCharacter.Culture;
		if (_startingPoints.TryGetValue(((MBObjectBase)culture).StringId, out var value))
		{
			MobileParty.MainParty.Position2D = value;
		}
		else
		{
			MobileParty.MainParty.Position2D = Campaign.Current.DefaultStartingPosition;
		}
		GameState activeState = GameStateManager.Current.ActiveState;
		MapState val;
		if ((val = (MapState)(object)((activeState is MapState) ? activeState : null)) != null)
		{
			val.Handler.ResetCamera(true, true);
			val.Handler.TeleportCameraToMainParty();
		}
		SetHeroAge((float)_startingAge);
	}

	protected override void OnInitialized(CharacterCreation characterCreation)
	{
		AddParentsMenu(characterCreation);
		AddChildhoodMenu(characterCreation);
		AddEducationMenu(characterCreation);
		AddYouthMenu(characterCreation);
		AddAdulthoodMenu(characterCreation);
		AddAgeSelectionMenu(characterCreation);
	}

	protected override void OnApplyCulture()
	{
	}

	protected void AddParentsMenu(CharacterCreation characterCreation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0029: Expected O, but got Unknown
		//IL_0029: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b0: Expected O, but got Unknown
		//IL_00b0: Expected O, but got Unknown
		//IL_00b0: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0124: Expected O, but got Unknown
		//IL_0124: Expected O, but got Unknown
		//IL_0124: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_0198: Expected O, but got Unknown
		//IL_0198: Expected O, but got Unknown
		//IL_0198: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_020c: Expected O, but got Unknown
		//IL_020c: Expected O, but got Unknown
		//IL_020c: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Expected O, but got Unknown
		//IL_0280: Expected O, but got Unknown
		//IL_0280: Expected O, but got Unknown
		//IL_0280: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected O, but got Unknown
		//IL_02f4: Expected O, but got Unknown
		//IL_02f4: Expected O, but got Unknown
		//IL_02f4: Expected O, but got Unknown
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected O, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Expected O, but got Unknown
		//IL_037d: Expected O, but got Unknown
		//IL_037d: Expected O, but got Unknown
		//IL_037d: Expected O, but got Unknown
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_03f2: Expected O, but got Unknown
		//IL_03f2: Expected O, but got Unknown
		//IL_03f2: Expected O, but got Unknown
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected O, but got Unknown
		//IL_0467: Expected O, but got Unknown
		//IL_0467: Expected O, but got Unknown
		//IL_0467: Expected O, but got Unknown
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected O, but got Unknown
		//IL_04dc: Expected O, but got Unknown
		//IL_04dc: Expected O, but got Unknown
		//IL_04dc: Expected O, but got Unknown
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Expected O, but got Unknown
		//IL_0551: Expected O, but got Unknown
		//IL_0551: Expected O, but got Unknown
		//IL_0551: Expected O, but got Unknown
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Expected O, but got Unknown
		//IL_05c6: Expected O, but got Unknown
		//IL_05c6: Expected O, but got Unknown
		//IL_05c6: Expected O, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Expected O, but got Unknown
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Expected O, but got Unknown
		//IL_064b: Expected O, but got Unknown
		//IL_064b: Expected O, but got Unknown
		//IL_064b: Expected O, but got Unknown
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Expected O, but got Unknown
		//IL_06bc: Expected O, but got Unknown
		//IL_06bc: Expected O, but got Unknown
		//IL_06bc: Expected O, but got Unknown
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Expected O, but got Unknown
		//IL_072d: Expected O, but got Unknown
		//IL_072d: Expected O, but got Unknown
		//IL_072d: Expected O, but got Unknown
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Expected O, but got Unknown
		//IL_079e: Expected O, but got Unknown
		//IL_079e: Expected O, but got Unknown
		//IL_079e: Expected O, but got Unknown
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Expected O, but got Unknown
		//IL_080f: Expected O, but got Unknown
		//IL_080f: Expected O, but got Unknown
		//IL_080f: Expected O, but got Unknown
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Expected O, but got Unknown
		//IL_0880: Expected O, but got Unknown
		//IL_0880: Expected O, but got Unknown
		//IL_0880: Expected O, but got Unknown
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Expected O, but got Unknown
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Expected O, but got Unknown
		//IL_0905: Expected O, but got Unknown
		//IL_0905: Expected O, but got Unknown
		//IL_0905: Expected O, but got Unknown
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Expected O, but got Unknown
		//IL_0976: Expected O, but got Unknown
		//IL_0976: Expected O, but got Unknown
		//IL_0976: Expected O, but got Unknown
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Expected O, but got Unknown
		//IL_09e7: Expected O, but got Unknown
		//IL_09e7: Expected O, but got Unknown
		//IL_09e7: Expected O, but got Unknown
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Expected O, but got Unknown
		//IL_0a58: Expected O, but got Unknown
		//IL_0a58: Expected O, but got Unknown
		//IL_0a58: Expected O, but got Unknown
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac9: Expected O, but got Unknown
		//IL_0ac9: Expected O, but got Unknown
		//IL_0ac9: Expected O, but got Unknown
		//IL_0ac9: Expected O, but got Unknown
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Expected O, but got Unknown
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbf: Expected O, but got Unknown
		//IL_0bbf: Expected O, but got Unknown
		//IL_0bbf: Expected O, but got Unknown
		//IL_0bbf: Expected O, but got Unknown
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Expected O, but got Unknown
		//IL_0c30: Expected O, but got Unknown
		//IL_0c30: Expected O, but got Unknown
		//IL_0c30: Expected O, but got Unknown
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Expected O, but got Unknown
		//IL_0ca1: Expected O, but got Unknown
		//IL_0ca1: Expected O, but got Unknown
		//IL_0ca1: Expected O, but got Unknown
		//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Expected O, but got Unknown
		//IL_0d12: Expected O, but got Unknown
		//IL_0d12: Expected O, but got Unknown
		//IL_0d12: Expected O, but got Unknown
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Expected O, but got Unknown
		//IL_0d83: Expected O, but got Unknown
		//IL_0d83: Expected O, but got Unknown
		//IL_0d83: Expected O, but got Unknown
		//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Expected O, but got Unknown
		//IL_0df4: Expected O, but got Unknown
		//IL_0df4: Expected O, but got Unknown
		//IL_0df4: Expected O, but got Unknown
		//IL_0dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e07: Expected O, but got Unknown
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e79: Expected O, but got Unknown
		//IL_0e79: Expected O, but got Unknown
		//IL_0e79: Expected O, but got Unknown
		//IL_0e79: Expected O, but got Unknown
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eea: Expected O, but got Unknown
		//IL_0eea: Expected O, but got Unknown
		//IL_0eea: Expected O, but got Unknown
		//IL_0eea: Expected O, but got Unknown
		//IL_0ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5b: Expected O, but got Unknown
		//IL_0f5b: Expected O, but got Unknown
		//IL_0f5b: Expected O, but got Unknown
		//IL_0f5b: Expected O, but got Unknown
		//IL_0f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcc: Expected O, but got Unknown
		//IL_0fcc: Expected O, but got Unknown
		//IL_0fcc: Expected O, but got Unknown
		//IL_0fcc: Expected O, but got Unknown
		//IL_0fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1016: Unknown result type (might be due to invalid IL or missing references)
		//IL_1022: Unknown result type (might be due to invalid IL or missing references)
		//IL_102d: Unknown result type (might be due to invalid IL or missing references)
		//IL_103d: Expected O, but got Unknown
		//IL_103d: Expected O, but got Unknown
		//IL_103d: Expected O, but got Unknown
		//IL_103d: Expected O, but got Unknown
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_1087: Unknown result type (might be due to invalid IL or missing references)
		//IL_1093: Unknown result type (might be due to invalid IL or missing references)
		//IL_109e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Expected O, but got Unknown
		//IL_10ae: Expected O, but got Unknown
		//IL_10ae: Expected O, but got Unknown
		//IL_10ae: Expected O, but got Unknown
		CharacterCreationMenu val = new CharacterCreationMenu(new TextObject("{=strTheLandOfSikaMenu1302}Past", (Dictionary<string, object>)null), new TextObject("{=strTheLandOfSikaMenu1303}Before coming to the land of Sika, your family was born...", (Dictionary<string, object>)null), new CharacterCreationOnInit(ParentsOnInit), (MenuTypes)0);
		CharacterCreationCategory val2 = val.AddMenuCategory(new CharacterCreationOnCondition(EmpireParentsOnCondition));
		List<SkillObject> list = new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Polearm
		};
		CharacterAttribute vigor = DefaultCharacterAttributes.Vigor;
		val2.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1304}Royal Family", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(EmpireLandlordsRetainerOnConsequence), new CharacterCreationApplyFinalEffects(EmpireLandlordsRetainerOnApply), new TextObject("{=strTheLandOfSikaMenu1305}You were born in a royal family and enjoy privileges that most people won't experience in their lifetimes. The noble class has cultivated your upstanding temperament, but you have also lost the experience that comes with the trials of suffering.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		};
		vigor = DefaultCharacterAttributes.Social;
		val2.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1306}Wealthy party", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(EmpireMerchantOnConsequence), new CharacterCreationApplyFinalEffects(EmpireMerchantOnApply), new TextObject("{=strTheLandOfSikaMenu1307}Born with a golden spoon, you have been cultivated by your family's concept of money since childhood. You can buy anything in the world, but you still worry about the many things that cannot be obtained with money.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Polearm
		};
		vigor = DefaultCharacterAttributes.Endurance;
		val2.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1308}Hardworking Farmer", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(EmpireFreeholderOnConsequence), new CharacterCreationApplyFinalEffects(EmpireFreeholderOnApply), new TextObject("{=strTheLandOfSikaMenu1309}Face to the ground and back to the sky. This is the daily life of your family. Although you have little, you have the freedom and fun of the fields.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Crafting,
			DefaultSkills.Crossbow
		};
		vigor = DefaultCharacterAttributes.Intelligence;
		val2.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1310}Handicraftsman", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(EmpireArtisanOnConsequence), new CharacterCreationApplyFinalEffects(EmpireArtisanOnApply), new TextObject("{=strTheLandOfSikaMenu1311}Silk is your favorite commodity. Your family produces products all year round, and have been recognized by many people. Your parents' dedication and patience to production deeply affects you.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Scouting,
			DefaultSkills.Bow
		};
		vigor = DefaultCharacterAttributes.Control;
		val2.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1312}Pillar In Army", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(EmpireWoodsmanOnConsequence), new CharacterCreationApplyFinalEffects(EmpireWoodsmanOnApply), new TextObject("{=strTheLandOfSikaMenu1313}Your family has been enlisted for generations, and you will inherit the outstanding military achievements and glory, as well as the spirit of hardship and protection.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.Throwing
		};
		vigor = DefaultCharacterAttributes.Cunning;
		val2.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1314}Social Wanderer", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(EmpireVagabondOnConsequence), new CharacterCreationApplyFinalEffects(EmpireVagabondOnApply), new TextObject("{=strTheLandOfSikaMenu1315}Where there are people, there are sins, and where there is your family, there is justice! A shield, a sword, your family, these things have been guarding the justice of this world for generations. And now you choose to as well!", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		CharacterCreationCategory val3 = val.AddMenuCategory(new CharacterCreationOnCondition(VlandianParentsOnCondition));
		list = new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Polearm
		};
		vigor = DefaultCharacterAttributes.Social;
		val3.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1316}Honorary Knight", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(VlandiaBaronsRetainerOnConsequence), new CharacterCreationApplyFinalEffects(VlandiaBaronsRetainerOnApply), new TextObject("{=strTheLandOfSikaMenu1317}Your family have been granted knighthoods for generations. The rules and honors of knights are the key to maintaining the prosperity of your family.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		};
		vigor = DefaultCharacterAttributes.Intelligence;
		val3.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1318}Travel Merchant", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(VlandiaMerchantOnConsequence), new CharacterCreationApplyFinalEffects(VlandiaMerchantOnApply), new TextObject("{=strTheLandOfSikaMenu1319}Your family has traveled the continent all year round and not only gained a lot of wealth, but also a lot of information and resources. In the traveling carriage, you have experienced all kinds of interesting and strange experiences.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Polearm,
			DefaultSkills.Crossbow
		};
		vigor = DefaultCharacterAttributes.Endurance;
		val3.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1320}Religious Believer", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(VlandiaYeomanOnConsequence), new CharacterCreationApplyFinalEffects(VlandiaYeomanOnApply), new TextObject("{=strTheLandOfSikaMenu1321}Your family have always been religious believers, and have believed in religious doctrines for generations. It is your family's creed to follow these doctrines.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Crafting,
			DefaultSkills.TwoHanded
		};
		vigor = DefaultCharacterAttributes.Vigor;
		val3.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1322}Blacksmith Master", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(VlandiaBlacksmithOnConsequence), new CharacterCreationApplyFinalEffects(VlandiaBlacksmithOnApply), new TextObject("{=strTheLandOfSikaMenu1323}Your family has been forging for generations, ranging from the Lord's weapon to the neighbor's kitchen knife, all from your father's hand. The hammer in your father's hand has experienced more than any weapon.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Scouting,
			DefaultSkills.Crossbow
		};
		vigor = DefaultCharacterAttributes.Control;
		val3.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1324}Art Family", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(VlandiaHunterOnConsequence), new CharacterCreationApplyFinalEffects(VlandiaHunterOnApply), new TextObject("{=strTheLandOfSikaMenu1325}Your family has produced many famous artists, sculptors, painters, writers and musicians. Under their influence, you also have incomparable artistic talent.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		list = new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.Crossbow
		};
		vigor = DefaultCharacterAttributes.Cunning;
		val3.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1326}Mercenary Soldiers", (Dictionary<string, object>)null), list, vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(VlandiaMercenaryOnConsequence), new CharacterCreationApplyFinalEffects(VlandiaMercenaryOnApply), new TextObject("{=strTheLandOfSikaMenu1327}Life is hard. Your family always adds blood to the knife. In order to make a living, your family doesn't know how many lives they have taken and how many wars they have participated in. But in the end, you are left standing.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		CharacterCreationCategory val4 = val.AddMenuCategory(new CharacterCreationOnCondition(SturgianParentsOnCondition));
		val4.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1328}Explorer", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.TwoHanded
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SturgiaBoyarsCompanionOnConsequence), new CharacterCreationApplyFinalEffects(SturgiaBoyarsCompanionOnApply), new TextObject("{=strTheLandOfSikaMenu1329}You remember hearing all kinds of legends from childhood, all from your family's explorations. They travelled many different continents and gained countless wealth through countless experiences.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val4.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1330}Trade Master", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SturgiaTraderOnConsequence), new CharacterCreationApplyFinalEffects(SturgiaTraderOnApply), new TextObject("{=strTheLandOfSikaMenu1331}Your family deals in all kinds of goods at the port, and you export fur and grease from the mainland. You import spices and other rare goods from distant continents.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val4.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1332}Seaside Fishermen", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Polearm
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SturgiaFreemanOnConsequence), new CharacterCreationApplyFinalEffects(SturgiaFreemanOnApply), new TextObject("{=strTheLandOfSikaMenu1333}The sea raised your family, and your ancestors relied on the sea for fishing. Your time at sea is longer than your time on land. The only thing that disgusts you is the same fish for all three meals a day.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val4.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1334}Fur Trapper", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Crafting,
			DefaultSkills.OneHanded
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SturgiaArtisanOnConsequence), new CharacterCreationApplyFinalEffects(SturgiaArtisanOnApply), new TextObject("{=strTheLandOfSikaMenu1335}Your family lives by hunting large animals. You were trained by your father to understand the habits of animals since childhood. You still vaguely remember the scene of your first time hunting animals with a bow!", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val4.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1336}Jungle Ranger", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Scouting,
			DefaultSkills.Bow
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SturgiaHunterOnConsequence), new CharacterCreationApplyFinalEffects(SturgiaHunterOnApply), new TextObject("{=strTheLandOfSikaMenu1337}A hundred steps won't stop your shooting. With your deep firm eyes, you can find your enemy hundreds of meters away. Your family is invincible in the forest. Even out of the forest, its profound experience can help your family deal with all kinds of things.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val4.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1338}Pirate Fighter", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SturgiaVagabondOnConsequence), new CharacterCreationApplyFinalEffects(SturgiaVagabondOnApply), new TextObject("{=strTheLandOfSikaMenu1339}Your family has lived on an island far from the mainland for generations, and you rely on plundering merchant ships and coastal cities and villages for a living. Since you were born, you have been instilled with the principle of survival of the fittest by your family. On this remote island, there is a lack of materials, and only continuous plunder can help your family survive.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		CharacterCreationCategory val5 = val.AddMenuCategory(new CharacterCreationOnCondition(AseraiParentsOnCondition));
		val5.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1340}Missionary Confidant", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AseraiTribesmanOnConsequence), new CharacterCreationApplyFinalEffects(AseraiTribesmanOnApply), new TextObject("{=strTheLandOfSikaMenu1341}Missionary Confidant Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val5.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1342}Relic Guard", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Polearm
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AseraiWariorSlaveOnConsequence), new CharacterCreationApplyFinalEffects(AseraiWariorSlaveOnApply), new TextObject("{=strTheLandOfSikaMenu1343}Relic Guard Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val5.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1344}Camel Merchant", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AseraiMerchantOnConsequence), new CharacterCreationApplyFinalEffects(AseraiMerchantOnApply), new TextObject("{=strTheLandOfSikaMenu1345}Camel Merchan Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val5.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1346}Battlefield Counsellor", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.OneHanded
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AseraiOasisFarmerOnConsequence), new CharacterCreationApplyFinalEffects(AseraiOasisFarmerOnApply), new TextObject("{=strTheLandOfSikaMenu1347}Battlefield Counsellor Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val5.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1348}Slave Trader", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Scouting,
			DefaultSkills.Bow
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AseraiBedouinOnConsequence), new CharacterCreationApplyFinalEffects(AseraiBedouinOnApply), new TextObject("{=strTheLandOfSikaMenu1349}Slave Trader Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val5.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1350}Rebels", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.Polearm
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AseraiBackAlleyThugOnConsequence), new CharacterCreationApplyFinalEffects(AseraiBackAlleyThugOnApply), new TextObject("{=strTheLandOfSikaMenu1351}Rebels Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		CharacterCreationCategory val6 = val.AddMenuCategory(new CharacterCreationOnCondition(BattanianParentsOnCondition));
		val6.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1352}Loyal Believer", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.TwoHanded,
			DefaultSkills.Bow
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(BattaniaChieftainsHearthguardOnConsequence), new CharacterCreationApplyFinalEffects(BattaniaChieftainsHearthguardOnApply), new TextObject("{=strTheLandOfSikaMenu1353}Loyal Believer Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val6.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1354}Shamen Elder", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Medicine,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(BattaniaHealerOnConsequence), new CharacterCreationApplyFinalEffects(BattaniaHealerOnApply), new TextObject("{=strTheLandOfSikaMenu1355}Shamen Elder Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val6.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1356}Forest Warrior", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(BattaniaTribesmanOnConsequence), new CharacterCreationApplyFinalEffects(BattaniaTribesmanOnApply), new TextObject("{=strTheLandOfSikaMenu1357}Forest Warrior Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val6.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1358}Beast Killer", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Crafting,
			DefaultSkills.TwoHanded
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(BattaniaSmithOnConsequence), new CharacterCreationApplyFinalEffects(BattaniaSmithOnApply), new TextObject("{=strTheLandOfSikaMenu1359}Beast Killer Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val6.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1360}Greenwood Messenger", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Scouting,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(BattaniaWoodsmanOnConsequence), new CharacterCreationApplyFinalEffects(BattaniaWoodsmanOnApply), new TextObject("{=strTheLandOfSikaMenu1361}Greenwood Messenger Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val6.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1362}Minstrelsy", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(BattaniaBardOnConsequence), new CharacterCreationApplyFinalEffects(BattaniaBardOnApply), new TextObject("{=strTheLandOfSikaMenu1363}Minstrelsy Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		CharacterCreationCategory val7 = val.AddMenuCategory(new CharacterCreationOnCondition(KhuzaitParentsOnCondition));
		val7.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1364}Tribal Leader", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Polearm
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(KhuzaitNoyansKinsmanOnConsequence), new CharacterCreationApplyFinalEffects(KhuzaitNoyansKinsmanOnApply), new TextObject("{=strTheLandOfSikaMenu1365}Tribal Leader Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val7.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1366}Nomadic Merchant", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(KhuzaitMerchantOnConsequence), new CharacterCreationApplyFinalEffects(KhuzaitMerchantOnApply), new TextObject("{=strTheLandOfSikaMenu1367}Nomadic Merchant Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val7.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1368}Horseback Warrior", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Bow,
			DefaultSkills.Riding
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(KhuzaitTribesmanOnConsequence), new CharacterCreationApplyFinalEffects(KhuzaitTribesmanOnApply), new TextObject("{=strTheLandOfSikaMenu1369}Horseback Warrior Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val7.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1370}Steppe Farmer", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Polearm,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(KhuzaitFarmerOnConsequence), new CharacterCreationApplyFinalEffects(KhuzaitFarmerOnApply), new TextObject("{=strTheLandOfSikaMenu1371}Steppe Farmer Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val7.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1372}Animal Whisperer", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Medicine,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(KhuzaitShamanOnConsequence), new CharacterCreationApplyFinalEffects(KhuzaitShamanOnApply), new TextObject("{=strTheLandOfSikaMenu1373}Animal Whispere Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val7.AddCategoryOption(new TextObject("{=strTheLandOfSikaMenu1374}Shepherd", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Scouting,
			DefaultSkills.Riding
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(KhuzaitNomadOnConsequence), new CharacterCreationApplyFinalEffects(KhuzaitNomadOnApply), new TextObject("{=strTheLandOfSikaMenu1375}Shepherd Introduction", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		characterCreation.AddNewMenu(val);
	}

	protected void AddChildhoodMenu(CharacterCreation characterCreation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0029: Expected O, but got Unknown
		//IL_0029: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0181: Expected O, but got Unknown
		//IL_0181: Expected O, but got Unknown
		//IL_0181: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_01f1: Expected O, but got Unknown
		//IL_01f1: Expected O, but got Unknown
		//IL_01f1: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_0261: Expected O, but got Unknown
		//IL_0261: Expected O, but got Unknown
		//IL_0261: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected O, but got Unknown
		//IL_02d1: Expected O, but got Unknown
		//IL_02d1: Expected O, but got Unknown
		//IL_02d1: Expected O, but got Unknown
		CharacterCreationMenu val = new CharacterCreationMenu(new TextObject("{=8Yiwt1z6}Early Childhood", (Dictionary<string, object>)null), new TextObject("{=character_creation_content_16}As a child you were noted for...", (Dictionary<string, object>)null), new CharacterCreationOnInit(ChildhoodOnInit), (MenuTypes)0);
		CharacterCreationCategory val2 = val.AddMenuCategory((CharacterCreationOnCondition)null);
		val2.AddCategoryOption(new TextObject("{=kmM68Qx4}your leadership skills.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Leadership,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SandboxCharacterCreationContent.ChildhoodYourLeadershipSkillsOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.ChildhoodGoodLeadingOnApply), new TextObject("{=FfNwXtii}If the wolf pup gang of your early childhood had an alpha, it was definitely you. All the other kids followed your lead as you decided what to play and where to play, and led them in games and mischief.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=5HXS8HEY}your brawn.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.TwoHanded,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SandboxCharacterCreationContent.ChildhoodYourBrawnOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.ChildhoodGoodAthleticsOnApply), new TextObject("{=YKzuGc54}You were big, and other children looked to have you around in any scrap with children from a neighboring village. You pushed a plough and throw an axe like an adult.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=QrYjPUEf}your attention to detail.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Bow
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SandboxCharacterCreationContent.ChildhoodAttentionToDetailOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.ChildhoodGoodMemoryOnApply), new TextObject("{=JUSHAPnu}You were quick on your feet and attentive to what was going on around you. Usually you could run away from trouble, though you could give a good account of yourself in a fight with other children if cornered.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=Y3UcaX74}your aptitude for numbers.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Engineering,
			DefaultSkills.Trade
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SandboxCharacterCreationContent.ChildhoodAptitudeForNumbersOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.ChildhoodGoodMathOnApply), new TextObject("{=DFidSjIf}Most children around you had only the most rudimentary education, but you lingered after class to study letters and mathematics. You were fascinated by the marketplace - weights and measures, tallies and accounts, the chatter about profits and losses.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=GEYzLuwb}your way with people.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Charm,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SandboxCharacterCreationContent.ChildhoodWayWithPeopleOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.ChildhoodGoodMannersOnApply), new TextObject("{=w2TEQq26}You were always attentive to other people, good at guessing their motivations. You studied how individuals were swayed, and tried out what you learned from adults on your friends.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=MEgLE2kj}your skill with horses.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Medicine
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(SandboxCharacterCreationContent.ChildhoodSkillsWithHorsesOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.ChildhoodAffinityWithAnimalsOnApply), new TextObject("{=ngazFofr}You were always drawn to animals, and spent as much time as possible hanging out in the village stables. You could calm horses, and were sometimes called upon to break in new colts. You learned the basics of veterinary arts, much of which is applicable to humans as well.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		characterCreation.AddNewMenu(val);
	}

	protected void AddEducationMenu(CharacterCreation characterCreation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0024: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Expected O, but got Unknown
		//IL_04fa: Expected O, but got Unknown
		//IL_04fa: Expected O, but got Unknown
		//IL_04fa: Expected O, but got Unknown
		//IL_04fa: Expected O, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected O, but got Unknown
		//IL_0575: Expected O, but got Unknown
		//IL_0575: Expected O, but got Unknown
		//IL_0575: Expected O, but got Unknown
		//IL_0575: Expected O, but got Unknown
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Expected O, but got Unknown
		//IL_05f0: Expected O, but got Unknown
		//IL_05f0: Expected O, but got Unknown
		//IL_05f0: Expected O, but got Unknown
		//IL_05f0: Expected O, but got Unknown
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Expected O, but got Unknown
		//IL_066b: Expected O, but got Unknown
		//IL_066b: Expected O, but got Unknown
		//IL_066b: Expected O, but got Unknown
		//IL_066b: Expected O, but got Unknown
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Expected O, but got Unknown
		//IL_06e6: Expected O, but got Unknown
		//IL_06e6: Expected O, but got Unknown
		//IL_06e6: Expected O, but got Unknown
		//IL_06e6: Expected O, but got Unknown
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Expected O, but got Unknown
		//IL_0761: Expected O, but got Unknown
		//IL_0761: Expected O, but got Unknown
		//IL_0761: Expected O, but got Unknown
		//IL_0761: Expected O, but got Unknown
		CharacterCreationMenu val = new CharacterCreationMenu(new TextObject("{=rcoueCmk}Adolescence", (Dictionary<string, object>)null), _educationIntroductoryText, new CharacterCreationOnInit(EducationOnInit), (MenuTypes)0);
		CharacterCreationCategory val2 = val.AddMenuCategory((CharacterCreationOnCondition)null);
		val2.AddCategoryOption(new TextObject("{=RKVNvimC}herded the sheep.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(RuralAdolescenceOnCondition), new CharacterCreationOnSelect(RuralAdolescenceHerderOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.RuralAdolescenceHerderOnApply), new TextObject("{=KfaqPpbK}You went with other fleet-footed youths to take the villages' sheep, goats or cattle to graze in pastures near the village. You were in charge of chasing down stray beasts, and always kept a big stone on hand to be hurled at lurking predators if necessary.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=bTKiN0hr}worked in the village smithy.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.TwoHanded,
			DefaultSkills.Crafting
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(RuralAdolescenceOnCondition), new CharacterCreationOnSelect(RuralAdolescenceSmithyOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.RuralAdolescenceSmithyOnApply), new TextObject("{=y6j1bJTH}You were apprenticed to the local smith. You learned how to heat and forge metal, hammering for hours at a time until your muscles ached.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=tI8ZLtoA}repaired projects.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Crafting,
			DefaultSkills.Engineering
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(RuralAdolescenceOnCondition), new CharacterCreationOnSelect(RuralAdolescenceRepairmanOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.RuralAdolescenceRepairmanOnApply), new TextObject("{=6LFj919J}You helped dig wells, rethatch houses, and fix broken plows. You learned about the basics of construction, as well as what it takes to keep a farming community prosperous.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=TRwgSLD2}gathered herbs in the wild.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Medicine,
			DefaultSkills.Scouting
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(RuralAdolescenceOnCondition), new CharacterCreationOnSelect(RuralAdolescenceGathererOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.RuralAdolescenceGathererOnApply), new TextObject("{=9ks4u5cH}You were sent by the village healer up into the hills to look for useful medicinal plants. You learned which herbs healed wounds or brought down a fever, and how to find them.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=T7m7ReTq}hunted small game.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Bow,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(RuralAdolescenceOnCondition), new CharacterCreationOnSelect(RuralAdolescenceHunterOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.RuralAdolescenceHunterOnApply), new TextObject("{=RuvSk3QT}You accompanied a local hunter as he went into the wilderness, helping him set up traps and catch small animals.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=qAbMagWq}sold produce at the market.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(RuralAdolescenceOnCondition), new CharacterCreationOnSelect(RuralAdolescenceHelperOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.RuralAdolescenceHelperOnApply), new TextObject("{=DIgsfYfz}You took your family's goods to the nearest town to sell your produce and buy supplies. It was hard work, but you enjoyed the hubbub of the marketplace.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=nOfSqRnI}at the town watch's training ground.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Crossbow,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceWatcherOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceWatcherOnApply), new TextObject("{=qnqdEJOv}You watched the town's watch practice shooting and perfect their plans to defend the walls in case of a siege.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=8a6dnLd2}with the alley gangs.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.OneHanded
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceGangerOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceGangerOnApply), new TextObject("{=1SUTcF0J}The gang leaders who kept watch over the slums of Calradian cities were always in need of poor youth to run messages and back them up in turf wars, while thrill-seeking merchants' sons and daughters sometimes slummed it in their company as well.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=7Hv984Sf}at docks and building sites.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Crafting
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceDockerOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceDockerOnApply), new TextObject("{=bhdkegZ4}All towns had their share of projects that were constantly in need of both skilled and unskilled labor. You learned how hoists and scaffolds were constructed, how planks and stones were hewn and fitted, and other skills.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=kbcwb5TH}in the markets and caravanserais.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanPoorAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceMarketerOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceMarketerOnApply), new TextObject("{=lLJh7WAT}You worked in the marketplace, selling trinkets and drinks to busy shoppers.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=kbcwb5TH}in the markets and caravanserais.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Charm
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanRichAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceMarketerOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceMarketerOnApply), new TextObject("{=rmMcwSn8}You helped your family handle their business affairs, going down to the marketplace to make purchases and oversee the arrival of caravans.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=mfRbx5KE}reading and studying.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Engineering,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanPoorAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceTutorOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceDockerOnApply), new TextObject("{=elQnygal}Your family scraped up the money for a rudimentary schooling and you took full advantage, reading voraciously on history, mathematics, and philosophy and discussing what you read with your tutor and classmates.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=etG87fB7}with your tutor.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Engineering,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanRichAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceTutorOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceDockerOnApply), new TextObject("{=hXl25avg}Your family arranged for a private tutor and you took full advantage, reading voraciously on history, mathematics, and philosophy and discussing what you read with your tutor and classmates.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=FKpLEamz}caring for horses.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Steward
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanRichAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceHorserOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceDockerOnApply), new TextObject("{=Ghz90npw}Your family owned a few horses at the town stables and you took charge of their care. Many evenings you would take them out beyond the walls and gallup through the fields, racing other youth.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=vH7GtuuK}working at the stables.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Steward
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(UrbanPoorAdolescenceOnCondition), new CharacterCreationOnSelect(UrbanAdolescenceHorserOnConsequence), new CharacterCreationApplyFinalEffects(SandboxCharacterCreationContent.UrbanAdolescenceDockerOnApply), new TextObject("{=csUq1RCC}You were employed as a hired hand at the town's stables. The overseers recognized that you had a knack for horses, and you were allowed to exercise them and sometimes even break in new steeds.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		characterCreation.AddNewMenu(val);
	}

	protected void AddYouthMenu(CharacterCreation characterCreation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0024: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00a7: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_0122: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_019d: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_0293: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_030e: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0389: Expected O, but got Unknown
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_0404: Expected O, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_047f: Expected O, but got Unknown
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Expected O, but got Unknown
		//IL_04ef: Expected O, but got Unknown
		//IL_04ef: Expected O, but got Unknown
		//IL_04ef: Expected O, but got Unknown
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Expected O, but got Unknown
		//IL_056a: Expected O, but got Unknown
		//IL_056a: Expected O, but got Unknown
		//IL_056a: Expected O, but got Unknown
		//IL_056a: Expected O, but got Unknown
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Expected O, but got Unknown
		//IL_05e5: Expected O, but got Unknown
		//IL_05e5: Expected O, but got Unknown
		//IL_05e5: Expected O, but got Unknown
		//IL_05e5: Expected O, but got Unknown
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_0660: Expected O, but got Unknown
		//IL_0660: Expected O, but got Unknown
		//IL_0660: Expected O, but got Unknown
		//IL_0660: Expected O, but got Unknown
		CharacterCreationMenu val = new CharacterCreationMenu(new TextObject("{=ok8lSW6M}Youth", (Dictionary<string, object>)null), _youthIntroductoryText, new CharacterCreationOnInit(YouthOnInit), (MenuTypes)0);
		CharacterCreationCategory val2 = val.AddMenuCategory((CharacterCreationOnCondition)null);
		val2.AddCategoryOption(new TextObject("{=CITG915d}joined a commander's staff.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Steward,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthCommanderOnCondition), new CharacterCreationOnSelect(YouthCommanderOnConsequence), new CharacterCreationApplyFinalEffects(YouthCommanderOnApply), new TextObject("{=Ay0G3f7I}Your family arranged for you to be part of the staff of an imperial strategos. You were not given major responsibilities - mostly carrying messages and tending to his horse -- but it did give you a chance to see how campaigns were planned and men were deployed in battle.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=bhE2i6OU}served as a baron's groom.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Steward,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthGroomOnCondition), new CharacterCreationOnSelect(YouthGroomOnConsequence), new CharacterCreationApplyFinalEffects(YouthGroomOnApply), new TextObject("{=iZKtGI6Y}Your family arranged for you to accompany a minor baron of the Vlandian kingdom. You were not given major responsibilities - mostly carrying messages and tending to his horse -- but it did give you a chance to see how campaigns were planned and men were deployed in battle.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=F2bgujPo}were a chieftain's servant.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Steward,
			DefaultSkills.Tactics
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthChieftainOnCondition), new CharacterCreationOnSelect(YouthChieftainOnConsequence), new CharacterCreationApplyFinalEffects(YouthChieftainOnApply), new TextObject("{=7AYJ3SjK}Your family arranged for you to accompany a chieftain of your people. You were not given major responsibilities - mostly carrying messages and tending to his horse -- but it did give you a chance to see how campaigns were planned and men were deployed in battle.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=h2KnarLL}trained with the cavalry.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Polearm
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthCavalryOnCondition), new CharacterCreationOnSelect(YouthCavalryOnConsequence), new CharacterCreationApplyFinalEffects(YouthCavalryOnApply), new TextObject("{=7cHsIMLP}You could never have bought the equipment on your own but you were a good enough rider so that the local lord lent you a horse and equipment. You joined the armored cavalry, training with the lance.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=zsC2t5Hb}trained with the hearth guard.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Polearm
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthHearthGuardOnCondition), new CharacterCreationOnSelect(YouthHearthGuardOnConsequence), new CharacterCreationApplyFinalEffects(YouthHearthGuardOnApply), new TextObject("{=RmbWW6Bm}You were a big and imposing enough youth that the chief's guard allowed you to train alongside them, in preparation to join them some day.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=aTncHUfL}stood guard with the garrisons.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Crossbow,
			DefaultSkills.Engineering
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthGarrisonOnCondition), new CharacterCreationOnSelect(YouthGarrisonOnConsequence), new CharacterCreationApplyFinalEffects(YouthGarrisonOnApply), new TextObject("{=63TAYbkx}Urban troops spend much of their time guarding the town walls. Most of their training was in missile weapons, especially useful during sieges.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=aTncHUfL}stood guard with the garrisons.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Bow,
			DefaultSkills.Engineering
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthOtherGarrisonOnCondition), new CharacterCreationOnSelect(YouthOtherGarrisonOnConsequence), new CharacterCreationApplyFinalEffects(YouthOtherGarrisonOnApply), new TextObject("{=1EkEElZd}Urban troops spend much of their time guarding the town walls. Most of their training was in missile.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=VlXOgIX6}rode with the scouts.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Bow
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthOutridersOnCondition), new CharacterCreationOnSelect(YouthOutridersOnConsequence), new CharacterCreationApplyFinalEffects(YouthOutridersOnApply), new TextObject("{=888lmJqs}All of Calradia's kingdoms recognize the value of good light cavalry and horse archers, and are sure to recruit nomads and borderers with the skills to fulfill those duties. You were a good enough rider that your neighbors pitched in to buy you a small pony and a good bow so that you could fulfill their levy obligations.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=VlXOgIX6}rode with the scouts.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Riding,
			DefaultSkills.Bow
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthOtherOutridersOnCondition), new CharacterCreationOnSelect(YouthOtherOutridersOnConsequence), new CharacterCreationApplyFinalEffects(YouthOtherOutridersOnApply), new TextObject("{=sYuN6hPD}All of Calradia's kingdoms recognize the value of good light cavalry, and are sure to recruit nomads and borderers with the skills to fulfill those duties. You were a good enough rider that your neighbors pitched in to buy you a small pony and a sheaf of javelins so that you could fulfill their levy obligations.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=a8arFSra}trained with the infantry.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Polearm,
			DefaultSkills.OneHanded
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(YouthInfantryOnConsequence), new CharacterCreationApplyFinalEffects(YouthInfantryOnApply), new TextObject("{=afH90aNs}Levy armed with spear and shield, drawn from smallholding farmers, have always been the backbone of most armies of Calradia.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=oMbOIPc9}joined the skirmishers.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Throwing,
			DefaultSkills.OneHanded
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthSkirmisherOnCondition), new CharacterCreationOnSelect(YouthSkirmisherOnConsequence), new CharacterCreationApplyFinalEffects(YouthSkirmisherOnApply), new TextObject("{=bXAg5w19}Younger recruits, or those of a slighter build, or those too poor to buy shield and armor tend to join the skirmishers. Fighting with bow and javelin, they try to stay out of reach of the main enemy forces.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=cDWbwBwI}joined the kern.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Throwing,
			DefaultSkills.OneHanded
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthKernOnCondition), new CharacterCreationOnSelect(YouthKernOnConsequence), new CharacterCreationApplyFinalEffects(YouthKernOnApply), new TextObject("{=tTb28jyU}Many Battanians fight as kern, versatile troops who could both harass the enemy line with their javelins or join in the final screaming charge once it weakened.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=GFUggps8}marched with the camp followers.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Roguery,
			DefaultSkills.Throwing
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(YouthCamperOnCondition), new CharacterCreationOnSelect(YouthCamperOnConsequence), new CharacterCreationApplyFinalEffects(YouthCamperOnApply), new TextObject("{=64rWqBLN}You avoided service with one of the main forces of your realm's armies, but followed instead in the train - the troops' wives, lovers and servants, and those who make their living by caring for, entertaining, or cheating the soldiery.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 0, 0);
		characterCreation.AddNewMenu(val);
	}

	protected void AddAdulthoodMenu(CharacterCreation characterCreation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003a: Expected O, but got Unknown
		//IL_003a: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c3: Expected O, but got Unknown
		//IL_00c3: Expected O, but got Unknown
		//IL_00c3: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_014f: Expected O, but got Unknown
		//IL_014f: Expected O, but got Unknown
		//IL_014f: Expected O, but got Unknown
		//IL_014f: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_01db: Expected O, but got Unknown
		//IL_01db: Expected O, but got Unknown
		//IL_01db: Expected O, but got Unknown
		//IL_01db: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		//IL_0267: Expected O, but got Unknown
		//IL_0267: Expected O, but got Unknown
		//IL_0267: Expected O, but got Unknown
		//IL_0267: Expected O, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_02f3: Expected O, but got Unknown
		//IL_02f3: Expected O, but got Unknown
		//IL_02f3: Expected O, but got Unknown
		//IL_02f3: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Expected O, but got Unknown
		//IL_037f: Expected O, but got Unknown
		//IL_037f: Expected O, but got Unknown
		//IL_037f: Expected O, but got Unknown
		//IL_037f: Expected O, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Expected O, but got Unknown
		//IL_040b: Expected O, but got Unknown
		//IL_040b: Expected O, but got Unknown
		//IL_040b: Expected O, but got Unknown
		//IL_040b: Expected O, but got Unknown
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected O, but got Unknown
		//IL_0486: Expected O, but got Unknown
		//IL_0486: Expected O, but got Unknown
		//IL_0486: Expected O, but got Unknown
		//IL_0486: Expected O, but got Unknown
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected O, but got Unknown
		//IL_0501: Expected O, but got Unknown
		//IL_0501: Expected O, but got Unknown
		//IL_0501: Expected O, but got Unknown
		//IL_0501: Expected O, but got Unknown
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_058c: Expected O, but got Unknown
		//IL_058c: Expected O, but got Unknown
		//IL_058c: Expected O, but got Unknown
		//IL_058c: Expected O, but got Unknown
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Expected O, but got Unknown
		//IL_0617: Expected O, but got Unknown
		//IL_0617: Expected O, but got Unknown
		//IL_0617: Expected O, but got Unknown
		//IL_0617: Expected O, but got Unknown
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Expected O, but got Unknown
		//IL_06af: Expected O, but got Unknown
		//IL_06af: Expected O, but got Unknown
		//IL_06af: Expected O, but got Unknown
		MBTextManager.SetTextVariable("EXP_VALUE", ((CharacterCreationContentBase)this).SkillLevelToAdd);
		CharacterCreationMenu val = new CharacterCreationMenu(new TextObject("{=MafIe9yI}Young Adulthood", (Dictionary<string, object>)null), new TextObject("{=4WYY0X59}Before you set out for a life of adventure, your biggest achievement was...", (Dictionary<string, object>)null), new CharacterCreationOnInit(AccomplishmentOnInit), (MenuTypes)0);
		CharacterCreationCategory val2 = val.AddMenuCategory((CharacterCreationOnCondition)null);
		val2.AddCategoryOption(new TextObject("{=8bwpVpgy}you defeated an enemy in battle.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.OneHanded,
			DefaultSkills.TwoHanded
		}, DefaultCharacterAttributes.Vigor, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AccomplishmentDefeatedEnemyOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentDefeatedEnemyOnApply), new TextObject("{=1IEroJKs}Not everyone who musters for the levy marches to war, and not everyone who goes on campaign sees action. You did both, and you also took down an enemy warrior in direct one-to-one combat, in the full view of your comrades.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Valor }, 1, 20, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=mP3uFbcq}you led a successful manhunt.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Tactics,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentPosseOnConditions), new CharacterCreationOnSelect(AccomplishmentExpeditionOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentExpeditionOnApply), new TextObject("{=4f5xwzX0}When your community needed to organize a posse to pursue horse thieves, you were the obvious choice. You hunted down the raiders, surrounded them and forced their surrender, and took back your stolen property.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Calculating }, 1, 10, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=wfbtS71d}you led a caravan.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Tactics,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentMerchantOnCondition), new CharacterCreationOnSelect(AccomplishmentMerchantOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentExpeditionOnApply), new TextObject("{=joRHKCkm}Your family needed someone trustworthy to take a caravan to a neighboring town. You organized supplies, ensured a constant watch to keep away bandits, and brought it safely to its destination.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Calculating }, 1, 10, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=x1HTX5hq}you saved your village from a flood.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Tactics,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentSavedVillageOnCondition), new CharacterCreationOnSelect(AccomplishmentSavedVillageOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentExpeditionOnApply), new TextObject("{=bWlmGDf3}When a sudden storm caused the local stream to rise suddenly, your neighbors needed quick-thinking leadership. You provided it, directing them to build levees to save their homes.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Calculating }, 1, 10, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=s8PNllPN}you saved your city quarter from a fire.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Tactics,
			DefaultSkills.Leadership
		}, DefaultCharacterAttributes.Cunning, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentSavedStreetOnCondition), new CharacterCreationOnSelect(AccomplishmentSavedStreetOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentExpeditionOnApply), new TextObject("{=ZAGR6PYc}When a sudden blaze broke out in a back alley, your neighbors needed quick-thinking leadership and you provided it. You organized a bucket line to the nearest well, putting the fire out before any homes were lost.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Calculating }, 1, 10, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=xORjDTal}you invested some money in a workshop.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Crafting
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentUrbanOnCondition), new CharacterCreationOnSelect(AccomplishmentWorkshopOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentWorkshopOnApply), new TextObject("{=PyVqDLBu}Your parents didn't give you much money, but they did leave just enough for you to secure a loan against a larger amount to build a small workshop. You paid back what you borrowed, and sold your enterprise for a profit.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Calculating }, 1, 10, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=xKXcqRJI}you invested some money in land.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Trade,
			DefaultSkills.Crafting
		}, DefaultCharacterAttributes.Intelligence, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentRuralOnCondition), new CharacterCreationOnSelect(AccomplishmentWorkshopOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentWorkshopOnApply), new TextObject("{=cbF9jdQo}Your parents didn't give you much money, but they did leave just enough for you to purchase a plot of unused land at the edge of the village. You cleared away rocks and dug an irrigation ditch, raised a few seasons of crops, than sold it for a considerable profit.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Calculating }, 1, 10, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=TbNRtUjb}you hunted a dangerous animal.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Polearm,
			DefaultSkills.Crossbow
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentRuralOnCondition), new CharacterCreationOnSelect(AccomplishmentSiegeHunterOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentSiegeHunterOnApply), new TextObject("{=I3PcdaaL}Wolves, bears are a constant menace to the flocks of northern Calradia, while hyenas and leopards trouble the south. You went with a group of your fellow villagers and fired the missile that brought down the beast.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 5, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=WbHfGCbd}you survived a siege.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Bow,
			DefaultSkills.Crossbow
		}, DefaultCharacterAttributes.Control, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentUrbanOnCondition), new CharacterCreationOnSelect(AccomplishmentSiegeHunterOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentSiegeHunterOnApply), new TextObject("{=FhZPjhli}Your hometown was briefly placed under siege, and you were called to defend the walls. Everyone did their part to repulse the enemy assault, and everyone is justly proud of what they endured.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 5, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=kNXet6Um}you had a famous escapade in town.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Roguery
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentRuralOnCondition), new CharacterCreationOnSelect(AccomplishmentEscapadeOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentEscapadeOnApply), new TextObject("{=DjeAJtix}Maybe it was a love affair, or maybe you cheated at dice, or maybe you just chose your words poorly when drinking with a dangerous crowd. Anyway, on one of your trips into town you got into the kind of trouble from which only a quick tongue or quick feet get you out alive.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Valor }, 1, 5, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=qlOuiKXj}you had a famous escapade.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Athletics,
			DefaultSkills.Roguery
		}, DefaultCharacterAttributes.Endurance, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, new CharacterCreationOnCondition(AccomplishmentUrbanOnCondition), new CharacterCreationOnSelect(AccomplishmentEscapadeOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentEscapadeOnApply), new TextObject("{=lD5Ob3R4}Maybe it was a love affair, or maybe you cheated at dice, or maybe you just chose your words poorly when drinking with a dangerous crowd. Anyway, you got into the kind of trouble from which only a quick tongue or quick feet get you out alive.", (Dictionary<string, object>)null), new List<TraitObject> { DefaultTraits.Valor }, 1, 5, 0, 0, 0);
		val2.AddCategoryOption(new TextObject("{=Yqm0Dics}you treated people well.", (Dictionary<string, object>)null), new List<SkillObject>
		{
			DefaultSkills.Charm,
			DefaultSkills.Steward
		}, DefaultCharacterAttributes.Social, ((CharacterCreationContentBase)this).FocusToAdd, ((CharacterCreationContentBase)this).SkillLevelToAdd, ((CharacterCreationContentBase)this).AttributeLevelToAdd, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(AccomplishmentTreaterOnConsequence), new CharacterCreationApplyFinalEffects(AccomplishmentTreaterOnApply), new TextObject("{=dDmcqTzb}Yours wasn't the kind of reputation that local legends are made of, but it was the kind that wins you respect among those around you. You were consistently fair and honest in your business dealings and helpful to those in trouble. In doing so, you got a sense of what made people tick.", (Dictionary<string, object>)null), new List<TraitObject>
		{
			DefaultTraits.Mercy,
			DefaultTraits.Generosity,
			DefaultTraits.Honor
		}, 1, 5, 0, 0, 0);
		characterCreation.AddNewMenu(val);
	}

	protected void AddAgeSelectionMenu(CharacterCreation characterCreation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003a: Expected O, but got Unknown
		//IL_003a: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0087: Expected O, but got Unknown
		//IL_0087: Expected O, but got Unknown
		//IL_0087: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00cc: Expected O, but got Unknown
		//IL_00cc: Expected O, but got Unknown
		//IL_00cc: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0156: Expected O, but got Unknown
		//IL_0156: Expected O, but got Unknown
		//IL_0156: Expected O, but got Unknown
		MBTextManager.SetTextVariable("EXP_VALUE", ((CharacterCreationContentBase)this).SkillLevelToAdd);
		CharacterCreationMenu val = new CharacterCreationMenu(new TextObject("{=HDFEAYDk}Starting Age", (Dictionary<string, object>)null), new TextObject("{=VlOGrGSn}Your character started off on the adventuring path at the age of...", (Dictionary<string, object>)null), new CharacterCreationOnInit(StartingAgeOnInit), (MenuTypes)0);
		CharacterCreationCategory val2 = val.AddMenuCategory((CharacterCreationOnCondition)null);
		val2.AddCategoryOption(new TextObject("{=!}20", (Dictionary<string, object>)null), new List<SkillObject>(), (CharacterAttribute)null, 0, 0, 0, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(StartingAgeYoungOnConsequence), new CharacterCreationApplyFinalEffects(StartingAgeYoungOnApply), new TextObject("{=2k7adlh7}While lacking experience a bit, you are full with youthful energy, you are fully eager, for the long years of adventuring ahead.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 2, 1);
		val2.AddCategoryOption(new TextObject("{=!}30", (Dictionary<string, object>)null), new List<SkillObject>(), (CharacterAttribute)null, 0, 0, 0, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(StartingAgeAdultOnConsequence), new CharacterCreationApplyFinalEffects(StartingAgeAdultOnApply), new TextObject("{=NUlVFRtK}You are at your prime, You still have some youthful energy but also have a substantial amount of experience under your belt. ", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 4, 2);
		val2.AddCategoryOption(new TextObject("{=!}40", (Dictionary<string, object>)null), new List<SkillObject>(), (CharacterAttribute)null, 0, 0, 0, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(StartingAgeMiddleAgedOnConsequence), new CharacterCreationApplyFinalEffects(StartingAgeMiddleAgedOnApply), new TextObject("{=5MxTYApM}This is the right age for starting off, you have years of experience, and you are old enough for people to respect you and gather under your banner.", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 6, 3);
		val2.AddCategoryOption(new TextObject("{=!}50", (Dictionary<string, object>)null), new List<SkillObject>(), (CharacterAttribute)null, 0, 0, 0, (CharacterCreationOnCondition)null, new CharacterCreationOnSelect(StartingAgeElderlyOnConsequence), new CharacterCreationApplyFinalEffects(StartingAgeElderlyOnApply), new TextObject("{=ePD5Afvy}While you are past your prime, there is still enough time to go on that last big adventure for you. And you have all the experience you need to overcome anything!", (Dictionary<string, object>)null), (List<TraitObject>)null, 0, 0, 0, 8, 4);
		characterCreation.AddNewMenu(val);
	}

	protected void ParentsOnInit(CharacterCreation characterCreation)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		characterCreation.IsPlayerAlone = false;
		characterCreation.HasSecondaryCharacter = false;
		SandboxCharacterCreationContent.ClearMountEntity(characterCreation);
		characterCreation.ClearFaceGenPrefab();
		if (((CharacterCreationContentBase)this).PlayerBodyProperties != ((BasicCharacterObject)CharacterObject.PlayerCharacter).GetBodyProperties(((BasicCharacterObject)CharacterObject.PlayerCharacter).Equipment, -1))
		{
			((CharacterCreationContentBase)this).PlayerBodyProperties = ((BasicCharacterObject)CharacterObject.PlayerCharacter).GetBodyProperties(((BasicCharacterObject)CharacterObject.PlayerCharacter).Equipment, -1);
			BodyProperties playerBodyProperties = ((CharacterCreationContentBase)this).PlayerBodyProperties;
			BodyProperties playerBodyProperties2 = ((CharacterCreationContentBase)this).PlayerBodyProperties;
			FaceGen.GenerateParentKey(((CharacterCreationContentBase)this).PlayerBodyProperties, ((BasicCharacterObject)CharacterObject.PlayerCharacter).Race, ref playerBodyProperties, ref playerBodyProperties2);
			((BodyProperties)(ref playerBodyProperties))._002Ector(new DynamicBodyProperties(33f, 0.3f, 0.2f), ((BodyProperties)(ref playerBodyProperties)).StaticProperties);
			((BodyProperties)(ref playerBodyProperties2))._002Ector(new DynamicBodyProperties(33f, 0.5f, 0.5f), ((BodyProperties)(ref playerBodyProperties2)).StaticProperties);
			((CharacterCreationContentBase)this).MotherFacegenCharacter = new FaceGenChar(playerBodyProperties, ((BasicCharacterObject)CharacterObject.PlayerCharacter).Race, new Equipment(), true, "anim_mother_1");
			((CharacterCreationContentBase)this).FatherFacegenCharacter = new FaceGenChar(playerBodyProperties2, ((BasicCharacterObject)CharacterObject.PlayerCharacter).Race, new Equipment(), false, "anim_father_1");
		}
		characterCreation.ChangeFaceGenChars(new List<FaceGenChar>
		{
			((CharacterCreationContentBase)this).MotherFacegenCharacter,
			((CharacterCreationContentBase)this).FatherFacegenCharacter
		});
		ChangeParentsOutfit(characterCreation);
		ChangeParentsAnimation(characterCreation);
	}

	protected void ChangeParentsOutfit(CharacterCreation characterCreation, string fatherItemId = "", string motherItemId = "", bool isLeftHandItemForFather = true, bool isLeftHandItemForMother = true)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		string text = ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId;
		if (text == "japen")
		{
			text = "empire";
		}
		else if (text == "south")
		{
			text = "battania";
		}
		characterCreation.ClearFaceGenPrefab();
		List<Equipment> list = new List<Equipment>();
		MBEquipmentRoster val = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("mother_char_creation_" + ((CharacterCreationContentBase)this).SelectedParentType + "_" + text);
		Equipment val2 = ((val != null) ? val.DefaultEquipment : null) ?? MBEquipmentRoster.EmptyEquipment;
		MBEquipmentRoster val3 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("father_char_creation_" + ((CharacterCreationContentBase)this).SelectedParentType + "_" + text);
		Equipment val4 = ((val3 != null) ? val3.DefaultEquipment : null) ?? MBEquipmentRoster.EmptyEquipment;
		if (motherItemId != "")
		{
			ItemObject val5 = Game.Current.ObjectManager.GetObject<ItemObject>(motherItemId);
			if (val5 != null)
			{
				val2.AddEquipmentToSlotWithoutAgent((EquipmentIndex)(!isLeftHandItemForMother), new EquipmentElement(val5, (ItemModifier)null, (ItemObject)null, false));
			}
			else
			{
				characterCreation.ChangeCharacterPrefab(motherItemId, isLeftHandItemForMother ? Game.Current.DefaultMonster.MainHandItemBoneIndex : Game.Current.DefaultMonster.OffHandItemBoneIndex);
			}
		}
		if (fatherItemId != "")
		{
			ItemObject val6 = Game.Current.ObjectManager.GetObject<ItemObject>(fatherItemId);
			if (val6 != null)
			{
				val4.AddEquipmentToSlotWithoutAgent((EquipmentIndex)(!isLeftHandItemForFather), new EquipmentElement(val6, (ItemModifier)null, (ItemObject)null, false));
			}
		}
		list.Add(val2);
		list.Add(val4);
		characterCreation.ChangeCharactersEquipment(list);
	}

	protected void ChangeParentsAnimation(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string>
		{
			"anim_mother_" + ((CharacterCreationContentBase)this).SelectedParentType,
			"anim_father_" + ((CharacterCreationContentBase)this).SelectedParentType
		});
	}

	protected void SetParentAndOccupationType(CharacterCreation characterCreation, int parentType, OccupationTypes occupationType, string fatherItemId = "", string motherItemId = "", bool isLeftHandItemForFather = true, bool isLeftHandItemForMother = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((CharacterCreationContentBase)this).SelectedParentType = parentType;
		_familyOccupationType = occupationType;
		characterCreation.ChangeFaceGenChars(new List<FaceGenChar>
		{
			((CharacterCreationContentBase)this).MotherFacegenCharacter,
			((CharacterCreationContentBase)this).FatherFacegenCharacter
		});
		ChangeParentsAnimation(characterCreation);
		ChangeParentsOutfit(characterCreation, fatherItemId, motherItemId, isLeftHandItemForFather, isLeftHandItemForMother);
	}

	protected void EmpireLandlordsRetainerOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 1, (OccupationTypes)2);
	}

	protected void EmpireMerchantOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 2, (OccupationTypes)3);
	}

	protected void EmpireFreeholderOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 3, (OccupationTypes)4);
	}

	protected void EmpireArtisanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 4, (OccupationTypes)0);
	}

	protected void EmpireWoodsmanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 5, (OccupationTypes)5);
	}

	protected void EmpireVagabondOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 6, (OccupationTypes)6);
	}

	protected void EmpireLandlordsRetainerOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void EmpireMerchantOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void EmpireFreeholderOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void EmpireArtisanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void EmpireWoodsmanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void EmpireVagabondOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void VlandiaBaronsRetainerOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 1, (OccupationTypes)2);
	}

	protected void VlandiaMerchantOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 2, (OccupationTypes)3);
	}

	protected void VlandiaYeomanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 3, (OccupationTypes)4);
	}

	protected void VlandiaBlacksmithOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 4, (OccupationTypes)0);
	}

	protected void VlandiaHunterOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 5, (OccupationTypes)5);
	}

	protected void VlandiaMercenaryOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 6, (OccupationTypes)7);
	}

	protected void VlandiaBaronsRetainerOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void VlandiaMerchantOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void VlandiaYeomanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void VlandiaBlacksmithOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void VlandiaHunterOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void VlandiaMercenaryOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void SturgiaBoyarsCompanionOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 1, (OccupationTypes)2);
	}

	protected void SturgiaTraderOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 2, (OccupationTypes)3);
	}

	protected void SturgiaFreemanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 3, (OccupationTypes)4);
	}

	protected void SturgiaArtisanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 4, (OccupationTypes)0);
	}

	protected void SturgiaHunterOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 5, (OccupationTypes)5);
	}

	protected void SturgiaVagabondOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 6, (OccupationTypes)6);
	}

	protected void SturgiaBoyarsCompanionOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void SturgiaTraderOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void SturgiaFreemanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void SturgiaArtisanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void SturgiaHunterOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void SturgiaVagabondOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void AseraiTribesmanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 1, (OccupationTypes)2);
	}

	protected void AseraiWariorSlaveOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 2, (OccupationTypes)7);
	}

	protected void AseraiMerchantOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 3, (OccupationTypes)3);
	}

	protected void AseraiOasisFarmerOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 4, (OccupationTypes)4);
	}

	protected void AseraiBedouinOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 5, (OccupationTypes)8);
	}

	protected void AseraiBackAlleyThugOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 6, (OccupationTypes)0);
	}

	protected void AseraiTribesmanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void AseraiWariorSlaveOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void AseraiMerchantOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void AseraiOasisFarmerOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void AseraiBedouinOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void AseraiBackAlleyThugOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void BattaniaChieftainsHearthguardOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 1, (OccupationTypes)2);
	}

	protected void BattaniaHealerOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 2, (OccupationTypes)9);
	}

	protected void BattaniaTribesmanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 3, (OccupationTypes)4);
	}

	protected void BattaniaSmithOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 4, (OccupationTypes)0);
	}

	protected void BattaniaWoodsmanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 5, (OccupationTypes)5);
	}

	protected void BattaniaBardOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 6, (OccupationTypes)1);
	}

	protected void BattaniaChieftainsHearthguardOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void BattaniaHealerOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void BattaniaTribesmanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void BattaniaSmithOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void BattaniaWoodsmanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void BattaniaBardOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void KhuzaitNoyansKinsmanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 1, (OccupationTypes)2);
	}

	protected void KhuzaitMerchantOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 2, (OccupationTypes)3);
	}

	protected void KhuzaitTribesmanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 3, (OccupationTypes)8);
	}

	protected void KhuzaitFarmerOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 4, (OccupationTypes)4);
	}

	protected void KhuzaitShamanOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 5, (OccupationTypes)9);
	}

	protected void KhuzaitNomadOnConsequence(CharacterCreation characterCreation)
	{
		SetParentAndOccupationType(characterCreation, 6, (OccupationTypes)8);
	}

	protected void KhuzaitNoyansKinsmanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void KhuzaitMerchantOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void KhuzaitTribesmanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void KhuzaitFarmerOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void KhuzaitShamanOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected void KhuzaitNomadOnApply(CharacterCreation characterCreation)
	{
		FinalizeParents();
	}

	protected bool EmpireParentsOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "empire" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "japen";
	}

	protected bool VlandianParentsOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "vlandia";
	}

	protected bool SturgianParentsOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "sturgia" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "battania";
	}

	protected bool AseraiParentsOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "aserai";
	}

	protected bool BattanianParentsOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "south";
	}

	protected bool KhuzaitParentsOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "khuzait";
	}

	protected void FinalizeParents()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		CharacterObject val = Game.Current.ObjectManager.GetObject<CharacterObject>("main_hero_mother");
		CharacterObject val2 = Game.Current.ObjectManager.GetObject<CharacterObject>("main_hero_father");
		Hero heroObject = val.HeroObject;
		BodyProperties bodyProperties = ((CharacterCreationContentBase)this).MotherFacegenCharacter.BodyProperties;
		heroObject.ModifyPlayersFamilyAppearance(((BodyProperties)(ref bodyProperties)).StaticProperties);
		Hero heroObject2 = val2.HeroObject;
		bodyProperties = ((CharacterCreationContentBase)this).FatherFacegenCharacter.BodyProperties;
		heroObject2.ModifyPlayersFamilyAppearance(((BodyProperties)(ref bodyProperties)).StaticProperties);
		Hero heroObject3 = val.HeroObject;
		bodyProperties = ((CharacterCreationContentBase)this).MotherFacegenCharacter.BodyProperties;
		heroObject3.Weight = ((BodyProperties)(ref bodyProperties)).Weight;
		Hero heroObject4 = val.HeroObject;
		bodyProperties = ((CharacterCreationContentBase)this).MotherFacegenCharacter.BodyProperties;
		heroObject4.Build = ((BodyProperties)(ref bodyProperties)).Build;
		Hero heroObject5 = val2.HeroObject;
		bodyProperties = ((CharacterCreationContentBase)this).FatherFacegenCharacter.BodyProperties;
		heroObject5.Weight = ((BodyProperties)(ref bodyProperties)).Weight;
		Hero heroObject6 = val2.HeroObject;
		bodyProperties = ((CharacterCreationContentBase)this).FatherFacegenCharacter.BodyProperties;
		heroObject6.Build = ((BodyProperties)(ref bodyProperties)).Build;
		EquipmentHelper.AssignHeroEquipmentFromEquipment(val.HeroObject, ((CharacterCreationContentBase)this).MotherFacegenCharacter.Equipment);
		EquipmentHelper.AssignHeroEquipmentFromEquipment(val2.HeroObject, ((CharacterCreationContentBase)this).FatherFacegenCharacter.Equipment);
		val.Culture = Hero.MainHero.Culture;
		val2.Culture = Hero.MainHero.Culture;
		StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, (TextObject)null, false);
		TextObject val3 = GameTexts.FindText("str_player_father_name", ((MBObjectBase)Hero.MainHero.Culture).StringId);
		val2.HeroObject.SetName(val3, val3);
		TextObject val4 = new TextObject("{=XmvaRfLM}{PLAYER_FATHER.NAME} was the father of {PLAYER.LINK}. He was slain when raiders attacked the inn at which his family was staying.", (Dictionary<string, object>)null);
		StringHelpers.SetCharacterProperties("PLAYER_FATHER", val2, val4, false);
		val2.HeroObject.EncyclopediaText = val4;
		TextObject val5 = GameTexts.FindText("str_player_mother_name", ((MBObjectBase)Hero.MainHero.Culture).StringId);
		val.HeroObject.SetName(val5, val5);
		TextObject val6 = new TextObject("{=hrhvEWP8}{PLAYER_MOTHER.NAME} was the mother of {PLAYER.LINK}. She was slain when raiders attacked the inn at which her family was staying.", (Dictionary<string, object>)null);
		StringHelpers.SetCharacterProperties("PLAYER_MOTHER", val, val6, false);
		val.HeroObject.EncyclopediaText = val6;
		val.HeroObject.UpdateHomeSettlement();
		val2.HeroObject.UpdateHomeSettlement();
		val.HeroObject.HasMet = true;
		val2.HeroObject.HasMet = true;
	}

	protected static List<FaceGenChar> ChangePlayerFaceWithAge(float age, string actionName = "act_childhood_schooled")
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		List<FaceGenChar> list = new List<FaceGenChar>();
		BodyProperties bodyProperties = ((BasicCharacterObject)CharacterObject.PlayerCharacter).GetBodyProperties(((BasicCharacterObject)CharacterObject.PlayerCharacter).Equipment, -1);
		bodyProperties = FaceGen.GetBodyPropertiesWithAge(ref bodyProperties, age);
		list.Add(new FaceGenChar(bodyProperties, ((BasicCharacterObject)CharacterObject.PlayerCharacter).Race, new Equipment(), ((BasicCharacterObject)CharacterObject.PlayerCharacter).IsFemale, actionName));
		return list;
	}

	protected Equipment ChangePlayerOutfit(CharacterCreation characterCreation, string outfit)
	{
		List<Equipment> list = new List<Equipment>();
		MBEquipmentRoster val = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(outfit);
		Equipment val2 = ((val != null) ? val.DefaultEquipment : null);
		if (val2 == null)
		{
			Debug.FailedAssert("item shouldn't be null! Check this!", "C:\\Develop\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CharacterCreationContent\\SandboxCharacterCreationContent.cs", "ChangePlayerOutfit", 1039);
			val2 = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("player_char_creation_default").DefaultEquipment;
		}
		list.Add(val2);
		characterCreation.ChangeCharactersEquipment(list);
		return val2;
	}

	protected static void ChangePlayerMount(CharacterCreation characterCreation, Hero hero)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		if (((BasicCharacterObject)hero.CharacterObject).HasMount())
		{
			EquipmentElement val = ((BasicCharacterObject)hero.CharacterObject).Equipment[(EquipmentIndex)10];
			MountCreationKey randomMountKey = MountCreationKey.GetRandomMountKey(((EquipmentElement)(ref val)).Item, ((BasicCharacterObject)hero.CharacterObject).GetMountKeySeed());
			val = ((BasicCharacterObject)hero.CharacterObject).Equipment[(EquipmentIndex)10];
			ItemObject item = ((EquipmentElement)(ref val)).Item;
			val = ((BasicCharacterObject)hero.CharacterObject).Equipment[(EquipmentIndex)11];
			FaceGenMount faceGenMount = new FaceGenMount(randomMountKey, item, ((EquipmentElement)(ref val)).Item, "act_horse_stand_1");
			characterCreation.SetFaceGenMount(faceGenMount);
		}
	}

	protected static void ClearMountEntity(CharacterCreation characterCreation)
	{
		characterCreation.ClearFaceGenMounts();
	}

	protected void ChildhoodOnInit(CharacterCreation characterCreation)
	{
		string text = ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId;
		if (text == "japen")
		{
			text = "empire";
		}
		else if (text == "south")
		{
			text = "battania";
		}
		characterCreation.IsPlayerAlone = true;
		characterCreation.HasSecondaryCharacter = false;
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge((float)((CharacterCreationContentBase)this).ChildhoodAge, "act_childhood_schooled"));
		string text2 = "player_char_creation_childhood_age_" + text + "_" + ((CharacterCreationContentBase)this).SelectedParentType;
		text2 += (Hero.MainHero.IsFemale ? "_f" : "_m");
		ChangePlayerOutfit(characterCreation, text2);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_schooled" });
		SandboxCharacterCreationContent.ClearMountEntity(characterCreation);
	}

	protected static void ChildhoodYourLeadershipSkillsOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_leader" });
	}

	protected static void ChildhoodYourBrawnOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_athlete" });
	}

	protected static void ChildhoodAttentionToDetailOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_memory" });
	}

	protected static void ChildhoodAptitudeForNumbersOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_numbers" });
	}

	protected static void ChildhoodWayWithPeopleOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_manners" });
	}

	protected static void ChildhoodSkillsWithHorsesOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_animals" });
	}

	protected static void ChildhoodGoodLeadingOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void ChildhoodGoodAthleticsOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void ChildhoodGoodMemoryOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void ChildhoodGoodMathOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void ChildhoodGoodMannersOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void ChildhoodAffinityWithAnimalsOnApply(CharacterCreation characterCreation)
	{
	}

	protected void EducationOnInit(CharacterCreation characterCreation)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		string text = ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId;
		if (text == "japen")
		{
			text = "empire";
		}
		else if (text == "south")
		{
			text = "battania";
		}
		characterCreation.IsPlayerAlone = true;
		characterCreation.HasSecondaryCharacter = false;
		characterCreation.ClearFaceGenPrefab();
		TextObject val = new TextObject("{=WYvnWcXQ}Like all village children you helped out in the fields. You also...", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=DsCkf6Pb}Growing up, you spent most of your time...", (Dictionary<string, object>)null);
		_educationIntroductoryText.SetTextVariable("EDUCATION_INTRO", RuralType() ? val : val2);
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge((float)((CharacterCreationContentBase)this).EducationAge, "act_childhood_schooled"));
		string text2 = "player_char_creation_education_age_" + text + "_" + ((CharacterCreationContentBase)this).SelectedParentType;
		text2 += (Hero.MainHero.IsFemale ? "_f" : "_m");
		ChangePlayerOutfit(characterCreation, text2);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_schooled" });
		SandboxCharacterCreationContent.ClearMountEntity(characterCreation);
	}

	protected bool RuralType()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		return (int)_familyOccupationType == 2 || (int)_familyOccupationType == 4 || (int)_familyOccupationType == 5 || (int)_familyOccupationType == 1 || (int)_familyOccupationType == 8 || (int)_familyOccupationType == 6 || (int)_familyOccupationType == 9 || (int)_familyOccupationType == 0;
	}

	protected bool RichParents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		return (int)_familyOccupationType == 2 || (int)_familyOccupationType == 3;
	}

	protected bool RuralAdolescenceOnCondition()
	{
		return RuralType();
	}

	protected bool UrbanAdolescenceOnCondition()
	{
		return !RuralType();
	}

	protected bool UrbanRichAdolescenceOnCondition()
	{
		return !RuralType() && RichParents();
	}

	protected bool UrbanPoorAdolescenceOnCondition()
	{
		return !RuralType() && !RichParents();
	}

	protected void RefreshPropsAndClothing(CharacterCreation characterCreation, bool isChildhoodStage, string itemId, bool isLeftHand, string secondItemId = "")
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		string text = ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId;
		if (text == "japen")
		{
			text = "empire";
		}
		else if (text == "south")
		{
			text = "battania";
		}
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ClearCharactersEquipment();
		string text2 = (isChildhoodStage ? ("player_char_creation_childhood_age_" + text + "_" + ((CharacterCreationContentBase)this).SelectedParentType) : ("player_char_creation_education_age_" + text + "_" + ((CharacterCreationContentBase)this).SelectedParentType));
		text2 += (Hero.MainHero.IsFemale ? "_f" : "_m");
		Equipment val = ChangePlayerOutfit(characterCreation, text2).Clone(false);
		if (Game.Current.ObjectManager.GetObject<ItemObject>(itemId) != null)
		{
			ItemObject val2 = Game.Current.ObjectManager.GetObject<ItemObject>(itemId);
			val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)(!isLeftHand), new EquipmentElement(val2, (ItemModifier)null, (ItemObject)null, false));
			if (secondItemId != "")
			{
				val2 = Game.Current.ObjectManager.GetObject<ItemObject>(secondItemId);
				val.AddEquipmentToSlotWithoutAgent((EquipmentIndex)(isLeftHand ? 1 : 0), new EquipmentElement(val2, (ItemModifier)null, (ItemObject)null, false));
			}
		}
		else
		{
			characterCreation.ChangeCharacterPrefab(itemId, isLeftHand ? Game.Current.DefaultMonster.MainHandItemBoneIndex : Game.Current.DefaultMonster.OffHandItemBoneIndex);
		}
		characterCreation.ChangeCharactersEquipment(new List<Equipment> { val });
	}

	protected void RuralAdolescenceHerderOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_streets" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "carry_bostaff_rogue1", isLeftHand: true);
	}

	protected void RuralAdolescenceSmithyOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_militia" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "peasant_hammer_1_t1", isLeftHand: true);
	}

	protected void RuralAdolescenceRepairmanOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_grit" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "carry_hammer", isLeftHand: true);
	}

	protected void RuralAdolescenceGathererOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_peddlers" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "_to_carry_bd_basket_a", isLeftHand: true);
	}

	protected void RuralAdolescenceHunterOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_sharp" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "composite_bow", isLeftHand: true);
	}

	protected void RuralAdolescenceHelperOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_peddlers_2" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "_to_carry_bd_fabric_c", isLeftHand: true);
	}

	protected void UrbanAdolescenceWatcherOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_fox" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "", isLeftHand: true);
	}

	protected void UrbanAdolescenceMarketerOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_manners" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "", isLeftHand: true);
	}

	protected void UrbanAdolescenceGangerOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_athlete" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "", isLeftHand: true);
	}

	protected void UrbanAdolescenceDockerOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_peddlers" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "_to_carry_bd_basket_a", isLeftHand: true);
	}

	protected void UrbanAdolescenceHorserOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_peddlers_2" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "_to_carry_bd_fabric_c", isLeftHand: true);
	}

	protected void UrbanAdolescenceTutorOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_book" });
		RefreshPropsAndClothing(characterCreation, isChildhoodStage: false, "character_creation_notebook", isLeftHand: false);
	}

	protected static void RuralAdolescenceHerderOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void RuralAdolescenceSmithyOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void RuralAdolescenceRepairmanOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void RuralAdolescenceGathererOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void RuralAdolescenceHunterOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void RuralAdolescenceHelperOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void UrbanAdolescenceWatcherOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void UrbanAdolescenceMarketerOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void UrbanAdolescenceGangerOnApply(CharacterCreation characterCreation)
	{
	}

	protected static void UrbanAdolescenceDockerOnApply(CharacterCreation characterCreation)
	{
	}

	protected void YouthOnInit(CharacterCreation characterCreation)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		characterCreation.IsPlayerAlone = true;
		characterCreation.HasSecondaryCharacter = false;
		characterCreation.ClearFaceGenPrefab();
		TextObject val = new TextObject("{=F7OO5SAa}As a youngster growing up in Calradia, war was never too far away. You...", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=5kbeAC7k}In wartorn Calradia, especially in frontier or tribal areas, some women as well as men learn to fight from an early age. You...", (Dictionary<string, object>)null);
		_youthIntroductoryText.SetTextVariable("YOUTH_INTRO", ((BasicCharacterObject)CharacterObject.PlayerCharacter).IsFemale ? val2 : val);
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge((float)((CharacterCreationContentBase)this).YouthAge, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_schooled" });
		if (((CharacterCreationContentBase)this).SelectedTitleType < 1 || ((CharacterCreationContentBase)this).SelectedTitleType > 10)
		{
			((CharacterCreationContentBase)this).SelectedTitleType = 1;
		}
		RefreshPlayerAppearance(characterCreation);
	}

	protected void RefreshPlayerAppearance(CharacterCreation characterCreation)
	{
		string text = ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId;
		if (text == "japen")
		{
			text = "empire";
		}
		else if (text == "south")
		{
			text = "battania";
		}
		string text2 = "player_char_creation_" + text + "_" + ((CharacterCreationContentBase)this).SelectedTitleType;
		text2 += (Hero.MainHero.IsFemale ? "_f" : "_m");
		ChangePlayerOutfit(characterCreation, text2);
		ApplyEquipments(characterCreation);
	}

	protected bool YouthCommanderOnCondition()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "empire" && (int)_familyOccupationType == 2;
	}

	protected void YouthCommanderOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthGroomOnCondition()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "vlandia" && (int)_familyOccupationType == 2;
	}

	protected void YouthCommanderOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 10;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_decisive" });
	}

	protected void YouthGroomOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 10;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_sharp" });
	}

	protected void YouthChieftainOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 10;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_ready" });
	}

	protected void YouthCavalryOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 9;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_apprentice" });
	}

	protected void YouthHearthGuardOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 9;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_athlete" });
	}

	protected void YouthOutridersOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 2;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_gracious" });
	}

	protected void YouthOtherOutridersOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 2;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_gracious" });
	}

	protected void YouthInfantryOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 3;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_fierce" });
	}

	protected void YouthSkirmisherOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 4;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_fox" });
	}

	protected void YouthGarrisonOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 1;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_vibrant" });
	}

	protected void YouthOtherGarrisonOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 1;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_sharp" });
	}

	protected void YouthKernOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 8;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_apprentice" });
	}

	protected void YouthCamperOnConsequence(CharacterCreation characterCreation)
	{
		((CharacterCreationContentBase)this).SelectedTitleType = 5;
		RefreshPlayerAppearance(characterCreation);
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_militia" });
	}

	protected void YouthGroomOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthChieftainOnCondition()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		return (((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "battania" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "khuzait") && (int)_familyOccupationType == 2;
	}

	protected void YouthChieftainOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthCavalryOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "empire" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "khuzait" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "aserai" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "vlandia";
	}

	protected void YouthCavalryOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthHearthGuardOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "sturgia" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "battania";
	}

	protected void YouthHearthGuardOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthOutridersOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "empire" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "khuzait";
	}

	protected void YouthOutridersOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthOtherOutridersOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId != "empire" && ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId != "khuzait";
	}

	protected void YouthOtherOutridersOnApply(CharacterCreation characterCreation)
	{
	}

	protected void YouthInfantryOnApply(CharacterCreation characterCreation)
	{
	}

	protected void YouthSkirmisherOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthGarrisonOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "empire" || ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "vlandia";
	}

	protected void YouthGarrisonOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthOtherGarrisonOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId != "empire" && ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId != "vlandia";
	}

	protected void YouthOtherGarrisonOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthSkirmisherOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId != "battania";
	}

	protected bool YouthKernOnCondition()
	{
		return ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId == "battania";
	}

	protected void YouthKernOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool YouthCamperOnCondition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (int)_familyOccupationType != 2;
	}

	protected void YouthCamperOnApply(CharacterCreation characterCreation)
	{
	}

	protected void AccomplishmentOnInit(CharacterCreation characterCreation)
	{
		characterCreation.IsPlayerAlone = true;
		characterCreation.HasSecondaryCharacter = false;
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge((float)((CharacterCreationContentBase)this).AccomplishmentAge, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_schooled" });
		RefreshPlayerAppearance(characterCreation);
	}

	protected void AccomplishmentDefeatedEnemyOnApply(CharacterCreation characterCreation)
	{
	}

	protected void AccomplishmentExpeditionOnApply(CharacterCreation characterCreation)
	{
	}

	protected bool AccomplishmentRuralOnCondition()
	{
		return RuralType();
	}

	protected bool AccomplishmentMerchantOnCondition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (int)_familyOccupationType == 3;
	}

	protected bool AccomplishmentPosseOnConditions()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		return (int)_familyOccupationType == 2 || (int)_familyOccupationType == 8 || (int)_familyOccupationType == 7;
	}

	protected bool AccomplishmentSavedVillageOnCondition()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		return RuralType() && (int)_familyOccupationType != 2 && (int)_familyOccupationType != 8;
	}

	protected bool AccomplishmentSavedStreetOnCondition()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		return !RuralType() && (int)_familyOccupationType != 3 && (int)_familyOccupationType != 7;
	}

	protected bool AccomplishmentUrbanOnCondition()
	{
		return !RuralType();
	}

	protected void AccomplishmentWorkshopOnApply(CharacterCreation characterCreation)
	{
	}

	protected void AccomplishmentSiegeHunterOnApply(CharacterCreation characterCreation)
	{
	}

	protected void AccomplishmentEscapadeOnApply(CharacterCreation characterCreation)
	{
	}

	protected void AccomplishmentTreaterOnApply(CharacterCreation characterCreation)
	{
	}

	protected void AccomplishmentDefeatedEnemyOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_athlete" });
	}

	protected void AccomplishmentExpeditionOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_gracious" });
	}

	protected void AccomplishmentMerchantOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_ready" });
	}

	protected void AccomplishmentSavedVillageOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_vibrant" });
	}

	protected void AccomplishmentSavedStreetOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_vibrant" });
	}

	protected void AccomplishmentWorkshopOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_decisive" });
	}

	protected void AccomplishmentSiegeHunterOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_tough" });
	}

	protected void AccomplishmentEscapadeOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_clever" });
	}

	protected void AccomplishmentTreaterOnConsequence(CharacterCreation characterCreation)
	{
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_manners" });
	}

	protected void StartingAgeOnInit(CharacterCreation characterCreation)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		characterCreation.IsPlayerAlone = true;
		characterCreation.HasSecondaryCharacter = false;
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge((float)_startingAge, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_schooled" });
		RefreshPlayerAppearance(characterCreation);
	}

	protected void StartingAgeYoungOnConsequence(CharacterCreation characterCreation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge(20f, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_focus" });
		RefreshPlayerAppearance(characterCreation);
		_startingAge = (SandboxAgeOptions)20;
		SetHeroAge(20f);
	}

	protected void StartingAgeAdultOnConsequence(CharacterCreation characterCreation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge(30f, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_ready" });
		RefreshPlayerAppearance(characterCreation);
		_startingAge = (SandboxAgeOptions)30;
		SetHeroAge(30f);
	}

	protected void StartingAgeMiddleAgedOnConsequence(CharacterCreation characterCreation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge(40f, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_sharp" });
		RefreshPlayerAppearance(characterCreation);
		_startingAge = (SandboxAgeOptions)40;
		SetHeroAge(40f);
	}

	protected void StartingAgeElderlyOnConsequence(CharacterCreation characterCreation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		characterCreation.ClearFaceGenPrefab();
		characterCreation.ChangeFaceGenChars(SandboxCharacterCreationContent.ChangePlayerFaceWithAge(50f, "act_childhood_schooled"));
		characterCreation.ChangeCharsAnimation(new List<string> { "act_childhood_tough" });
		RefreshPlayerAppearance(characterCreation);
		_startingAge = (SandboxAgeOptions)50;
		SetHeroAge(50f);
	}

	protected void StartingAgeYoungOnApply(CharacterCreation characterCreation)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_startingAge = (SandboxAgeOptions)20;
	}

	protected void StartingAgeAdultOnApply(CharacterCreation characterCreation)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_startingAge = (SandboxAgeOptions)30;
	}

	protected void StartingAgeMiddleAgedOnApply(CharacterCreation characterCreation)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_startingAge = (SandboxAgeOptions)40;
	}

	protected void StartingAgeElderlyOnApply(CharacterCreation characterCreation)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_startingAge = (SandboxAgeOptions)50;
	}

	protected void ApplyEquipments(CharacterCreation characterCreation)
	{
		string text = ((MBObjectBase)((CharacterCreationContentBase)this).GetSelectedCulture()).StringId;
		if (text == "japen")
		{
			text = "empire";
		}
		else if (text == "south")
		{
			text = "battania";
		}
		SandboxCharacterCreationContent.ClearMountEntity(characterCreation);
		string text2 = "player_char_creation_" + text + "_" + ((CharacterCreationContentBase)this).SelectedTitleType;
		text2 += (Hero.MainHero.IsFemale ? "_f" : "_m");
		MBEquipmentRoster val = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(text2);
		((CharacterCreationContentBase)this).PlayerStartEquipment = ((val != null) ? val.DefaultEquipment : null) ?? MBEquipmentRoster.EmptyEquipment;
		((CharacterCreationContentBase)this).PlayerCivilianEquipment = ((val != null) ? MBEquipmentRosterExtensions.GetCivilianEquipments(val).FirstOrDefault() : null) ?? MBEquipmentRoster.EmptyEquipment;
		if (((CharacterCreationContentBase)this).PlayerStartEquipment != null && ((CharacterCreationContentBase)this).PlayerCivilianEquipment != null)
		{
			((BasicCharacterObject)CharacterObject.PlayerCharacter).Equipment.FillFrom(((CharacterCreationContentBase)this).PlayerStartEquipment, true);
			CharacterObject.PlayerCharacter.FirstCivilianEquipment.FillFrom(((CharacterCreationContentBase)this).PlayerCivilianEquipment, true);
		}
		SandboxCharacterCreationContent.ChangePlayerMount(characterCreation, Hero.MainHero);
	}

	protected void SetHeroAge(float age)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Hero.MainHero.SetBirthDay(CampaignTime.YearsFromNow(0f - age));
	}
}
