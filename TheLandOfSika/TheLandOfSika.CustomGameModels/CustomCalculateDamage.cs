using System;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace TheLandOfSika.CustomGameModels;

internal class CustomCalculateDamage : SandboxAgentApplyDamageModel
{
	public override float CalculateDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float baseDamage)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Invalid comparison between Unknown and I4
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Invalid comparison between Unknown and I4
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Invalid comparison between Unknown and I4
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Invalid comparison between Unknown and I4
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Invalid comparison between Unknown and I4
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Invalid comparison between Unknown and I4
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdc: Invalid comparison between Unknown and I4
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Invalid comparison between Unknown and I4
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Invalid comparison between Unknown and I4
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e66: Invalid comparison between Unknown and I4
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		IAgentOriginBase attackerAgentOrigin = attackInformation.AttackerAgentOrigin;
		Formation attackerFormation = attackInformation.AttackerFormation;
		BasicCharacterObject attackerAgentCharacter = attackInformation.AttackerAgentCharacter;
		CharacterObject val = (CharacterObject)(object)((attackerAgentCharacter is CharacterObject) ? attackerAgentCharacter : null);
		BasicCharacterObject attackerCaptainCharacter = attackInformation.AttackerCaptainCharacter;
		CharacterObject val2 = (CharacterObject)(object)((attackerCaptainCharacter is CharacterObject) ? attackerCaptainCharacter : null);
		BasicCharacterObject victimAgentCharacter = attackInformation.VictimAgentCharacter;
		CharacterObject val3 = (CharacterObject)(object)((victimAgentCharacter is CharacterObject) ? victimAgentCharacter : null);
		BasicCharacterObject victimCaptainCharacter = attackInformation.VictimCaptainCharacter;
		CharacterObject val4 = (CharacterObject)(object)((victimCaptainCharacter is CharacterObject) ? victimCaptainCharacter : null);
		MissionWeapon val5 = attackInformation.VictimMainHandWeapon;
		WeaponComponentData currentUsageItem = ((MissionWeapon)(ref val5)).CurrentUsageItem;
		AttackCollisionData val6 = collisionData;
		int num;
		if (!((AttackCollisionData)(ref val6)).AttackBlockedWithShield)
		{
			val6 = collisionData;
			num = (((AttackCollisionData)(ref val6)).CollidedWithShieldOnBack ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		float val7 = 0f;
		MissionWeapon val8 = weapon;
		WeaponComponentData currentUsageItem2 = ((MissionWeapon)(ref val8)).CurrentUsageItem;
		bool flag2 = false;
		if (currentUsageItem2 != null && currentUsageItem2.IsConsumable)
		{
			val6 = collisionData;
			if (((AttackCollisionData)(ref val6)).CollidedWithShieldOnBack && val3 != null && val3.GetPerkValue(Crossbow.Pavise))
			{
				float num2 = MBMath.ClampFloat(Crossbow.Pavise.PrimaryBonus / 100f, 0f, 1f);
				flag2 = MBRandom.RandomFloat <= num2;
			}
		}
		ExplainedNumber val9 = default(ExplainedNumber);
		if (!flag2)
		{
			((ExplainedNumber)(ref val9))._002Ector(baseDamage, false, (TextObject)null);
			if (val != null)
			{
				if (currentUsageItem2 != null)
				{
					if (currentUsageItem2.IsMeleeWeapon)
					{
						if (currentUsageItem2.RelevantSkill == DefaultSkills.OneHanded)
						{
							int num3 = MBRandom.RandomInt(0, 7);
							((ExplainedNumber)(ref val9)).Add((float)num3, (TextObject)null, (TextObject)null);
							int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackerAgentOrigin, attackerFormation, DefaultSkills.OneHanded);
							((ExplainedNumber)(ref val9)).AddFactor((float)effectiveSkill * 0.39f * 0.01f, (TextObject)null);
							PerkHelper.AddPerkBonusForCharacter(OneHanded.DeadlyPurpose, val, true, ref val9);
							if (attackInformation.DoesAttackerHaveMountAgent)
							{
								PerkHelper.AddPerkBonusForCharacter(OneHanded.Cavalry, val, true, ref val9);
							}
							val5 = attackInformation.OffHandItem;
							if (((MissionWeapon)(ref val5)).IsEmpty)
							{
								PerkHelper.AddPerkBonusForCharacter(OneHanded.Duelist, val, true, ref val9);
							}
							if ((int)currentUsageItem2.WeaponClass == 6 || (int)currentUsageItem2.WeaponClass == 4)
							{
								PerkHelper.AddPerkBonusForCharacter(OneHanded.ToBeBlunt, val, true, ref val9);
							}
							if (flag)
							{
								PerkHelper.AddPerkBonusForCharacter(OneHanded.Prestige, val, true, ref val9);
							}
							PerkHelper.AddPerkBonusFromCaptain(Roguery.Carver, val2, ref val9);
							PerkHelper.AddEpicPerkBonusForCharacter(OneHanded.WayOfTheSword, val, DefaultSkills.OneHanded, false, ref val9, 250);
						}
						else if (currentUsageItem2.RelevantSkill == DefaultSkills.TwoHanded)
						{
							int num4 = MBRandom.RandomInt(0, 7);
							((ExplainedNumber)(ref val9)).Add((float)num4, (TextObject)null, (TextObject)null);
							int effectiveSkill2 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackerAgentOrigin, attackerFormation, DefaultSkills.TwoHanded);
							((ExplainedNumber)(ref val9)).AddFactor((float)effectiveSkill2 * 0.42f * 0.01f, (TextObject)null);
							if (flag)
							{
								PerkHelper.AddPerkBonusForCharacter(TwoHanded.WoodChopper, val, true, ref val9);
								PerkHelper.AddPerkBonusForCharacter(TwoHanded.ShieldBreaker, val, true, ref val9);
								if (!attackInformation.DoesAttackerHaveMountAgent)
								{
									PerkHelper.AddPerkBonusFromCaptain(TwoHanded.WoodChopper, val2, ref val9);
									PerkHelper.AddPerkBonusFromCaptain(TwoHanded.ShieldBreaker, val2, ref val9);
								}
							}
							if ((int)currentUsageItem2.WeaponClass == 5 || (int)currentUsageItem2.WeaponClass == 8)
							{
								PerkHelper.AddPerkBonusForCharacter(TwoHanded.HeadBasher, val, true, ref val9);
							}
							if (attackInformation.IsVictimAgentMount)
							{
								PerkHelper.AddPerkBonusForCharacter(TwoHanded.BeastSlayer, val, true, ref val9);
								if (!attackInformation.DoesAttackerHaveMountAgent)
								{
									PerkHelper.AddPerkBonusFromCaptain(TwoHanded.BeastSlayer, val2, ref val9);
								}
							}
							if (attackInformation.AttackerHitPointRate < 0.5f)
							{
								PerkHelper.AddPerkBonusForCharacter(TwoHanded.Berserker, val, true, ref val9);
							}
							else if (attackInformation.AttackerHitPointRate > 0.9f)
							{
								PerkHelper.AddPerkBonusForCharacter(TwoHanded.Confidence, val, true, ref val9);
							}
							PerkHelper.AddPerkBonusForCharacter(TwoHanded.BladeMaster, val, true, ref val9);
							PerkHelper.AddPerkBonusFromCaptain(Roguery.DashAndSlash, val2, ref val9);
							PerkHelper.AddEpicPerkBonusForCharacter(TwoHanded.WayOfTheGreatAxe, val, DefaultSkills.TwoHanded, false, ref val9, 250);
						}
						else if (currentUsageItem2.RelevantSkill == DefaultSkills.Polearm)
						{
							int num5 = MBRandom.RandomInt(0, 7);
							((ExplainedNumber)(ref val9)).Add((float)num5, (TextObject)null, (TextObject)null);
							int effectiveSkill3 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackerAgentOrigin, attackerFormation, DefaultSkills.Polearm);
							((ExplainedNumber)(ref val9)).AddFactor((float)effectiveSkill3 * 0.3f * 0.01f, (TextObject)null);
							PerkHelper.AddPerkBonusForCharacter(Polearm.Pikeman, val, true, ref val9);
							if (attackInformation.DoesAttackerHaveMountAgent)
							{
								PerkHelper.AddPerkBonusForCharacter(Polearm.Cavalry, val, true, ref val9);
							}
							val6 = collisionData;
							if (((AttackCollisionData)(ref val6)).StrikeType == 1)
							{
								PerkHelper.AddPerkBonusForCharacter(Polearm.CleanThrust, val, true, ref val9);
								PerkHelper.AddPerkBonusForCharacter(Polearm.SharpenTheTip, val, true, ref val9);
							}
							if (attackInformation.IsVictimAgentMount)
							{
								PerkHelper.AddPerkBonusForCharacter(Polearm.SteedKiller, val, true, ref val9);
								if (!attackInformation.DoesAttackerHaveMountAgent)
								{
									PerkHelper.AddPerkBonusFromCaptain(Polearm.SteedKiller, val2, ref val9);
								}
							}
							if (attackInformation.IsHeadShot)
							{
								PerkHelper.AddPerkBonusForCharacter(Polearm.Guards, val, true, ref val9);
							}
							if (!attackInformation.DoesAttackerHaveMountAgent && attackInformation.IsVictimAgentMount && Extensions.HasAnyFlag<WeaponFlags>(currentUsageItem2.WeaponFlags, (WeaponFlags)64))
							{
								val6 = collisionData;
								if (((AttackCollisionData)(ref val6)).StrikeType == 1)
								{
									((ExplainedNumber)(ref val9)).AddFactor(2f, (TextObject)null);
								}
							}
							PerkHelper.AddPerkBonusFromCaptain(Polearm.Phalanx, val2, ref val9);
							PerkHelper.AddEpicPerkBonusForCharacter(Polearm.WayOfTheSpear, val, DefaultSkills.Polearm, false, ref val9, 250);
						}
						else if (currentUsageItem2.IsShield)
						{
							PerkHelper.AddPerkBonusForCharacter(OneHanded.Basher, val, true, ref val9);
						}
						PerkHelper.AddPerkBonusForCharacter(Athletics.Powerful, val, true, ref val9);
						PerkHelper.AddPerkBonusFromCaptain(Athletics.Powerful, val2, ref val9);
						PerkHelper.AddPerkBonusFromCaptain(Engineering.ImprovedTools, val2, ref val9);
						val8 = weapon;
						bool flag3;
						if (((MissionWeapon)(ref val8)).Item != null)
						{
							val8 = weapon;
							flag3 = (int)((MissionWeapon)(ref val8)).Item.ItemType == 10;
						}
						else
						{
							flag3 = false;
						}
						if (flag3)
						{
							PerkHelper.AddPerkBonusForCharacter(Throwing.FlexibleFighter, val, true, ref val9);
						}
						if (attackInformation.DoesAttackerHaveMountAgent)
						{
							PerkHelper.AddPerkBonusForCharacter(Riding.MountedWarrior, val, true, ref val9);
							PerkHelper.AddPerkBonusFromCaptain(Riding.MountedWarrior, val2, ref val9);
						}
						else
						{
							PerkHelper.AddPerkBonusFromCaptain(OneHanded.DeadlyPurpose, val2, ref val9);
							val6 = collisionData;
							if (((AttackCollisionData)(ref val6)).StrikeType == 1)
							{
								PerkHelper.AddPerkBonusFromCaptain(Polearm.SharpenTheTip, val2, ref val9);
							}
						}
					}
					else if (currentUsageItem2.IsConsumable)
					{
						if (currentUsageItem2.RelevantSkill == DefaultSkills.Bow)
						{
							val6 = collisionData;
							if (((AttackCollisionData)(ref val6)).CollisionBoneIndex != -1)
							{
								int num6 = MBRandom.RandomInt(0, 7);
								((ExplainedNumber)(ref val9)).Add((float)num6, (TextObject)null, (TextObject)null);
								int effectiveSkill4 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackerAgentOrigin, attackerFormation, DefaultSkills.Bow);
								((ExplainedNumber)(ref val9)).AddFactor((float)effectiveSkill4 * 0.41f * 0.01f, (TextObject)null);
								PerkHelper.AddPerkBonusFromCaptain(Bow.BowControl, val2, ref val9);
								if (attackInformation.IsHeadShot)
								{
									PerkHelper.AddPerkBonusForCharacter(Bow.DeadAim, val, true, ref val9);
								}
								PerkHelper.AddPerkBonusForCharacter(Bow.StrongBows, val, true, ref val9);
								if (val.Tier >= 3)
								{
									PerkHelper.AddPerkBonusFromCaptain(Bow.StrongBows, val2, ref val9);
								}
								if (attackInformation.IsVictimAgentMount)
								{
									PerkHelper.AddPerkBonusForCharacter(Bow.HunterClan, val, true, ref val9);
								}
								PerkHelper.AddEpicPerkBonusForCharacter(Bow.Deadshot, val, DefaultSkills.Bow, false, ref val9, 200);
								goto IL_0a60;
							}
						}
						if (currentUsageItem2.RelevantSkill == DefaultSkills.Crossbow)
						{
							val6 = collisionData;
							if (((AttackCollisionData)(ref val6)).CollisionBoneIndex != -1)
							{
								int num7 = MBRandom.RandomInt(0, 7);
								((ExplainedNumber)(ref val9)).Add((float)num7, (TextObject)null, (TextObject)null);
								PerkHelper.AddPerkBonusForCharacter(Engineering.TorsionEngines, val, false, ref val9);
								if (attackInformation.IsVictimAgentMount)
								{
									PerkHelper.AddPerkBonusForCharacter(Crossbow.Unhorser, val, true, ref val9);
									PerkHelper.AddPerkBonusFromCaptain(Crossbow.Unhorser, val2, ref val9);
								}
								if (attackInformation.IsHeadShot)
								{
									PerkHelper.AddPerkBonusForCharacter(Crossbow.Sheriff, val, true, ref val9);
								}
								if (!attackInformation.DoesVictimHaveMountAgent && currentUsageItem != null && currentUsageItem.RelevantSkill == DefaultSkills.Crossbow)
								{
									PerkHelper.AddPerkBonusFromCaptain(Crossbow.Sheriff, val2, ref val9);
								}
								PerkHelper.AddPerkBonusFromCaptain(Crossbow.HammerBolts, val2, ref val9);
								PerkHelper.AddPerkBonusFromCaptain(Engineering.DreadfulSieger, val2, ref val9);
								PerkHelper.AddEpicPerkBonusForCharacter(Crossbow.MightyPull, val, DefaultSkills.Crossbow, false, ref val9, 200);
								goto IL_0a60;
							}
						}
						if (currentUsageItem2.RelevantSkill == DefaultSkills.Throwing)
						{
							int num8 = MBRandom.RandomInt(0, 7);
							((ExplainedNumber)(ref val9)).Add((float)num8, (TextObject)null, (TextObject)null);
							int effectiveSkill5 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackerAgentOrigin, attackerFormation, DefaultSkills.Throwing);
							((ExplainedNumber)(ref val9)).AddFactor((float)effectiveSkill5 * 0.46f * 0.01f, (TextObject)null);
							if (flag)
							{
								PerkHelper.AddPerkBonusForCharacter(Throwing.ShieldBreaker, val, true, ref val9);
								PerkHelper.AddPerkBonusFromCaptain(Throwing.ShieldBreaker, val2, ref val9);
								if ((int)currentUsageItem2.WeaponClass == 19)
								{
									PerkHelper.AddPerkBonusForCharacter(Throwing.Splinters, val, true, ref val9);
								}
								PerkHelper.AddPerkBonusFromCaptain(Throwing.Splinters, val2, ref val9);
							}
							if (attackInformation.IsVictimAgentMount)
							{
								PerkHelper.AddPerkBonusForCharacter(Throwing.Hunter, val, true, ref val9);
								PerkHelper.AddPerkBonusFromCaptain(Throwing.Hunter, val2, ref val9);
							}
							if (attackInformation.DoesAttackerHaveMountAgent)
							{
								PerkHelper.AddPerkBonusFromCaptain(Throwing.MountedSkirmisher, val2, ref val9);
							}
							else
							{
								PerkHelper.AddPerkBonusFromCaptain(Throwing.Impale, val2, ref val9);
							}
							if (attackInformation.DoesVictimHaveMountAgent)
							{
								PerkHelper.AddPerkBonusFromCaptain(Throwing.KnockOff, val2, ref val9);
							}
							if (attackInformation.VictimAgentHealth <= attackInformation.VictimAgentMaxHealth * 0.5f)
							{
								PerkHelper.AddPerkBonusForCharacter(Throwing.LastHit, val, true, ref val9);
							}
							if (attackInformation.IsHeadShot)
							{
								PerkHelper.AddPerkBonusForCharacter(Throwing.HeadHunter, val, true, ref val9);
							}
							PerkHelper.AddEpicPerkBonusForCharacter(Throwing.UnstoppableForce, val, DefaultSkills.Throwing, false, ref val9, 200);
						}
						goto IL_0a60;
					}
					goto IL_0a8c;
				}
				goto IL_0ad2;
			}
			goto IL_0cde;
		}
		goto IL_101f;
		IL_0ad2:
		if (attackInformation.DoesAttackerHaveMountAgent)
		{
			PerkHelper.AddPerkBonusFromCaptain(Polearm.Cavalry, val2, ref val9);
			val6 = collisionData;
			if (((AttackCollisionData)(ref val6)).IsHorseCharge)
			{
				PerkHelper.AddPerkBonusForCharacter(Riding.FullSpeed, val, true, ref val9);
				PerkHelper.AddPerkBonusFromCaptain(Riding.FullSpeed, val2, ref val9);
				if (val.GetPerkValue(Riding.TheWayOfTheSaddle))
				{
					float num9 = Math.Max((float)MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackInformation.AttackerAgentOrigin, attackInformation.AttackerFormation, DefaultSkills.Riding) - Riding.TheWayOfTheSaddle.PrimaryBonus, 0f);
					num9 *= Riding.TheWayOfTheSaddle.SecondaryBonus / 10f;
					((ExplainedNumber)(ref val9)).Add(num9, (TextObject)null, (TextObject)null);
				}
			}
		}
		else
		{
			PerkHelper.AddPerkBonusFromCaptain(TwoHanded.HeadBasher, val2, ref val9);
			PerkHelper.AddPerkBonusFromCaptain(TwoHanded.RecklessCharge, val2, ref val9);
			PerkHelper.AddPerkBonusFromCaptain(Polearm.Pikeman, val2, ref val9);
			if (attackInformation.DoesVictimHaveMountAgent)
			{
				PerkHelper.AddPerkBonusFromCaptain(Polearm.Braced, val2, ref val9);
			}
		}
		if (currentUsageItem2 == null)
		{
			val6 = collisionData;
			if (((AttackCollisionData)(ref val6)).IsAlternativeAttack && val.GetPerkValue(Athletics.StrongLegs))
			{
				((ExplainedNumber)(ref val9)).AddFactor(1f, (TextObject)null);
			}
		}
		if (flag)
		{
			PerkHelper.AddPerkBonusFromCaptain(Engineering.WallBreaker, val2, ref val9);
		}
		val6 = collisionData;
		if (((AttackCollisionData)(ref val6)).EntityExists)
		{
			PerkHelper.AddPerkBonusFromCaptain(TwoHanded.Vandal, val2, ref val9);
		}
		if (val3 != null)
		{
			PerkHelper.AddPerkBonusFromCaptain(Tactics.Coaching, val2, ref val9);
			if (((BasicCultureObject)val3.Culture).IsBandit)
			{
				PerkHelper.AddPerkBonusFromCaptain(Tactics.LawKeeper, val2, ref val9);
			}
			if (attackInformation.DoesAttackerHaveMountAgent && !attackInformation.DoesVictimHaveMountAgent)
			{
				PerkHelper.AddPerkBonusFromCaptain(Tactics.Gensdarmes, val2, ref val9);
			}
		}
		if (((BasicCultureObject)val.Culture).IsBandit)
		{
			PerkHelper.AddPerkBonusFromCaptain(Roguery.PartnersInCrime, val2, ref val9);
		}
		goto IL_0cde;
		IL_101f:
		return Math.Max(0f, val7);
		IL_0a8c:
		val8 = weapon;
		if (((MissionWeapon)(ref val8)).Item != null)
		{
			val8 = weapon;
			if (((MissionWeapon)(ref val8)).Item.IsCivilian)
			{
				PerkHelper.AddPerkBonusForCharacter(Roguery.Carver, val, true, ref val9);
			}
		}
		goto IL_0ad2;
		IL_0cde:
		((ExplainedNumber)(ref val9))._002Ector(((ExplainedNumber)(ref val9)).ResultNumber, false, (TextObject)null);
		bool flag4 = currentUsageItem2 != null && currentUsageItem2.RelevantSkill == DefaultSkills.Crossbow;
		if (attackInformation.DoesAttackerHaveMountAgent && !flag4)
		{
			int effectiveSkill6 = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill((BasicCharacterObject)(object)val, attackerAgentOrigin, attackerFormation, DefaultSkills.Riding);
			float num10 = -0.01f * Math.Max(0f, DefaultSkillEffects.HorseWeaponDamagePenalty.GetPrimaryValue(effectiveSkill6));
			((ExplainedNumber)(ref val9)).AddFactor(num10, (TextObject)null);
		}
		if (val3 != null)
		{
			if (currentUsageItem2 != null)
			{
				if (currentUsageItem2.IsConsumable)
				{
					PerkHelper.AddPerkBonusForCharacter(Bow.SkirmishPhaseMaster, val3, true, ref val9);
					PerkHelper.AddPerkBonusFromCaptain(Throwing.Skirmisher, val4, ref val9);
					if (((BasicCharacterObject)val3).IsRanged)
					{
						PerkHelper.AddPerkBonusFromCaptain(Bow.SkirmishPhaseMaster, val4, ref val9);
					}
					if (currentUsageItem != null)
					{
						if ((int)currentUsageItem.WeaponClass == 16)
						{
							PerkHelper.AddPerkBonusForCharacter(Crossbow.CounterFire, val3, true, ref val9);
							PerkHelper.AddPerkBonusFromCaptain(Crossbow.CounterFire, val4, ref val9);
						}
						else if (currentUsageItem.RelevantSkill == DefaultSkills.Throwing)
						{
							PerkHelper.AddPerkBonusForCharacter(Throwing.Skirmisher, val3, true, ref val9);
						}
					}
				}
				else if (currentUsageItem2.IsMeleeWeapon && val4 != null)
				{
					Formation victimFormation = attackInformation.VictimFormation;
					if (victimFormation != null && (int)victimFormation.ArrangementOrder.OrderEnum == 5)
					{
						PerkHelper.AddPerkBonusFromCaptain(OneHanded.Basher, val4, ref val9);
					}
				}
			}
			if (flag)
			{
				PerkHelper.AddPerkBonusForCharacter(OneHanded.SteelCoreShields, val3, true, ref val9);
				if (!attackInformation.DoesVictimHaveMountAgent)
				{
					PerkHelper.AddPerkBonusFromCaptain(OneHanded.SteelCoreShields, val4, ref val9);
				}
				val6 = collisionData;
				if (((AttackCollisionData)(ref val6)).AttackBlockedWithShield)
				{
					val6 = collisionData;
					if (!((AttackCollisionData)(ref val6)).CorrectSideShieldBlock)
					{
						PerkHelper.AddPerkBonusForCharacter(OneHanded.ShieldWall, val3, true, ref val9);
					}
				}
			}
			val6 = collisionData;
			if (((AttackCollisionData)(ref val6)).IsHorseCharge)
			{
				PerkHelper.AddPerkBonusForCharacter(Polearm.SureFooted, val3, true, ref val9);
				PerkHelper.AddPerkBonusForCharacter(Athletics.Braced, val3, true, ref val9);
				if (val4 != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(Polearm.SureFooted, val4, ref val9);
					PerkHelper.AddPerkBonusFromCaptain(Athletics.Braced, val4, ref val9);
				}
			}
			val6 = collisionData;
			if (((AttackCollisionData)(ref val6)).IsFallDamage)
			{
				PerkHelper.AddPerkBonusForCharacter(Athletics.StrongLegs, val3, true, ref val9);
			}
			PerkHelper.AddPerkBonusFromCaptain(Tactics.EliteReserves, val4, ref val9);
		}
		if (attackInformation.AttackerAgentCharacter != null && attackInformation.VictimAgentCharacter != null)
		{
			val5 = weapon;
			if (((MissionWeapon)(ref val5)).CurrentUsageItem != null && !currentUsageItem2.IsConsumable && ((int)currentUsageItem2.SwingDamageType == 2 || (int)currentUsageItem2.ThrustDamageType == 2))
			{
				float num11 = ((ExplainedNumber)(ref val9)).ResultNumber * ((float)(((BasicCharacterObject)val3).Level / 2) * 0.01f);
				((ExplainedNumber)(ref val9)).Add(0f - num11, (TextObject)null, (TextObject)null);
			}
		}
		val7 = ((ExplainedNumber)(ref val9)).ResultNumber;
		goto IL_101f;
		IL_0a60:
		if (attackInformation.DoesAttackerHaveMountAgent)
		{
			PerkHelper.AddPerkBonusForCharacter(Riding.HorseArcher, val, true, ref val9);
			PerkHelper.AddPerkBonusFromCaptain(Riding.HorseArcher, val2, ref val9);
		}
		goto IL_0a8c;
	}
}
