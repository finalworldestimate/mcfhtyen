using System;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace TheLandOfSika.CustomGameModels;

public class CustomAgentChangeModel : SandboxAgentStatCalculateModel
{
	public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
	{
		agentDrivenProperties.ArmorEncumbrance = ((SandboxAgentStatCalculateModel)this).GetEffectiveArmorEncumbrance(agent, spawnEquipment);
		if (!agent.IsHuman)
		{
			agent.HealthLimit = ((AgentStatCalculateModel)this).GetEffectiveMaxHealth(agent);
			agent.Health = agent.HealthLimit;
			UpdateHorseStats(agent, agentDrivenProperties);
		}
		else if (!agent.IsHero)
		{
			agent.HealthLimit = ((AgentStatCalculateModel)this).GetEffectiveMaxHealth(agent) + (float)(agent.Character.GetSkillValue(DefaultSkills.Medicine) - 100);
			agent.Health = agent.HealthLimit;
		}
		else
		{
			GetInitialPerkEffectsOnAgent(agent, agentDrivenProperties);
		}
	}

	public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
	{
		if (agent.IsHuman && !agent.IsHero)
		{
			agent.HealthLimit = ((AgentStatCalculateModel)this).GetEffectiveMaxHealth(agent) + (float)(agent.Character.GetSkillValue(DefaultSkills.Medicine) - 100);
			agent.Health = Math.Min(agent.Health, agent.HealthLimit);
		}
		if (!agent.IsHuman)
		{
			agent.HealthLimit = ((AgentStatCalculateModel)this).GetEffectiveMaxHealth(agent);
			agent.Health = Math.Min(agent.Health, agent.HealthLimit);
		}
		if (!agent.IsHuman)
		{
			UpdateHorseStats(agent, agentDrivenProperties);
		}
		else
		{
			UpdateHumanStats(agent, agentDrivenProperties);
		}
	}

	private void UpdateHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Invalid comparison between Unknown and I4
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Invalid comparison between Unknown and I4
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Invalid comparison between Unknown and I4
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Invalid comparison between Unknown and I4
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Invalid comparison between Unknown and I4
		Equipment spawnEquipment = agent.SpawnEquipment;
		agentDrivenProperties.ArmorHead = spawnEquipment.GetHeadArmorSum();
		agentDrivenProperties.ArmorTorso = spawnEquipment.GetHumanBodyArmorSum();
		agentDrivenProperties.ArmorLegs = spawnEquipment.GetLegArmorSum();
		agentDrivenProperties.ArmorArms = spawnEquipment.GetArmArmorSum();
		BasicCharacterObject character = agent.Character;
		CharacterObject val = (CharacterObject)(object)((character is CharacterObject) ? character : null);
		MissionEquipment equipment = agent.Equipment;
		float num = equipment.GetTotalWeightOfWeapons();
		float effectiveArmorEncumbrance = ((SandboxAgentStatCalculateModel)this).GetEffectiveArmorEncumbrance(agent, spawnEquipment);
		int weight = agent.Monster.Weight;
		EquipmentIndex wieldedItemIndex = agent.GetWieldedItemIndex((HandIndex)0);
		EquipmentIndex wieldedItemIndex2 = agent.GetWieldedItemIndex((HandIndex)1);
		MissionWeapon val2;
		if ((int)wieldedItemIndex != -1)
		{
			val2 = equipment[wieldedItemIndex];
			ItemObject item = ((MissionWeapon)(ref val2)).Item;
			WeaponComponent weaponComponent = item.WeaponComponent;
			ItemTypeEnum itemType = weaponComponent.GetItemType();
			bool flag = false;
			if (val != null)
			{
				bool flag2 = (int)itemType == 8 && val.GetPerkValue(Bow.Salvo);
				bool flag3 = (int)itemType == 9 && val.GetPerkValue(Crossbow.LooseAndMove);
				flag = flag2 || flag3;
			}
			if (!flag)
			{
				float realWeaponLength = weaponComponent.PrimaryWeapon.GetRealWeaponLength();
				num += 4f * MathF.Sqrt(realWeaponLength) * item.Weight;
			}
		}
		if ((int)wieldedItemIndex2 != -1)
		{
			val2 = equipment[wieldedItemIndex2];
			ItemObject item2 = ((MissionWeapon)(ref val2)).Item;
			if (Extensions.HasAnyFlag<WeaponFlags>(item2.PrimaryWeapon.WeaponFlags, (WeaponFlags)268435456) && (val == null || !val.GetPerkValue(OneHanded.ShieldBearer)))
			{
				num += 1.5f * item2.Weight;
			}
		}
		agentDrivenProperties.WeaponsEncumbrance = num;
		agentDrivenProperties.ArmorEncumbrance = effectiveArmorEncumbrance;
		float num2 = effectiveArmorEncumbrance + num;
		EquipmentIndex wieldedItemIndex3 = agent.GetWieldedItemIndex((HandIndex)0);
		object obj;
		if ((int)wieldedItemIndex3 == -1)
		{
			obj = null;
		}
		else
		{
			val2 = equipment[wieldedItemIndex3];
			obj = ((MissionWeapon)(ref val2)).CurrentUsageItem;
		}
		WeaponComponentData val3 = (WeaponComponentData)obj;
		EquipmentIndex wieldedItemIndex4 = agent.GetWieldedItemIndex((HandIndex)1);
		object obj2;
		if ((int)wieldedItemIndex4 == -1)
		{
			obj2 = null;
		}
		else
		{
			val2 = equipment[wieldedItemIndex4];
			obj2 = ((MissionWeapon)(ref val2)).CurrentUsageItem;
		}
		WeaponComponentData val4 = (WeaponComponentData)obj2;
		agentDrivenProperties.SwingSpeedMultiplier = 0.93f;
		agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = 0.93f;
		agentDrivenProperties.HandlingMultiplier = 1f;
		agentDrivenProperties.ShieldBashStunDurationMultiplier = 1f;
		agentDrivenProperties.KickStunDurationMultiplier = 1f;
		agentDrivenProperties.ReloadSpeed = 0.93f;
		agentDrivenProperties.MissileSpeedMultiplier = 1f;
		agentDrivenProperties.ReloadMovementPenaltyFactor = 1f;
		agentDrivenProperties.WeaponInaccuracy = 0f;
		IAgentOriginBase origin = agent.Origin;
		Formation formation = agent.Formation;
		int effectiveSkill = ((AgentStatCalculateModel)this).GetEffectiveSkill(character, origin, formation, DefaultSkills.Athletics);
		int effectiveSkill2 = ((AgentStatCalculateModel)this).GetEffectiveSkill(character, origin, formation, DefaultSkills.Riding);
		if (val3 != null)
		{
			WeaponComponentData val5 = val3;
			int effectiveSkill3 = ((AgentStatCalculateModel)this).GetEffectiveSkill(character, origin, formation, val5.RelevantSkill);
			agentDrivenProperties.WeaponInaccuracy = ((AgentStatCalculateModel)this).GetWeaponInaccuracy(agent, val5, effectiveSkill3);
			if (val5.IsRangedWeapon)
			{
				int thrustSpeed = val5.ThrustSpeed;
				if (!agent.HasMount)
				{
					float num3 = MathF.Max(0f, 1f - (float)effectiveSkill3 / 500f);
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = 0.125f * num3;
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = 0.1f * num3;
				}
				else
				{
					float num4 = MathF.Max(0f, (1f - (float)effectiveSkill3 / 500f) * (1f - (float)effectiveSkill2 / 1800f));
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = 0.025f * num4;
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = 0.12f * num4;
				}
				agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = MathF.Max(0f, agentDrivenProperties.WeaponMaxMovementAccuracyPenalty);
				agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = MathF.Max(0f, agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty);
				if (val5.RelevantSkill == DefaultSkills.Bow)
				{
					float num5 = ((float)thrustSpeed - 45f) / 90f;
					num5 = MBMath.ClampFloat(num5, 0f, 1f);
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 6f;
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 4.5f / MBMath.Lerp(0.75f, 2f, num5, 1E-05f);
				}
				else if (val5.RelevantSkill == DefaultSkills.Throwing)
				{
					float num6 = ((float)thrustSpeed - 89f) / 13f;
					num6 = MBMath.ClampFloat(num6, 0f, 1f);
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 3.5f * MBMath.Lerp(1.5f, 0.8f, num6, 1E-05f);
				}
				else if (val5.RelevantSkill == DefaultSkills.Crossbow)
				{
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 2.5f;
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 1.2f;
				}
				if ((int)val5.WeaponClass == 15)
				{
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.3f + (95.75f - (float)thrustSpeed) * 0.005f;
					float num7 = ((float)thrustSpeed - 45f) / 90f;
					num7 = MBMath.ClampFloat(num7, 0f, 1f);
					agentDrivenProperties.WeaponUnsteadyBeginTime = 0.6f + (float)effectiveSkill3 * 0.01f * MBMath.Lerp(2f, 4f, num7, 1E-05f);
					if (agent.IsAIControlled)
					{
						agentDrivenProperties.WeaponUnsteadyBeginTime *= 4f;
					}
					agentDrivenProperties.WeaponUnsteadyEndTime = 2f + agentDrivenProperties.WeaponUnsteadyBeginTime;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
				}
				else if ((int)val5.WeaponClass == 21 || (int)val5.WeaponClass == 19 || (int)val5.WeaponClass == 20)
				{
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.4f + (89f - (float)thrustSpeed) * 0.03f;
					agentDrivenProperties.WeaponUnsteadyBeginTime = 2.5f + (float)effectiveSkill3 * 0.01f;
					agentDrivenProperties.WeaponUnsteadyEndTime = 10f + agentDrivenProperties.WeaponUnsteadyBeginTime;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.025f;
				}
				else
				{
					agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.1f;
					agentDrivenProperties.WeaponUnsteadyBeginTime = 0f;
					agentDrivenProperties.WeaponUnsteadyEndTime = 0f;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
				}
			}
			else if (Extensions.HasAllFlags<WeaponFlags>(val5.WeaponFlags, (WeaponFlags)64))
			{
				agentDrivenProperties.WeaponUnsteadyBeginTime = 1f + (float)effectiveSkill3 * 0.005f;
				agentDrivenProperties.WeaponUnsteadyEndTime = 3f + (float)effectiveSkill3 * 0.01f;
			}
		}
		agentDrivenProperties.TopSpeedReachDuration = 2.5f + MathF.Max(5f - (1f + (float)effectiveSkill * 0.01f), 1f) / 3.5f - MathF.Min((float)weight / ((float)weight + num2), 0.8f);
		float num8 = 1f;
		if (!agent.Mission.Scene.IsAtmosphereIndoor && agent.Mission.Scene.GetRainDensity() > 0f)
		{
			num8 *= 0.9f;
		}
		float num9 = 0.7f * (1f + 3f * DefaultSkillEffects.AthleticsSpeedFactor.PrimaryBonus);
		float num10 = (num9 - 0.7f) / 300f;
		float num11 = 0.7f + num10 * (float)effectiveSkill;
		float num12 = MathF.Max(0.2f * (1f - DefaultSkillEffects.AthleticsWeightFactor.GetPrimaryValue(effectiveSkill) * 0.01f), 0f) * num2 / (float)weight;
		float num13 = MBMath.ClampFloat(num11 - num12, 0f, num9);
		agentDrivenProperties.MaxSpeedMultiplier = num8 * num13;
		float managedParameter = ManagedParameters.Instance.GetManagedParameter((ManagedParametersEnum)5);
		float managedParameter2 = ManagedParameters.Instance.GetManagedParameter((ManagedParametersEnum)6);
		float num14 = MathF.Min(num2 / (float)weight, 1f);
		agentDrivenProperties.CombatMaxSpeedMultiplier = MathF.Min(MBMath.Lerp(managedParameter2, managedParameter, num14, 1E-05f), 1f);
		agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder = 0.3f;
		Agent mountAgent = agent.MountAgent;
		float num15 = ((mountAgent != null) ? mountAgent.GetAgentDrivenPropertyValue((DrivenProperty)68) : 1f);
		agentDrivenProperties.AttributeRiding = (float)effectiveSkill2 * num15;
		agentDrivenProperties.AttributeHorseArchery = Game.Current.BasicModels.StrikeMagnitudeModel.CalculateHorseArcheryFactor(character);
		agentDrivenProperties.BipedalRangedReadySpeedMultiplier = ManagedParameters.Instance.GetManagedParameter((ManagedParametersEnum)7);
		agentDrivenProperties.BipedalRangedReloadSpeedMultiplier = ManagedParameters.Instance.GetManagedParameter((ManagedParametersEnum)8);
		GetSkillEffectsOnAgent(agent, agentDrivenProperties, val3);
		GetPerkEffectsOnAgent(agent, agentDrivenProperties, val3);
		((AgentStatCalculateModel)this).SetAiRelatedProperties(agent, agentDrivenProperties, val3, val4);
		float num16 = 1f;
		if (!agent.Mission.Scene.IsAtmosphereIndoor)
		{
			float rainDensity = agent.Mission.Scene.GetRainDensity();
			float fog = agent.Mission.Scene.GetFog();
			if (rainDensity > 0f || fog > 0f)
			{
				num16 += MathF.Min(0.3f, rainDensity + fog);
			}
			if (!MBMath.IsBetween(agent.Mission.Scene.TimeOfDay, 4f, 20.01f))
			{
				num16 += 0.1f;
			}
		}
		agentDrivenProperties.AiShooterError *= num16;
	}

	private void GetPerkEffectsOnAgent(Agent agent, AgentDrivenProperties agentDrivenProperties, WeaponComponentData rightHandEquippedItem)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Invalid comparison between Unknown and I4
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Invalid comparison between Unknown and I4
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Invalid comparison between Unknown and I4
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Invalid comparison between Unknown and I4
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Invalid comparison between Unknown and I4
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Invalid comparison between Unknown and I4
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Invalid comparison between Unknown and I4
		BasicCharacterObject character = agent.Character;
		CharacterObject val = (CharacterObject)(object)((character is CharacterObject) ? character : null);
		Formation formation = agent.Formation;
		object obj;
		if (formation == null)
		{
			obj = null;
		}
		else
		{
			Agent captain = formation.Captain;
			obj = ((captain != null) ? captain.Character : null);
		}
		CharacterObject val2 = (CharacterObject)((obj is CharacterObject) ? obj : null);
		EquipmentIndex wieldedItemIndex = agent.GetWieldedItemIndex((HandIndex)1);
		Formation formation2 = agent.Formation;
		if (((formation2 != null) ? formation2.Captain : null) == agent)
		{
			val2 = null;
		}
		ItemObject val3 = null;
		if ((int)wieldedItemIndex != -1)
		{
			MissionWeapon val4 = agent.Equipment[wieldedItemIndex];
			val3 = ((MissionWeapon)(ref val4)).Item;
		}
		bool flag = val3 != null && val3.PrimaryWeapon.IsShield;
		bool flag2 = rightHandEquippedItem != null && rightHandEquippedItem.IsRangedWeapon;
		bool flag3 = rightHandEquippedItem != null && rightHandEquippedItem.IsMeleeWeapon;
		ExplainedNumber val5 = default(ExplainedNumber);
		((ExplainedNumber)(ref val5))._002Ector(agentDrivenProperties.MaxSpeedMultiplier, false, (TextObject)null);
		ExplainedNumber val6 = default(ExplainedNumber);
		((ExplainedNumber)(ref val6))._002Ector(agentDrivenProperties.CombatMaxSpeedMultiplier, false, (TextObject)null);
		ExplainedNumber val7 = default(ExplainedNumber);
		((ExplainedNumber)(ref val7))._002Ector(agentDrivenProperties.WeaponMaxMovementAccuracyPenalty, false, (TextObject)null);
		ExplainedNumber val8 = default(ExplainedNumber);
		((ExplainedNumber)(ref val8))._002Ector(agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty, false, (TextObject)null);
		ExplainedNumber val9 = default(ExplainedNumber);
		((ExplainedNumber)(ref val9))._002Ector(agentDrivenProperties.WeaponUnsteadyBeginTime, false, (TextObject)null);
		ExplainedNumber val10 = default(ExplainedNumber);
		((ExplainedNumber)(ref val10))._002Ector(agentDrivenProperties.WeaponUnsteadyEndTime, false, (TextObject)null);
		ExplainedNumber val11 = default(ExplainedNumber);
		((ExplainedNumber)(ref val11))._002Ector(agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians, false, (TextObject)null);
		if (val != null)
		{
			PerkHelper.AddPerkBonusForCharacter(OneHanded.FleetOfFoot, val, true, ref val6);
			ExplainedNumber val12 = default(ExplainedNumber);
			((ExplainedNumber)(ref val12))._002Ector(agentDrivenProperties.KickStunDurationMultiplier, false, (TextObject)null);
			PerkHelper.AddPerkBonusForCharacter(Roguery.DirtyFighting, val, true, ref val12);
			agentDrivenProperties.KickStunDurationMultiplier = ((ExplainedNumber)(ref val12)).ResultNumber;
			if (rightHandEquippedItem != null)
			{
				ExplainedNumber val13 = default(ExplainedNumber);
				((ExplainedNumber)(ref val13))._002Ector(agentDrivenProperties.SwingSpeedMultiplier, false, (TextObject)null);
				ExplainedNumber val14 = default(ExplainedNumber);
				((ExplainedNumber)(ref val14))._002Ector(agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier, false, (TextObject)null);
				ExplainedNumber val15 = default(ExplainedNumber);
				((ExplainedNumber)(ref val15))._002Ector(agentDrivenProperties.HandlingMultiplier, false, (TextObject)null);
				if (flag3)
				{
					if (!agent.HasMount)
					{
						PerkHelper.AddPerkBonusForCharacter(Athletics.Fury, val, true, ref val15);
						if (val2 != null)
						{
							PerkHelper.AddPerkBonusFromCaptain(Athletics.Fury, val2, ref val15);
							PerkHelper.AddPerkBonusFromCaptain(TwoHanded.OnTheEdge, val2, ref val13);
							PerkHelper.AddPerkBonusFromCaptain(TwoHanded.BladeMaster, val2, ref val13);
							PerkHelper.AddPerkBonusFromCaptain(Polearm.SwiftSwing, val2, ref val13);
							PerkHelper.AddPerkBonusFromCaptain(TwoHanded.BladeMaster, val2, ref val14);
						}
					}
					if (rightHandEquippedItem.RelevantSkill == DefaultSkills.OneHanded)
					{
						PerkHelper.AddPerkBonusForCharacter(OneHanded.SwiftStrike, val, true, ref val13);
						PerkHelper.AddEpicPerkBonusForCharacter(OneHanded.WayOfTheSword, val, DefaultSkills.OneHanded, true, ref val13, 250);
						PerkHelper.AddEpicPerkBonusForCharacter(OneHanded.WayOfTheSword, val, DefaultSkills.OneHanded, true, ref val14, 250);
						PerkHelper.AddPerkBonusForCharacter(OneHanded.Deflect, val, true, ref val15);
					}
					else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.TwoHanded)
					{
						PerkHelper.AddPerkBonusForCharacter(TwoHanded.OnTheEdge, val, true, ref val13);
						PerkHelper.AddEpicPerkBonusForCharacter(TwoHanded.WayOfTheGreatAxe, val, DefaultSkills.TwoHanded, true, ref val13, 250);
						PerkHelper.AddEpicPerkBonusForCharacter(TwoHanded.WayOfTheGreatAxe, val, DefaultSkills.TwoHanded, true, ref val14, 250);
						PerkHelper.AddPerkBonusForCharacter(TwoHanded.StrongGrip, val, true, ref val15);
					}
					else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Polearm)
					{
						PerkHelper.AddPerkBonusForCharacter(Polearm.Footwork, val, true, ref val6);
						PerkHelper.AddPerkBonusForCharacter(Polearm.SwiftSwing, val, true, ref val13);
						PerkHelper.AddEpicPerkBonusForCharacter(Polearm.WayOfTheSpear, val, DefaultSkills.Polearm, true, ref val13, 250);
						PerkHelper.AddEpicPerkBonusForCharacter(Polearm.WayOfTheSpear, val, DefaultSkills.Polearm, true, ref val14, 250);
						if ((int)rightHandEquippedItem.SwingDamageType != -1)
						{
							PerkHelper.AddPerkBonusForCharacter(Polearm.CounterWeight, val, true, ref val15);
						}
					}
				}
				if (flag2)
				{
					ExplainedNumber val16 = default(ExplainedNumber);
					((ExplainedNumber)(ref val16))._002Ector(agentDrivenProperties.ReloadMovementPenaltyFactor, false, (TextObject)null);
					ExplainedNumber val17 = default(ExplainedNumber);
					((ExplainedNumber)(ref val17))._002Ector(agentDrivenProperties.ReloadSpeed, false, (TextObject)null);
					ExplainedNumber val18 = default(ExplainedNumber);
					((ExplainedNumber)(ref val18))._002Ector(agentDrivenProperties.MissileSpeedMultiplier, false, (TextObject)null);
					PerkHelper.AddPerkBonusForCharacter(Bow.RangersSwiftness, val, true, ref val16);
					PerkHelper.AddPerkBonusForCharacter(Crossbow.WindWinder, val, true, ref val17);
					if (val2 != null)
					{
						PerkHelper.AddPerkBonusFromCaptain(Crossbow.WindWinder, val2, ref val17);
						PerkHelper.AddPerkBonusFromCaptain(Crossbow.LooseAndMove, val2, ref val5);
					}
					if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Bow)
					{
						PerkHelper.AddPerkBonusForCharacter(Bow.BowControl, val, true, ref val7);
						PerkHelper.AddPerkBonusForCharacter(Bow.RapidFire, val, true, ref val17);
						PerkHelper.AddPerkBonusForCharacter(Bow.QuickAdjustments, val, true, ref val11);
						PerkHelper.AddPerkBonusForCharacter(Bow.Discipline, val, true, ref val9);
						PerkHelper.AddPerkBonusForCharacter(Bow.Discipline, val, true, ref val10);
						PerkHelper.AddPerkBonusForCharacter(Bow.QuickDraw, val, true, ref val14);
						if (val2 != null)
						{
							PerkHelper.AddPerkBonusFromCaptain(Bow.RapidFire, val2, ref val17);
							if (!agent.HasMount)
							{
								PerkHelper.AddPerkBonusFromCaptain(Bow.RangersSwiftness, val2, ref val5);
							}
						}
						PerkHelper.AddEpicPerkBonusForCharacter(Bow.Deadshot, val, DefaultSkills.Bow, true, ref val17, 200);
					}
					else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Crossbow)
					{
						if (agent.HasMount)
						{
							PerkHelper.AddPerkBonusForCharacter(Crossbow.Steady, val, true, ref val7);
							PerkHelper.AddPerkBonusForCharacter(Crossbow.Steady, val, true, ref val11);
						}
						PerkHelper.AddPerkBonusForCharacter(Crossbow.DonkeysSwiftness, val, true, ref val7);
						PerkHelper.AddPerkBonusForCharacter(Crossbow.Marksmen, val, true, ref val14);
						PerkHelper.AddEpicPerkBonusForCharacter(Crossbow.MightyPull, val, DefaultSkills.Bow, true, ref val17, 200);
					}
					else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Throwing)
					{
						PerkHelper.AddPerkBonusForCharacter(Throwing.QuickDraw, val, true, ref val14);
						PerkHelper.AddPerkBonusForCharacter(Throwing.PerfectTechnique, val, true, ref val18);
						if (val2 != null)
						{
							PerkHelper.AddPerkBonusFromCaptain(Throwing.QuickDraw, val2, ref val14);
							PerkHelper.AddPerkBonusFromCaptain(Throwing.PerfectTechnique, val2, ref val18);
						}
						PerkHelper.AddEpicPerkBonusForCharacter(Throwing.UnstoppableForce, val, DefaultSkills.Throwing, true, ref val18, 200);
					}
					agentDrivenProperties.ReloadMovementPenaltyFactor = ((ExplainedNumber)(ref val16)).ResultNumber;
					agentDrivenProperties.ReloadSpeed = ((ExplainedNumber)(ref val17)).ResultNumber;
					agentDrivenProperties.MissileSpeedMultiplier = ((ExplainedNumber)(ref val18)).ResultNumber;
				}
				agentDrivenProperties.SwingSpeedMultiplier = ((ExplainedNumber)(ref val13)).ResultNumber;
				agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = ((ExplainedNumber)(ref val14)).ResultNumber;
				agentDrivenProperties.HandlingMultiplier = ((ExplainedNumber)(ref val15)).ResultNumber;
			}
			if (flag)
			{
				ExplainedNumber val19 = default(ExplainedNumber);
				((ExplainedNumber)(ref val19))._002Ector(agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder, false, (TextObject)null);
				if (val2 != null)
				{
					Formation formation3 = agent.Formation;
					if (formation3 != null && (int)formation3.ArrangementOrder.OrderEnum == 5)
					{
						PerkHelper.AddPerkBonusFromCaptain(OneHanded.ShieldWall, val2, ref val19);
					}
					PerkHelper.AddPerkBonusFromCaptain(OneHanded.ArrowCatcher, val2, ref val19);
				}
				PerkHelper.AddPerkBonusForCharacter(OneHanded.ArrowCatcher, val, true, ref val19);
				agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder = ((ExplainedNumber)(ref val19)).ResultNumber;
				ExplainedNumber val20 = default(ExplainedNumber);
				((ExplainedNumber)(ref val20))._002Ector(agentDrivenProperties.ShieldBashStunDurationMultiplier, false, (TextObject)null);
				PerkHelper.AddPerkBonusForCharacter(OneHanded.Basher, val, true, ref val20);
				agentDrivenProperties.ShieldBashStunDurationMultiplier = ((ExplainedNumber)(ref val20)).ResultNumber;
			}
			if (agent.HasMount)
			{
				if (flag2)
				{
					if (val.GetPerkValue(Riding.Sagittarius))
					{
						PerkHelper.AddPerkBonusForCharacter(Riding.Sagittarius, val, true, ref val7);
						PerkHelper.AddPerkBonusForCharacter(Riding.Sagittarius, val, true, ref val8);
					}
					if (val2 != null && val2.GetPerkValue(Riding.Sagittarius))
					{
						PerkHelper.AddPerkBonusFromCaptain(Riding.Sagittarius, val2, ref val7);
						PerkHelper.AddPerkBonusFromCaptain(Riding.Sagittarius, val2, ref val8);
					}
					if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Bow && val.GetPerkValue(Bow.MountedArchery))
					{
						PerkHelper.AddPerkBonusForCharacter(Bow.MountedArchery, val, true, ref val7);
						PerkHelper.AddPerkBonusForCharacter(Bow.MountedArchery, val, true, ref val8);
					}
					if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Throwing && val.GetPerkValue(Throwing.MountedSkirmisher))
					{
						PerkHelper.AddPerkBonusForCharacter(Throwing.MountedSkirmisher, val, true, ref val7);
						PerkHelper.AddPerkBonusForCharacter(Throwing.MountedSkirmisher, val, true, ref val8);
					}
				}
				if (val.GetPerkValue(Riding.TheWayOfTheSaddle))
				{
					float num = MathF.Max((float)((AgentStatCalculateModel)this).GetEffectiveSkill((BasicCharacterObject)(object)val, agent.Origin, agent.Formation, DefaultSkills.Riding) - Riding.TheWayOfTheSaddle.PrimaryBonus, 0f);
					num *= Riding.TheWayOfTheSaddle.SecondaryBonus / 10f;
					agentDrivenProperties.MountManeuver += num;
				}
			}
			else
			{
				PerkHelper.AddPerkBonusForCharacter(Athletics.MorningExercise, val, true, ref val5);
				PerkHelper.AddPerkBonusForCharacter(Medicine.SelfMedication, val, false, ref val5);
				if (!flag && !flag2)
				{
					PerkHelper.AddPerkBonusForCharacter(Athletics.Sprint, val, true, ref val5);
				}
				if (rightHandEquippedItem == null && val3 == null)
				{
					PerkHelper.AddPerkBonusForCharacter(Roguery.FleetFooted, val, true, ref val5);
				}
				if (val2 != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(Athletics.MorningExercise, val2, ref val5);
					PerkHelper.AddPerkBonusFromCaptain(OneHanded.ShieldBearer, val2, ref val5);
					PerkHelper.AddPerkBonusFromCaptain(OneHanded.FleetOfFoot, val2, ref val5);
					PerkHelper.AddPerkBonusFromCaptain(TwoHanded.RecklessCharge, val2, ref val5);
					PerkHelper.AddPerkBonusFromCaptain(Polearm.Footwork, val2, ref val5);
					if (val.Tier >= 3)
					{
						PerkHelper.AddPerkBonusFromCaptain(Athletics.FormFittingArmor, val2, ref val5);
					}
					if (((BasicCharacterObject)val).IsInfantry)
					{
						PerkHelper.AddPerkBonusFromCaptain(Athletics.Sprint, val2, ref val5);
					}
				}
			}
			if (agent.IsHero)
			{
				EquipmentElement val21 = (Mission.Current.DoesMissionRequireCivilianEquipment ? val.FirstCivilianEquipment : val.FirstBattleEquipment)[(EquipmentIndex)6];
				ItemObject item = ((EquipmentElement)(ref val21)).Item;
				if (item != null && item.IsCivilian && val.GetPerkValue(Roguery.SmugglerConnections))
				{
					agentDrivenProperties.ArmorTorso += Roguery.SmugglerConnections.PrimaryBonus;
				}
			}
			float num2 = 0f;
			float num3 = 0f;
			bool flag4 = false;
			if (val2 != null)
			{
				if (agent.HasMount && val2.GetPerkValue(Riding.DauntlessSteed))
				{
					num2 += Riding.DauntlessSteed.SecondaryBonus;
					flag4 = true;
				}
				else if (!agent.HasMount && val2.GetPerkValue(Athletics.IgnorePain))
				{
					num2 += Athletics.IgnorePain.SecondaryBonus;
					flag4 = true;
				}
				if (val2.GetPerkValue(Engineering.Metallurgy))
				{
					num2 += Engineering.Metallurgy.SecondaryBonus;
					flag4 = true;
				}
			}
			if (!agent.HasMount && val.GetPerkValue(Athletics.IgnorePain))
			{
				num3 += Athletics.IgnorePain.PrimaryBonus;
				flag4 = true;
			}
			if (flag4)
			{
				float num4 = 1f + 0.01f * num3;
				agentDrivenProperties.ArmorHead = MathF.Max(0f, (agentDrivenProperties.ArmorHead + num2) * num4);
				agentDrivenProperties.ArmorTorso = MathF.Max(0f, (agentDrivenProperties.ArmorTorso + num2) * num4);
				agentDrivenProperties.ArmorArms = MathF.Max(0f, (agentDrivenProperties.ArmorArms + num2) * num4);
				agentDrivenProperties.ArmorLegs = MathF.Max(0f, (agentDrivenProperties.ArmorLegs + num2) * num4);
			}
			if (Mission.Current != null && Mission.Current.HasValidTerrainType)
			{
				TerrainType terrainType = Mission.Current.TerrainType;
				if ((int)terrainType == 2 || (int)terrainType == 10)
				{
					PerkHelper.AddPerkBonusFromCaptain(Tactics.AsymmetricalWarfare, val2, ref val5);
				}
				else if ((int)terrainType == 4 || (int)terrainType == 3 || (int)terrainType == 5)
				{
					PerkHelper.AddPerkBonusFromCaptain(Tactics.ProperEngagement, val2, ref val5);
				}
			}
			if (agent.Formation != null && agent.Formation.CountOfUnits <= 15)
			{
				PerkHelper.AddPerkBonusFromCaptain(Tactics.SmallUnitTactics, val2, ref val5);
			}
		}
		agentDrivenProperties.MaxSpeedMultiplier = ((ExplainedNumber)(ref val5)).ResultNumber;
		agentDrivenProperties.CombatMaxSpeedMultiplier = ((ExplainedNumber)(ref val6)).ResultNumber;
		agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = ((ExplainedNumber)(ref val7)).ResultNumber;
		agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = ((ExplainedNumber)(ref val8)).ResultNumber;
		agentDrivenProperties.WeaponUnsteadyBeginTime = ((ExplainedNumber)(ref val9)).ResultNumber;
		agentDrivenProperties.WeaponUnsteadyEndTime = ((ExplainedNumber)(ref val10)).ResultNumber;
		agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = ((ExplainedNumber)(ref val11)).ResultNumber;
	}

	private void UpdateHorseStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		Equipment spawnEquipment = agent.SpawnEquipment;
		EquipmentElement val = spawnEquipment[(EquipmentIndex)10];
		MBGUID id = ((MBObjectBase)((EquipmentElement)(ref val)).Item).Id;
		agentDrivenProperties.AiSpeciesIndex = (int)((MBGUID)(ref id)).InternalValue;
		val = spawnEquipment[(EquipmentIndex)11];
		agentDrivenProperties.AttributeRiding = 0.8f + ((((EquipmentElement)(ref val)).Item != null) ? 0.2f : 0f);
		float num = 0f;
		for (int i = 1; i < 12; i++)
		{
			val = spawnEquipment[i];
			if (((EquipmentElement)(ref val)).Item != null)
			{
				float num2 = num;
				val = spawnEquipment[i];
				num = num2 + (float)((EquipmentElement)(ref val)).GetModifiedMountBodyArmor();
			}
		}
		agentDrivenProperties.ArmorTorso = num;
		val = spawnEquipment[(EquipmentIndex)10];
		ItemObject item = ((EquipmentElement)(ref val)).Item;
		if (item == null)
		{
			return;
		}
		float num3 = 1f;
		if (!agent.Mission.Scene.IsAtmosphereIndoor)
		{
			if (agent.Mission.Scene.GetRainDensity() > 0f)
			{
				num3 *= 0.9f;
			}
			CampaignTime now = CampaignTime.Now;
			if (((CampaignTime)(ref now)).IsNightTime)
			{
				num3 *= 0.9f;
			}
		}
		HorseComponent horseComponent = item.HorseComponent;
		EquipmentElement val2 = spawnEquipment[(EquipmentIndex)10];
		EquipmentElement val3 = spawnEquipment[(EquipmentIndex)11];
		int modifiedMountManeuver = ((EquipmentElement)(ref val2)).GetModifiedMountManeuver(ref val3);
		int num4 = ((EquipmentElement)(ref val2)).GetModifiedMountSpeed(ref val3) + 1;
		int num5 = 0;
		if (agent.RiderAgent != null)
		{
			BasicCharacterObject character = agent.RiderAgent.Character;
			CharacterObject val4 = (CharacterObject)(object)((character is CharacterObject) ? character : null);
			Formation formation = agent.RiderAgent.Formation;
			Agent val5 = ((formation != null) ? formation.Captain : null);
			if (val5 == agent.RiderAgent)
			{
				val5 = null;
			}
			BasicCharacterObject obj = ((val5 != null) ? val5.Character : null);
			CharacterObject val6 = (CharacterObject)(object)((obj is CharacterObject) ? obj : null);
			ExplainedNumber val7 = default(ExplainedNumber);
			((ExplainedNumber)(ref val7))._002Ector((float)modifiedMountManeuver, false, (TextObject)null);
			ExplainedNumber val8 = default(ExplainedNumber);
			((ExplainedNumber)(ref val8))._002Ector((float)num4, false, (TextObject)null);
			num5 = ((AgentStatCalculateModel)this).GetEffectiveSkill(agent.RiderAgent.Character, agent.RiderAgent.Origin, agent.RiderAgent.Formation, DefaultSkills.Riding);
			SkillObject riding = DefaultSkills.Riding;
			SkillEffect horseManeuver = DefaultSkillEffects.HorseManeuver;
			BasicCharacterObject character2 = agent.RiderAgent.Character;
			SkillHelper.AddSkillBonusForCharacter(riding, horseManeuver, (CharacterObject)(object)((character2 is CharacterObject) ? character2 : null), ref val7, num5, true, 0);
			SkillObject riding2 = DefaultSkills.Riding;
			SkillEffect horseSpeed = DefaultSkillEffects.HorseSpeed;
			BasicCharacterObject character3 = agent.RiderAgent.Character;
			SkillHelper.AddSkillBonusForCharacter(riding2, horseSpeed, (CharacterObject)(object)((character3 is CharacterObject) ? character3 : null), ref val8, num5, true, 0);
			PerkHelper.AddPerkBonusForCharacter(Riding.NimbleSteed, val4, true, ref val7);
			PerkHelper.AddPerkBonusForCharacter(Riding.SweepingWind, val4, true, ref val8);
			ExplainedNumber val9 = default(ExplainedNumber);
			((ExplainedNumber)(ref val9))._002Ector(agentDrivenProperties.ArmorTorso, false, (TextObject)null);
			PerkHelper.AddPerkBonusFromCaptain(Riding.ToughSteed, val6, ref val9);
			PerkHelper.AddPerkBonusForCharacter(Riding.ToughSteed, val4, true, ref val9);
			if (((EquipmentElement)(ref val3)).Item == null)
			{
				((ExplainedNumber)(ref val7)).AddFactor(-0.1f, (TextObject)null);
				((ExplainedNumber)(ref val8)).AddFactor(-0.1f, (TextObject)null);
			}
			agentDrivenProperties.ArmorTorso = ((ExplainedNumber)(ref val9)).ResultNumber;
			agentDrivenProperties.MountManeuver = ((ExplainedNumber)(ref val7)).ResultNumber;
			agentDrivenProperties.MountSpeed = num3 * 0.22f * (1f + ((ExplainedNumber)(ref val8)).ResultNumber);
		}
		else
		{
			agentDrivenProperties.MountManeuver = modifiedMountManeuver;
			agentDrivenProperties.MountSpeed = num3 * 0.22f * (float)(1 + num4);
		}
		agentDrivenProperties.TopSpeedReachDuration = Game.Current.BasicModels.RidingModel.CalculateAcceleration(ref val2, ref val3, num5);
		agentDrivenProperties.MountChargeDamage = (float)((EquipmentElement)(ref val2)).GetModifiedMountCharge(ref val3) * 0.01f;
		agentDrivenProperties.MountDifficulty = ((EquipmentElement)(ref val2)).Item.Difficulty;
	}

	private void GetSkillEffectsOnAgent(Agent agent, AgentDrivenProperties agentDrivenProperties, WeaponComponentData rightHandEquippedItem)
	{
		BasicCharacterObject character = agent.Character;
		CharacterObject val = (CharacterObject)(object)((character is CharacterObject) ? character : null);
		float swingSpeedMultiplier = agentDrivenProperties.SwingSpeedMultiplier;
		float thrustOrRangedReadySpeedMultiplier = agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier;
		float reloadSpeed = agentDrivenProperties.ReloadSpeed;
		if (val != null && rightHandEquippedItem != null)
		{
			int effectiveSkill = ((AgentStatCalculateModel)this).GetEffectiveSkill((BasicCharacterObject)(object)val, agent.Origin, agent.Formation, rightHandEquippedItem.RelevantSkill);
			ExplainedNumber val2 = default(ExplainedNumber);
			((ExplainedNumber)(ref val2))._002Ector(swingSpeedMultiplier, false, (TextObject)null);
			ExplainedNumber val3 = default(ExplainedNumber);
			((ExplainedNumber)(ref val3))._002Ector(thrustOrRangedReadySpeedMultiplier, false, (TextObject)null);
			ExplainedNumber val4 = default(ExplainedNumber);
			((ExplainedNumber)(ref val4))._002Ector(reloadSpeed, false, (TextObject)null);
			if (rightHandEquippedItem.RelevantSkill == DefaultSkills.OneHanded)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.OneHanded, DefaultSkillEffects.OneHandedSpeed, val, ref val2, effectiveSkill, true, 0);
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.OneHanded, DefaultSkillEffects.OneHandedSpeed, val, ref val3, effectiveSkill, true, 0);
			}
			else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.TwoHanded)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.TwoHanded, DefaultSkillEffects.TwoHandedSpeed, val, ref val2, effectiveSkill, true, 0);
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.TwoHanded, DefaultSkillEffects.TwoHandedSpeed, val, ref val3, effectiveSkill, true, 0);
			}
			else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Polearm)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Polearm, DefaultSkillEffects.PolearmSpeed, val, ref val2, effectiveSkill, true, 0);
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Polearm, DefaultSkillEffects.PolearmSpeed, val, ref val3, effectiveSkill, true, 0);
			}
			else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Crossbow)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Crossbow, DefaultSkillEffects.CrossbowReloadSpeed, val, ref val4, effectiveSkill, true, 0);
			}
			else if (rightHandEquippedItem.RelevantSkill == DefaultSkills.Throwing)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Throwing, DefaultSkillEffects.ThrowingSpeed, val, ref val3, effectiveSkill, true, 0);
			}
			if (agent.HasMount)
			{
				int effectiveSkill2 = ((AgentStatCalculateModel)this).GetEffectiveSkill((BasicCharacterObject)(object)val, agent.Origin, agent.Formation, DefaultSkills.Riding);
				float num = -0.01f * Math.Max(0f, DefaultSkillEffects.HorseWeaponSpeedPenalty.GetPrimaryValue(effectiveSkill2));
				((ExplainedNumber)(ref val2)).AddFactor(num, (TextObject)null);
				((ExplainedNumber)(ref val3)).AddFactor(num, (TextObject)null);
				((ExplainedNumber)(ref val4)).AddFactor(num, (TextObject)null);
			}
			agentDrivenProperties.SwingSpeedMultiplier = ((ExplainedNumber)(ref val2)).ResultNumber;
			agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = ((ExplainedNumber)(ref val3)).ResultNumber;
			agentDrivenProperties.ReloadSpeed = ((ExplainedNumber)(ref val4)).ResultNumber;
		}
	}

	private void GetInitialPerkEffectsOnAgent(Agent agent, AgentDrivenProperties agentDrivenProperties)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		BasicCharacterObject character = agent.Character;
		CharacterObject val;
		if ((val = (CharacterObject)(object)((character is CharacterObject) ? character : null)) != null)
		{
			AgentFlag val2 = agent.GetAgentFlags();
			if (val.GetPerkValue(Bow.HorseMaster))
			{
				val2 = (AgentFlag)(val2 | 0x1000000);
			}
			if (val.GetPerkValue(Crossbow.MountedCrossbowman))
			{
				val2 = (AgentFlag)(val2 | 0x2000000);
			}
			if (val.GetPerkValue(TwoHanded.ArrowDeflection))
			{
				val2 = (AgentFlag)(val2 | 0x4000000);
			}
			agent.SetAgentFlags(val2);
		}
	}
}
