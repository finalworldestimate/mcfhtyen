namespace StoryCamera.NewCreateMyWarband.DataStructure;

public struct EquipmentPriceMultiple
{
	public struct EquipmentPriceMultipleStruct
	{
		public int Horse { get; set; }

		public int OneHandedWeapon { get; set; }

		public int TwoHandedWeapon { get; set; }

		public int Polearm { get; set; }

		public int Arrows { get; set; }

		public int Bolts { get; set; }

		public int Shield { get; set; }

		public int Bow { get; set; }

		public int Crossbow { get; set; }

		public int Thrown { get; set; }

		public int Goods { get; set; }

		public int HeadArmor { get; set; }

		public int BodyArmor { get; set; }

		public int LegArmor { get; set; }

		public int HandArmor { get; set; }

		public int Pistol { get; set; }

		public int Musket { get; set; }

		public int Bullets { get; set; }

		public int Animal { get; set; }

		public int Book { get; set; }

		public int ChestArmor { get; set; }

		public int Cape { get; set; }

		public int HorseHarness { get; set; }
	}

	public EquipmentPriceMultipleStruct equipmentPriceMultipleStruct { get; set; }

	public EquipmentPriceMultiple(int Thrown, int Horse, int OneHandedWeapon, int TwoHandedWeapon, int Polearm, int Arrows, int Bolts, int Shield, int Bow, int Crossbow, int HeadArmor, int BodyArmor, int LegArmor, int HandArmor, int Cape, int HorseHarness)
	{
		equipmentPriceMultipleStruct = new EquipmentPriceMultipleStruct
		{
			Horse = Horse,
			OneHandedWeapon = OneHandedWeapon,
			TwoHandedWeapon = TwoHandedWeapon,
			Polearm = Polearm,
			Thrown = Thrown,
			Arrows = Arrows,
			Bolts = Bolts,
			Shield = Shield,
			Bow = Bow,
			Crossbow = Crossbow,
			HeadArmor = HeadArmor,
			BodyArmor = BodyArmor,
			LegArmor = LegArmor,
			HandArmor = HandArmor,
			Cape = Cape,
			HorseHarness = HorseHarness
		};
	}
}
