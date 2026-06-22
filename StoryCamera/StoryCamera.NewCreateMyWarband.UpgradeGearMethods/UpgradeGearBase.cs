using StoryCamera.NewCreateMyWarband.DataStructure;
using StoryCamera.NewCreateMyWarband.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace StoryCamera.NewCreateMyWarband.UpgradeGearMethods;

public abstract class UpgradeGearBase
{
	public abstract EquipmentPriceMultiple EquipmentPriceMultiple { get; set; }

	public abstract int EquipmentPriceBase { get; set; }

	public abstract CreateMyWarbandBaseVM createMyWarbandBaseVM { get; set; }

	public abstract void UpgradeGear(EquipmentIndex equipmentType, CharacterObject characterObject1, int EquipmentPriceBase, EquipmentPriceMultiple equipmentPriceMultiple, CreateMyWarbandBaseVM createMyWarbandBaseVM);
}
