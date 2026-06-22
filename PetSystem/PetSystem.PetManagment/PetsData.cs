using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;

namespace PetSystem.PetManagment;

public class PetsData
{
	public static PetsData PlayerPet;

	[SaveableField(11)]
	public List<PetsData> AllPets = new List<PetsData>();

	[SaveableProperty(1)]
	public string Name { get; set; }

	[SaveableProperty(2)]
	public ItemObject PetItemObject { get; set; }

	[SaveableProperty(3)]
	public int Level { get; set; }

	[SaveableProperty(5)]
	public int Healthy { get; set; }

	[SaveableProperty(6)]
	public float PetHunger { get; set; }

	[SaveableProperty(7)]
	public float PetWater { get; set; }

	[SaveableProperty(8)]
	public float PetMood { get; set; }

	[SaveableProperty(9)]
	public float PetFidelity { get; set; }

	[SaveableProperty(10)]
	public float PetTraining { get; set; }

	[SaveableProperty(12)]
	public int PetBaseGrade { get; set; }

	[SaveableProperty(13)]
	public int PetTrainGrade { get; set; }

	[SaveableProperty(14)]
	public bool AutoAdministration { get; set; } = true;

	[SaveableProperty(15)]
	public bool AutoAdministration2 { get; set; } = false;

	public PetsData()
	{
	}

	public PetsData(string name, ItemObject itemObject, int level)
	{
		Name = name;
		PetItemObject = itemObject;
		Level = level;
		Healthy = 100;
		PetHunger = 100f;
		PetWater = 100f;
		PetMood = 100f;
		PetFidelity = 0f;
		PetTraining = 0f;
		PetBaseGrade = 0;
		PetTrainGrade = 0;
		AutoAdministration = true;
		AutoAdministration2 = false;
	}

	public static void updatePetBase(PetsData petData)
	{
		bool flag = petData.PetHunger > 80f && petData.PetWater > 80f && petData.PetMood > 80f;
		bool flag2 = petData.PetHunger > 60f && petData.PetWater > 60f && petData.PetMood > 60f;
		bool flag3 = petData.PetHunger > 40f && petData.PetWater > 40f && petData.PetMood > 40f;
		bool flag4 = petData.PetHunger > 1f && petData.PetWater > 1f && petData.PetMood > 1f;
		if (flag)
		{
			petData.PetBaseGrade = 4;
		}
		else if (flag2)
		{
			petData.PetBaseGrade = 3;
		}
		else if (flag3)
		{
			petData.PetBaseGrade = 2;
		}
		else if (flag4)
		{
			petData.PetBaseGrade = 1;
		}
		else
		{
			petData.PetBaseGrade = 0;
		}
		bool flag5 = petData.PetTraining > 80f && petData.PetFidelity > 80f;
		bool flag6 = petData.PetTraining > 50f && petData.PetFidelity > 50f;
		bool flag7 = petData.PetHunger > 20f && petData.PetWater > 20f && petData.PetMood > 20f;
		if (flag7 && flag5)
		{
			petData.PetTrainGrade = 2;
		}
		else if (flag7 && flag6)
		{
			petData.PetTrainGrade = 1;
		}
		else
		{
			petData.PetTrainGrade = 0;
		}
	}
}
