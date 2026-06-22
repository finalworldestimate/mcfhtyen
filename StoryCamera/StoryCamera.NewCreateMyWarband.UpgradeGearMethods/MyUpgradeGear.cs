using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using StoryCamera.NewCreateMyWarband.DataStructure;
using StoryCamera.NewCreateMyWarband.ViewModels;
using StoryCamera.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewCreateMyWarband.UpgradeGearMethods;

public class MyUpgradeGear : UpgradeGearBase
{
	public List<int> updateSlots;

	public List<InquiryElement> inquiryElements = new List<InquiryElement>();

	public EquipmentIndex equipmentType;

	public List<Equipment> list;

	public override EquipmentPriceMultiple EquipmentPriceMultiple { get; set; }

	public override int EquipmentPriceBase { get; set; }

	public override CreateMyWarbandBaseVM createMyWarbandBaseVM { get; set; }

	public override void UpgradeGear(EquipmentIndex equipmentType, CharacterObject characterObject1, int EquipmentPriceBase, EquipmentPriceMultiple equipmentPriceMultiple, CreateMyWarbandBaseVM createMyWarbandBaseVM)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		TextObject val = new TextObject("{=strCustomTroopSystemVM034}Nothing", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM035}Please select the equipment to be changed.", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strCustomTroopSystemVM036}Next Step", (Dictionary<string, object>)null);
		EquipmentPriceMultiple = equipmentPriceMultiple;
		this.EquipmentPriceBase = EquipmentPriceBase;
		this.createMyWarbandBaseVM = createMyWarbandBaseVM;
		inquiryElements = new List<InquiryElement>();
		CharacterObject characterObject2 = characterObject1;
		list = ((IEnumerable<Equipment>)((BasicCharacterObject)characterObject2).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
		this.equipmentType = equipmentType;
		for (int num = 0; num < list.Count; num++)
		{
			List<InquiryElement> obj = inquiryElements;
			object obj2 = num;
			string text = (num + 1).ToString();
			EquipmentElement val4 = list[num][equipmentType];
			string text2;
			if (((EquipmentElement)(ref val4)).Item != null)
			{
				val4 = list[num][equipmentType];
				text2 = ((object)((EquipmentElement)(ref val4)).Item.Name).ToString();
			}
			else
			{
				text2 = ((object)val).ToString();
			}
			string text3 = text + " : " + text2;
			val4 = list[num][equipmentType];
			ImageIdentifier val5;
			if (((EquipmentElement)(ref val4)).Item != null)
			{
				val4 = list[num][equipmentType];
				val5 = new ImageIdentifier(((EquipmentElement)(ref val4)).Item, "");
			}
			else
			{
				val5 = new ImageIdentifier((ImageIdentifierType)0);
			}
			obj.Add(new InquiryElement(obj2, text3, val5));
		}
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(((object)val2).ToString(), "", inquiryElements, true, list.Count, ((object)val3).ToString(), (string)null, (Action<List<InquiryElement>>)delegate(List<InquiryElement> args)
		{
			if (args == null || args.Any())
			{
				InformationManager.HideInquiry();
				updateSlots = new List<int>();
				foreach (InquiryElement arg in args)
				{
					updateSlots.Add((int)arg.Identifier);
				}
				SubModule.ExecuteActionOnNextTick(delegate
				{
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					EquipmentClassification(equipmentType, characterObject2);
				});
			}
		}, (Action<List<InquiryElement>>)null, ""), false, false);
	}

	public void EquipmentClassification(EquipmentIndex equipmentType, CharacterObject characterObject1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected I4, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected O, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Expected O, but got Unknown
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected O, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected O, but got Unknown
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected O, but got Unknown
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected O, but got Unknown
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Expected O, but got Unknown
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected O, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected O, but got Unknown
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected O, but got Unknown
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Expected O, but got Unknown
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected O, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Expected O, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected O, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Expected O, but got Unknown
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Expected O, but got Unknown
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Expected O, but got Unknown
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Expected O, but got Unknown
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected O, but got Unknown
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Expected O, but got Unknown
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected O, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected O, but got Unknown
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Expected O, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Expected O, but got Unknown
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Expected O, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Expected O, but got Unknown
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Expected O, but got Unknown
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Expected O, but got Unknown
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Expected O, but got Unknown
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected O, but got Unknown
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Expected O, but got Unknown
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Expected O, but got Unknown
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected O, but got Unknown
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Expected O, but got Unknown
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Expected O, but got Unknown
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Expected O, but got Unknown
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Expected O, but got Unknown
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Expected O, but got Unknown
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Expected O, but got Unknown
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Expected O, but got Unknown
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Expected O, but got Unknown
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Expected O, but got Unknown
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Expected O, but got Unknown
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Expected O, but got Unknown
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Expected O, but got Unknown
		TextObject val = new TextObject("{=baHmYsx3}Two Handed Weapon", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=iFg5N7r3}One Handed Weapon", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=haax8kMa}Polearm", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=MW8rlyfL}Thrown", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=Jd0Kq9lD}Shield", (Dictionary<string, object>)null);
		TextObject val6 = new TextObject("{=5rj7xQE4}Bow", (Dictionary<string, object>)null);
		TextObject val7 = new TextObject("{=TTWL7RLe}Crossbow", (Dictionary<string, object>)null);
		TextObject val8 = new TextObject("{=gFtu0j4T}Arrows", (Dictionary<string, object>)null);
		TextObject val9 = new TextObject("{=wrbea2oa}Bolts", (Dictionary<string, object>)null);
		TextObject val10 = new TextObject("{=bg6x6Hbv}Helm", (Dictionary<string, object>)null);
		TextObject val11 = new TextObject("{=ahiBhAqU}Armor", (Dictionary<string, object>)null);
		TextObject val12 = new TextObject("{=Xx9EbSwG}Boot", (Dictionary<string, object>)null);
		TextObject val13 = new TextObject("{=3ZRTekjS}Glove", (Dictionary<string, object>)null);
		TextObject val14 = new TextObject("{=QAv3upYr}Cloak", (Dictionary<string, object>)null);
		TextObject val15 = new TextObject("{=mountnoun}Mount", (Dictionary<string, object>)null);
		TextObject val16 = new TextObject("{=0GZ19XHb}Harness", (Dictionary<string, object>)null);
		TextObject val17 = new TextObject("{=strCustomTroopSystemVM053}Select Type Of Equipment", (Dictionary<string, object>)null);
		TextObject val18 = new TextObject("{=strCustomTroopSystemVM036}Next Step", (Dictionary<string, object>)null);
		List<InquiryElement> list = new List<InquiryElement>();
		CharacterObject val19 = characterObject1;
		EquipmentIndex val20 = equipmentType;
		EquipmentIndex val21 = val20;
		switch ((int)val21)
		{
		case 0:
			list.Add(new InquiryElement((object)(ItemTypeEnum)3, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)2, ((object)val2).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)4, ((object)val3).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)10, ((object)val4).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)7, ((object)val5).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)8, ((object)val6).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)9, ((object)val7).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)5, ((object)val8).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)6, ((object)val9).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 1:
			list.Add(new InquiryElement((object)(ItemTypeEnum)3, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)2, ((object)val2).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)4, ((object)val3).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)10, ((object)val4).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)7, ((object)val5).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)8, ((object)val6).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)9, ((object)val7).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)5, ((object)val8).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)6, ((object)val9).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 2:
			list.Add(new InquiryElement((object)(ItemTypeEnum)3, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)2, ((object)val2).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)4, ((object)val3).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)10, ((object)val4).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)7, ((object)val5).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)8, ((object)val6).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)9, ((object)val7).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)5, ((object)val8).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)6, ((object)val9).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 3:
			list.Add(new InquiryElement((object)(ItemTypeEnum)3, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)2, ((object)val2).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)4, ((object)val3).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)10, ((object)val4).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)7, ((object)val5).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)8, ((object)val6).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)9, ((object)val7).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)5, ((object)val8).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			list.Add(new InquiryElement((object)(ItemTypeEnum)6, ((object)val9).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 5:
			list.Add(new InquiryElement((object)(ItemTypeEnum)12, ((object)val10).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 6:
			list.Add(new InquiryElement((object)(ItemTypeEnum)13, ((object)val11).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 7:
			list.Add(new InquiryElement((object)(ItemTypeEnum)14, ((object)val12).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 8:
			list.Add(new InquiryElement((object)(ItemTypeEnum)15, ((object)val13).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 9:
			list.Add(new InquiryElement((object)(ItemTypeEnum)22, ((object)val14).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 10:
			list.Add(new InquiryElement((object)(ItemTypeEnum)1, ((object)val15).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		case 11:
			list.Add(new InquiryElement((object)(ItemTypeEnum)23, ((object)val16).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
			break;
		}
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(((object)val17).ToString(), "", list, true, 1, ((object)val18).ToString(), (string)null, (Action<List<InquiryElement>>)delegate(List<InquiryElement> args)
		{
			if (args != null)
			{
				SubModule.ExecuteActionOnNextTick(delegate
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					UpgradeGear2(equipmentType, characterObject1, args.Select((InquiryElement element) => element.Identifier as ItemTypeEnum?).First());
				});
			}
		}, (Action<List<InquiryElement>>)null, ""), false, false);
	}

	public void UpgradeGear2(EquipmentIndex equipmentType, CharacterObject characterObject1, ItemTypeEnum? itemTypeEnum)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected I4, but got Unknown
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Expected O, but got Unknown
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Expected O, but got Unknown
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Expected O, but got Unknown
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Expected O, but got Unknown
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Expected O, but got Unknown
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Expected O, but got Unknown
		//IL_0d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Expected O, but got Unknown
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Expected O, but got Unknown
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Expected O, but got Unknown
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Expected O, but got Unknown
		//IL_0d44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4e: Expected O, but got Unknown
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Expected O, but got Unknown
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d70: Expected O, but got Unknown
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Expected O, but got Unknown
		//IL_0d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Expected O, but got Unknown
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc7: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected I4, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected I4, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Expected O, but got Unknown
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Expected O, but got Unknown
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Expected O, but got Unknown
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected O, but got Unknown
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Expected O, but got Unknown
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Expected O, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Expected O, but got Unknown
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Expected O, but got Unknown
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected O, but got Unknown
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Expected O, but got Unknown
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected O, but got Unknown
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Expected O, but got Unknown
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Expected O, but got Unknown
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Expected O, but got Unknown
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Expected O, but got Unknown
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Expected O, but got Unknown
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Expected O, but got Unknown
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Expected O, but got Unknown
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Expected O, but got Unknown
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Expected O, but got Unknown
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Expected O, but got Unknown
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Expected O, but got Unknown
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Expected O, but got Unknown
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Expected O, but got Unknown
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Expected O, but got Unknown
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Expected O, but got Unknown
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Expected O, but got Unknown
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Expected O, but got Unknown
		//IL_0bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Expected O, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Expected O, but got Unknown
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Expected O, but got Unknown
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa4: Expected O, but got Unknown
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Expected O, but got Unknown
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected O, but got Unknown
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bca: Expected O, but got Unknown
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcf: Expected O, but got Unknown
		//IL_0b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Expected O, but got Unknown
		//IL_0b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b27: Expected O, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected O, but got Unknown
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected O, but got Unknown
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Expected O, but got Unknown
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Expected O, but got Unknown
		List<InquiryElement> list = new List<InquiryElement>();
		CharacterObject character = characterObject1;
		TextObject val = new TextObject("{=strCustomTroopSystemVM034}Nothing", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strCustomTroopSystemVM054}Two Handed Sword", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strCustomTroopSystemVM055}Two Handed Axe", (Dictionary<string, object>)null);
		list.Add(new InquiryElement((object)null, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
		foreach (ItemObject objectType in MBObjectManager.Instance.GetObjectTypeList<ItemObject>())
		{
			bool flag;
			if (objectType.PrimaryWeapon != null && ((object)GameTexts.FindText("str_inventory_weapon", ((int)objectType.PrimaryWeapon.WeaponClass).ToString())).ToString() == ((object)val2).ToString())
			{
				flag = objectType.PrimaryWeapon != null && itemTypeEnum == (ItemTypeEnum?)WeaponComponentData.GetItemTypeFromWeaponClass(objectType.PrimaryWeapon.WeaponClass) && !objectType.NotMerchandise;
			}
			else if (objectType.PrimaryWeapon != null && ((object)GameTexts.FindText("str_inventory_weapon", ((int)objectType.PrimaryWeapon.WeaponClass).ToString())).ToString() == ((object)val3).ToString())
			{
				flag = false;
				if (itemTypeEnum == (ItemTypeEnum?)3 && objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.TwoHandedWeapon)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
			}
			else
			{
				flag = itemTypeEnum == (ItemTypeEnum?)objectType.Type && (QueryCanCustomTroopUse.CanCustomTroopUse(objectType) || !objectType.NotMerchandise);
			}
			if (!flag)
			{
				continue;
			}
			ItemTypeEnum itemType = objectType.ItemType;
			ItemTypeEnum val4 = itemType;
			EquipmentElement val5;
			switch (val4 - 1)
			{
			case 0:
				if (objectType.Value > EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Horse)
				{
					break;
				}
				val5 = character.FirstBattleEquipment[11];
				if (((EquipmentElement)(ref val5)).Item == null)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
					break;
				}
				val5 = character.FirstBattleEquipment[11];
				if (((MBObjectBase)((EquipmentElement)(ref val5)).Item).StringId.Contains("camel"))
				{
					if (((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
					{
						list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
					}
					break;
				}
				val5 = character.FirstBattleEquipment[11];
				if (!((MBObjectBase)((EquipmentElement)(ref val5)).Item).StringId.Contains("camel"))
				{
					if (!((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
					{
						list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
					}
				}
				else
				{
					list.Add(new InquiryElement((object)null, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
				}
				break;
			case 2:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.TwoHandedWeapon)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 1:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.OneHandedWeapon)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 3:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Polearm)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 4:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Arrows)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 5:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Bolts)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 6:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Shield)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 7:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Bow)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 8:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Crossbow)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 9:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Thrown)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 11:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.HeadArmor)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 12:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.BodyArmor)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 13:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.LegArmor)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 14:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.HandArmor)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 21:
				if (objectType.Value <= EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.Cape)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				}
				break;
			case 22:
				if (objectType.Value > EquipmentPriceBase * EquipmentPriceMultiple.equipmentPriceMultipleStruct.HorseHarness)
				{
					break;
				}
				val5 = character.FirstBattleEquipment[10];
				if (((EquipmentElement)(ref val5)).Item == null)
				{
					list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
					break;
				}
				val5 = character.FirstBattleEquipment[10];
				if (((MBObjectBase)((EquipmentElement)(ref val5)).Item).StringId.Contains("camel"))
				{
					if (((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
					{
						list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
					}
					break;
				}
				val5 = character.FirstBattleEquipment[10];
				if (!((MBObjectBase)((EquipmentElement)(ref val5)).Item).StringId.Contains("camel"))
				{
					if (!((MBObjectBase)objectType).StringId.ToString().Contains("camel"))
					{
						list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
					}
				}
				else
				{
					list.Add(new InquiryElement((object)null, ((object)val).ToString(), new ImageIdentifier((ImageIdentifierType)0)));
				}
				break;
			default:
				list.Add(new InquiryElement((object)objectType, ((object)objectType.Name).ToString(), new ImageIdentifier(objectType, ""), true, GetHint(objectType)));
				break;
			case 10:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
				break;
			}
		}
		List<InquiryElement> list2 = new List<InquiryElement>();
		list2 = list.Where((InquiryElement s) => s.Identifier == null).ToList();
		if (list2.Count() != list.Count())
		{
			list.Sort(Compare);
		}
		int num1 = 0;
		string num2 = "";
		TextObject val6 = new TextObject("{=strCustomTroopSystemVM056}Choose New ", (Dictionary<string, object>)null);
		TextObject val7 = new TextObject("{=strCustomTroopSystemVM057}Next Step", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM058 = new TextObject("{=strCustomTroopSystemVM058}No equipment,", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM59 = new TextObject("{=strCustomTroopSystemVM059}Confirm whether to replace with new equipment", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM60 = new TextObject("{=strCustomTroopSystemVM060}Form:", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM61 = new TextObject("{=strCustomTroopSystemVM061}To:", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM62 = new TextObject("{=strCustomTroopSystemVM062}{newline}The team equipment replacement cost is:", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM63 = new TextObject("{=strCustomTroopSystemVM063}dinar", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM64 = new TextObject("{=strCustomTroopSystemVM064}Done", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM65 = new TextObject("{=strCustomTroopSystemVM065}Cancel", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM66 = new TextObject("{=strCustomTroopSystemVM066}Successfully replaced,", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM67 = new TextObject("{=strCustomTroopSystemVM067}Remaining money:", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM68 = new TextObject("{=strCustomTroopSystemVM068}You don't have enough money to replace new equipment,", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM69 = new TextObject("{=strCustomTroopSystemVM069}Stop Replace Equipment", (Dictionary<string, object>)null);
		TextObject strCustomTroopSystemVM70 = new TextObject("{=strCustomTroopSystemVM070}Successfully Replaced", (Dictionary<string, object>)null);
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(((object)val6).ToString(), "", list, true, 1, ((object)val7).ToString(), (string)null, (Action<List<InquiryElement>>)delegate(List<InquiryElement> args)
		{
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Expected O, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			if (args == null || args.Any())
			{
				InformationManager.HideInquiry();
				ItemObject item2 = args.Select(delegate(InquiryElement element)
				{
					object identifier = element.Identifier;
					return (ItemObject)((identifier is ItemObject) ? identifier : null);
				}).First();
				if (item2 != null)
				{
					EquipmentElement val8 = this.list[0][equipmentType];
					int num3;
					if (((EquipmentElement)(ref val8)).Item == null)
					{
						num3 = -item2.Value;
					}
					else
					{
						val8 = this.list[0][equipmentType];
						num3 = ((EquipmentElement)(ref val8)).Item.Value - item2.Value;
					}
					num1 = num3 / 100;
					val8 = this.list[0][equipmentType];
					string text;
					if (((EquipmentElement)(ref val8)).Item == null)
					{
						text = ((object)strCustomTroopSystemVM058).ToString();
					}
					else
					{
						val8 = this.list[0][equipmentType];
						text = ((object)((EquipmentElement)(ref val8)).Item.Name).ToString();
					}
					num2 = text;
					SubModule.ExecuteActionOnNextTick(delegate
					{
						//IL_010b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0117: Expected O, but got Unknown
						InformationManager.ShowInquiry(new InquiryData(((object)strCustomTroopSystemVM59).ToString(), ((object)strCustomTroopSystemVM60).ToString() + num2 + ((object)strCustomTroopSystemVM61).ToString() + ((object)item2.Name)?.ToString() + ((object)strCustomTroopSystemVM62).ToString() + MobileParty.MainParty.MemberRoster.GetTroopCount(character) * num1 + ((object)strCustomTroopSystemVM63).ToString(), true, true, ((object)strCustomTroopSystemVM64).ToString(), ((object)strCustomTroopSystemVM65).ToString(), (Action)delegate
						{
							//IL_0126: Unknown result type (might be due to invalid IL or missing references)
							//IL_0137: Expected O, but got Unknown
							//IL_004c: Unknown result type (might be due to invalid IL or missing references)
							//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
							//IL_00e9: Expected O, but got Unknown
							if (Hero.MainHero.Gold > MobileParty.MainParty.MemberRoster.GetTroopCount(character) * num1)
							{
								UpgradeGearFinalize(equipmentType, item2, character);
								Hero mainHero = Hero.MainHero;
								mainHero.Gold += MobileParty.MainParty.MemberRoster.GetTroopCount(character) * num1;
								MBInformationManager.AddQuickInformation(new TextObject(((object)strCustomTroopSystemVM66).ToString() + ((object)strCustomTroopSystemVM67).ToString() + Hero.MainHero.Gold, (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
							}
							else
							{
								MBInformationManager.AddQuickInformation(new TextObject(((object)strCustomTroopSystemVM68).ToString() + ((object)strCustomTroopSystemVM67).ToString() + Hero.MainHero.Gold, (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
							}
						}, (Action)delegate
						{
							//IL_000d: Unknown result type (might be due to invalid IL or missing references)
							//IL_001e: Expected O, but got Unknown
							MBInformationManager.AddQuickInformation(new TextObject(((object)strCustomTroopSystemVM69).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
						}, "", 0f, (Action)null), false, false);
					});
				}
				else
				{
					UpgradeGearFinalize(equipmentType, item2, character);
					MBInformationManager.AddQuickInformation(new TextObject(((object)strCustomTroopSystemVM70).ToString(), (Dictionary<string, object>)null), 0, (BasicCharacterObject)null, "");
				}
			}
		}, (Action<List<InquiryElement>>)null, ""), false, false);
	}

	private void ChangeUnitEquipment(int slot, CharacterObject character, ItemObject item, int set, bool isCivilian = false)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		List<Equipment> list = ((IEnumerable<Equipment>)((BasicCharacterObject)character).AllEquipments).Where((Equipment x) => x.IsCivilian).ToList();
		List<Equipment> list2 = ((IEnumerable<Equipment>)((BasicCharacterObject)character).AllEquipments).Where((Equipment x) => !x.IsCivilian).ToList();
		EquipmentElement val = ((item == null) ? default(EquipmentElement) : new EquipmentElement(item, (ItemModifier)null, (ItemObject)null, false));
		if (isCivilian)
		{
			list[set][slot] = val;
		}
		else
		{
			list2[set][slot] = val;
		}
		list2.AddRange(list);
		UpdateSelectedUnitEquipment(character, list2);
	}

	private void UpdateSelectedUnitEquipment(CharacterObject character, List<Equipment> equipments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		MBEquipmentRoster val = new MBEquipmentRoster();
		((FieldInfo)GetInstanceField<MBEquipmentRoster>(val, "_equipments")).SetValue(val, equipments);
		((FieldInfo)GetInstanceField<BasicCharacterObject>((BasicCharacterObject)(object)character, "_equipmentRoster")).SetValue(character, val);
		((BasicCharacterObject)character).InitializeEquipmentsOnLoad((BasicCharacterObject)(object)character);
	}

	internal object GetInstanceField<T>(T instance, string fieldName)
	{
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		return typeof(T).GetField(fieldName, bindingAttr);
	}

	private void UpgradeGearFinalize(EquipmentIndex equipmentIndex, ItemObject item, CharacterObject characterObject1)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		foreach (int updateSlot in updateSlots)
		{
			ChangeUnitEquipment((int)equipmentIndex, characterObject1, item, updateSlot);
		}
		update(characterObject1);
	}

	public void update(CharacterObject characterObject1, bool refresh = true)
	{
		SetDefaultGroup(characterObject1);
		if (refresh)
		{
			createMyWarbandBaseVM.Updata();
		}
	}

	private bool isRanged(CharacterObject character)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		for (int i = 0; i < 4; i++)
		{
			EquipmentElement val = ((BasicCharacterObject)character).Equipment[i];
			ItemObject item = ((EquipmentElement)(ref val)).Item;
			if (item != null && ((int)item.ItemType == 8 || (int)item.ItemType == 9))
			{
				return true;
			}
		}
		return false;
	}

	public void SetDefaultGroup(CharacterObject characterObject1)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		EquipmentElement val;
		if (isRanged(characterObject1))
		{
			val = ((BasicCharacterObject)characterObject1).Equipment[10];
			if (((EquipmentElement)(ref val)).Item != null)
			{
				typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)3, null);
				((BasicCharacterObject)characterObject1).DefaultFormationGroup = 3;
				Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", true);
				Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", true);
				return;
			}
		}
		val = ((BasicCharacterObject)characterObject1).Equipment[10];
		if (((EquipmentElement)(ref val)).Item != null)
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)2, null);
			((BasicCharacterObject)characterObject1).DefaultFormationGroup = 2;
			Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", true);
			Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", false);
		}
		else if (isRanged(characterObject1))
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)1, null);
			((BasicCharacterObject)characterObject1).DefaultFormationGroup = 1;
			Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", false);
			Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", true);
		}
		else
		{
			typeof(CharacterObject).GetProperty("DefaultFormationClass").SetValue(characterObject1, (object)(FormationClass)0, null);
			((BasicCharacterObject)characterObject1).DefaultFormationGroup = 0;
			Invoke.SetFieldNotPublicPro(characterObject1, "_isMounted", false);
			Invoke.SetFieldNotPublicPro(characterObject1, "_isRanged", false);
		}
	}

	private int Compare(InquiryElement x, InquiryElement y)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		bool flag = x == null || x.Identifier == null;
		int result = 0;
		if (flag)
		{
			result = -1;
		}
		else if (y == null || y.Identifier == null)
		{
			result = 1;
		}
		else if ((!((ItemObject)x.Identifier).IsCraftedByPlayer || !((ItemObject)y.Identifier).IsCraftedByPlayer) && (((ItemObject)x.Identifier).IsCraftedByPlayer || ((ItemObject)y.Identifier).IsCraftedByPlayer))
		{
			result = (((ItemObject)x.Identifier).IsCraftedByPlayer ? 1 : (((ItemObject)y.Identifier).IsCraftedByPlayer ? (-1) : 0));
		}
		else if (((ItemObject)x.Identifier).Value > ((ItemObject)y.Identifier).Value)
		{
			result = 1;
		}
		else if (((ItemObject)x.Identifier).Value < ((ItemObject)y.Identifier).Value)
		{
			result = -1;
		}
		else if (((ItemObject)x.Identifier).Value == ((ItemObject)y.Identifier).Value)
		{
			result = string.Compare(((object)((ItemObject)x.Identifier).Name).ToString(), ((object)((ItemObject)y.Identifier).Name).ToString());
		}
		return result;
	}

	private List<ItemTypeEnum> getRequiredItemType(EquipmentIndex equipmentIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Invalid comparison between Unknown and I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		List<ItemTypeEnum> list = new List<ItemTypeEnum>();
		if ((int)equipmentIndex == 0 || (int)equipmentIndex == 1 || (int)equipmentIndex == 2 || (int)equipmentIndex == 3)
		{
			list.Add((ItemTypeEnum)5);
			list.Add((ItemTypeEnum)6);
			list.Add((ItemTypeEnum)8);
			list.Add((ItemTypeEnum)18);
			list.Add((ItemTypeEnum)9);
			list.Add((ItemTypeEnum)17);
			list.Add((ItemTypeEnum)2);
			list.Add((ItemTypeEnum)16);
			list.Add((ItemTypeEnum)4);
			list.Add((ItemTypeEnum)7);
			list.Add((ItemTypeEnum)10);
			list.Add((ItemTypeEnum)3);
		}
		else if ((int)equipmentIndex == 5)
		{
			list.Add((ItemTypeEnum)12);
		}
		else if ((int)equipmentIndex == 9)
		{
			list.Add((ItemTypeEnum)22);
		}
		else if ((int)equipmentIndex == 6)
		{
			list.Add((ItemTypeEnum)13);
		}
		else if ((int)equipmentIndex == 8)
		{
			list.Add((ItemTypeEnum)15);
		}
		else if ((int)equipmentIndex == 7)
		{
			list.Add((ItemTypeEnum)14);
		}
		else if ((int)equipmentIndex == 10)
		{
			list.Add((ItemTypeEnum)1);
		}
		else if ((int)equipmentIndex == 11)
		{
			list.Add((ItemTypeEnum)23);
		}
		return list;
	}

	private string GetHint(ItemObject item)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected I4, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Expected I4, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected I4, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Invalid comparison between Unknown and I4
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Invalid comparison between Unknown and I4
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Invalid comparison between Unknown and I4
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Invalid comparison between Unknown and I4
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Invalid comparison between Unknown and I4
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Invalid comparison between Unknown and I4
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Invalid comparison between Unknown and I4
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Invalid comparison between Unknown and I4
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Invalid comparison between Unknown and I4
		string text = "";
		text = text + ((object)item.Name).ToString() + "\n";
		string text2 = text;
		string text3 = "str_inventory_type_";
		text = text + "{=4Dd2xgPm}Weight:" + item.Weight + "\n";
		if (item.HasArmorComponent)
		{
			if (Campaign.Current != null)
			{
				text = text + "{=US7UmBbt}Armor Tier : " + (item.Tier + 1) + "\n";
			}
			if (item.ArmorComponent.HeadArmor != 0)
			{
				text = text + "{=O3dhjtOS}Head Armor : " + item.ArmorComponent.HeadArmor + "\n";
			}
			if (item.ArmorComponent.BodyArmor != 0)
			{
				text = (((int)item.Type != 23) ? (text + "{=HkfY3Ds5}Body Armor : " + item.ArmorComponent.BodyArmor + "\n") : (text + "{=kftE5nvv}Horse Armor : " + item.ArmorComponent.BodyArmor + "\n"));
			}
			if (item.ArmorComponent.ArmArmor != 0)
			{
				text = text + "{=kx7q8ybD}Arm Armor : " + item.ArmorComponent.ArmArmor + "\n";
			}
			if (item.ArmorComponent.LegArmor != 0)
			{
				text = text + "{=eIws123Z}Leg Armor: " + item.ArmorComponent.LegArmor + "\n";
			}
		}
		else if (item.WeaponComponent != null && item.Weapons.Count > 0)
		{
			WeaponComponentData val = item.Weapons[0];
			string text4 = text;
			string text5 = "{=zMMqgxb1}Type : ";
			text = text4 + text5 + ((object)GameTexts.FindText("str_inventory_weapon", ((int)item.PrimaryWeapon.WeaponClass).ToString()))?.ToString() + "\n";
			text = text + "{=hn9TPqhK}Weapon Tier : " + (item.Tier + 1) + "\n";
			ItemTypeEnum itemTypeFromWeaponClass = WeaponComponentData.GetItemTypeFromWeaponClass(item.PrimaryWeapon.WeaponClass);
			if ((int)itemTypeFromWeaponClass == 2 || (int)itemTypeFromWeaponClass == 3 || (int)itemTypeFromWeaponClass == 4)
			{
				if ((int)val.SwingDamageType != -1)
				{
					text = text + "{=sVZaIPoQ}Swing Speed : " + item.WeaponComponent.Weapons[0].SwingSpeed + "\n";
					text = text + "{=QeToaiLt}Swing Damage : " + item.WeaponComponent.Weapons[0].SwingDamage + "\n";
				}
				if ((int)val.ThrustDamageType != -1)
				{
					text = text + "{=4uMWNDoi}Thrust Speed : " + item.WeaponComponent.Weapons[0].ThrustSpeed + "\n";
					text = text + "{=dO95yR9b}Thrust Damage : " + item.WeaponComponent.Weapons[0].ThrustDamage + "\n";
				}
			}
			if ((int)itemTypeFromWeaponClass == 10)
			{
				text = text + "{=ZcybPatO}Weapon Length : " + item.WeaponComponent.Weapons[0].WeaponLength + "\n";
				text = text + "{=s31DnnAf}Damage : " + item.WeaponComponent.Weapons[0].MissileDamage + "\n";
				text = text + "{=bAqDnkaT}Missile Speed : " + item.WeaponComponent.Weapons[0].MissileSpeed + "\n";
				text = text + "{=TAnabTdy}Accuracy : " + item.WeaponComponent.Weapons[0].Accuracy + "\n";
				text = text + "{=twtbH1zv}Stack Amount : " + WeaponComponentDataExtensions.GetModifiedStackCount(item.WeaponComponent.Weapons[0], (ItemModifier)null) + "\n";
			}
			if ((int)itemTypeFromWeaponClass == 7)
			{
				text = text + "{=6GSXsdeX}Speed : " + item.WeaponComponent.Weapons[0].SwingSpeed + "\n";
				text = text + "{=oBbiVeKE}Hit Points: " + WeaponComponentDataExtensions.GetModifiedMaximumHitPoints(item.WeaponComponent.Weapons[0], (ItemModifier)null) + "\n";
			}
			if ((int)itemTypeFromWeaponClass == 8 || (int)itemTypeFromWeaponClass == 9)
			{
				text = text + "{=6GSXsdeX}Speed : " + item.WeaponComponent.Weapons[0].SwingSpeed + "\n";
				text = text + "{=s31DnnAf}Damage : " + item.WeaponComponent.Weapons[0].ThrustDamage + "\n";
				text = text + "{=TAnabTdy}Accuracy : " + item.WeaponComponent.Weapons[0].Accuracy + "\n";
				text = text + "{=bAqDnkaT}Missile Speed : " + item.WeaponComponent.Weapons[0].MissileSpeed + "\n";
			}
			if (val.IsAmmo)
			{
				text = text + "{=TAnabTdy}Accuracy : " + item.WeaponComponent.Weapons[0].Accuracy + "\n";
				text = text + "{=s31DnnAf}Damage : " + item.WeaponComponent.Weapons[0].ThrustDamage + "\n";
				return text + "{=twtbH1zv}Stack Amount : " + WeaponComponentDataExtensions.GetModifiedStackCount(item.WeaponComponent.Weapons[0], (ItemModifier)null) + "\n";
			}
		}
		else if (item.HasHorseComponent && item.HorseComponent.IsMount)
		{
			text = text + "{=8BlMRMiR}Horse Tier : " + (item.Tier + 1) + "\n";
			text = text + "{=Mfbc4rQR}Charge Damage : " + item.HorseComponent.ChargeDamage + "\n";
			text = text + "{=6GSXsdeX}Speed : " + item.HorseComponent.Speed + "\n";
			text = text + "{=rg7OuWS2}Maneuver : " + item.HorseComponent.Maneuver + "\n";
			text = text + "{=oBbiVeKE}Hit Points: " + item.HorseComponent.HitPoints + "\n";
			return text + "{=ZUgoQ1Ws}Horse Type : " + ((object)((MBObjectBase)item.ItemCategory).GetName()).ToString() + "\n";
		}
		return text;
	}
}
