using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.HarmonyChanges;

[HarmonyPatch(typeof(CharacterCreationCultureStageVM))]
public class CustomCharacterCreationCultureStageVM
{
	[HarmonyPostfix]
	[HarmonyPatch("InitializePlayersFaceKeyAccordingToCultureSelection")]
	public static void InitializePlayersFaceKeyAccordingToCultureSelection_Postfix(CharacterCreationCultureVM selectedCulture)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		string text = "<BodyProperties version='4' age='22.43' weight='0.7269' build='0.5478'  key='0013900300A030098875777699667864699987897AB9A88764487686887338470098B603095668960000000000000000000000000000000000000000273410C2'  />";
		string text2 = "<BodyProperties version='4' age='22.43' weight='0.429' build='0.5633'  key='000200040000108879978A567767A778B56B8662557596777443DA49948BA6860088660308A7B7A500000000000000000000000000000000000000003D1C8102'  />";
		string text3 = "<BodyProperties version='4' age='22.43' weight='0.446' build='0.4028'  key='001ED40B0000000441693867A68BC27A73A978A29D78378686B88327656584530076760307437285000000000000000000000000000000000000000008EC3082'  />";
		string text4 = "<BodyProperties version='4' age='22.43' weight='0.3812' build='0.4028'  key='0029EC0B0000191267735767768A747776A978958978578786B88547656585560076660307677585000000000000000000000000000000000000000008FC7002'  />";
		string text5 = "<BodyProperties version='4' age='22.43' weight='0.6157' build='0.5'  key='0015F80B0000218EB8726FD69B6D641AD36988376BCD346C825A397538898868006796030636723700000000000000000000000000000000000000003EC42002'  />";
		string text6 = "<BodyProperties version='4' age='22.43' weight='0.5602' build='0.5'  key='000AC0030000234379766556677AA766A55A9876878696777664AA59848996A6009786030997A79700000000000000000000000000000000000000003D246002'  />";
		string text7 = "<BodyProperties version='4' age='22.43' weight='0.3349' build='0.4244'  key='00343406800016D3A87A68958B569946787879727A8897687AA95588946939A90066560306A47672000000000000000000000000000000000000000032BC0082'  />";
		string text8 = "<BodyProperties version='4' age='22.43' weight='0.6157' build='0.5'  key='0020F80B0000228EB9756A86996B65678337885949AB576C825A397535555568005796030516776700000000000000000000000000000000000000003EB41002'  />";
		string text9 = ((((MBObjectBase)selectedCulture.Culture).StringId == "aserai") ? text4 : ((((MBObjectBase)selectedCulture.Culture).StringId == "khuzait") ? text5 : ((((MBObjectBase)selectedCulture.Culture).StringId == "vlandia") ? text : ((((MBObjectBase)selectedCulture.Culture).StringId == "sturgia") ? text2 : ((((MBObjectBase)selectedCulture.Culture).StringId == "battania") ? text6 : ((((MBObjectBase)selectedCulture.Culture).StringId == "empire") ? text3 : ((((MBObjectBase)selectedCulture.Culture).StringId == "south") ? text7 : ((!(((MBObjectBase)selectedCulture.Culture).StringId == "japen")) ? text3 : text8))))))));
		BodyProperties val = default(BodyProperties);
		if (BodyProperties.FromString(text9, ref val))
		{
			((BasicCharacterObject)CharacterObject.PlayerCharacter).UpdatePlayerCharacterBodyProperties(val, ((BasicCharacterObject)CharacterObject.PlayerCharacter).Race, ((BasicCharacterObject)CharacterObject.PlayerCharacter).IsFemale);
		}
		CharacterObject.PlayerCharacter.Culture = selectedCulture.Culture;
	}
}
