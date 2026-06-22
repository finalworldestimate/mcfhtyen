using System;
using System.Collections.Generic;
using PetSystem.PetManagment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace PetSystem.Behaviour;

public class PetBehaiour : CampaignBehaviorBase
{
	public delegate void petAutos();

	public PetsData NewPetsData = new PetsData();

	public bool isAuto = false;

	public petAutos PetAuto;

	public override void RegisterEvents()
	{
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener((object)this, (Action)PetHourlyEvent);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)PetDailyEvent);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener((object)this, (Action)PetAuto2);
	}

	public void PetAuto2()
	{
		if (PetAuto != null)
		{
			PetAuto();
		}
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData<PetsData>("_NewPetsData", ref NewPetsData);
		dataStore.SyncData<PetsData>("_sikaQuestFirst", ref PetsData.PlayerPet);
	}

	private void PetHourlyEvent()
	{
		if (PetsData.PlayerPet != null)
		{
			if (PetsData.PlayerPet.PetHunger > 0f)
			{
				PetsData.PlayerPet.PetHunger -= MathF.Min(0.1f, PetsData.PlayerPet.PetHunger);
			}
			if (PetsData.PlayerPet.PetWater > 0f)
			{
				PetsData.PlayerPet.PetWater -= MathF.Min(0.1f, PetsData.PlayerPet.PetHunger);
			}
			if (PetsData.PlayerPet.PetMood > 0f)
			{
				PetsData.PlayerPet.PetMood -= MathF.Min(0.1f, PetsData.PlayerPet.PetHunger);
			}
			PetsData.updatePetBase(PetsData.PlayerPet);
		}
	}

	private void PetDailyEvent()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		if (PetsData.PlayerPet != null)
		{
			if (PetsData.PlayerPet.PetHunger == 0f)
			{
				TextObject val = new TextObject("{=strPetDailyEvent001}Your pet is starving.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val).ToString(), Colors.Green));
			}
			if (PetsData.PlayerPet.PetWater == 0f)
			{
				TextObject val2 = new TextObject("{=strPetDailyEvent002}Your pet is thirsty.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val2).ToString(), Colors.Green));
			}
			if (PetsData.PlayerPet.PetMood == 0f)
			{
				TextObject val3 = new TextObject("{=strPetDailyEvent003}Your pet is unhappy.", (Dictionary<string, object>)null);
				InformationManager.DisplayMessage(new InformationMessage(((object)val3).ToString(), Colors.Green));
			}
			PetsData.updatePetBase(PetsData.PlayerPet);
			if (Hero.MainHero.Clan.Kingdom != null)
			{
				PetDailyInfluence();
			}
		}
	}

	private void PetDailyInfluence()
	{
		if (PetsData.PlayerPet.PetBaseGrade == 4)
		{
			Clan clan = Hero.MainHero.Clan;
			clan.Influence += 3f;
		}
		else if (PetsData.PlayerPet.PetBaseGrade == 3)
		{
			Clan clan2 = Hero.MainHero.Clan;
			clan2.Influence += 1.5f;
		}
		else if (PetsData.PlayerPet.PetBaseGrade == 2)
		{
			Clan clan3 = Hero.MainHero.Clan;
			clan3.Influence += 1f;
		}
		else if (PetsData.PlayerPet.PetBaseGrade == 1)
		{
			Clan clan4 = Hero.MainHero.Clan;
			clan4.Influence -= 0.2f;
		}
		else
		{
			Clan clan5 = Hero.MainHero.Clan;
			clan5.Influence -= 0.5f;
		}
	}
}
