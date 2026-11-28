using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200003F RID: 63
	internal class Projectile_HolyGrenade : Projectile_Explosive
	{
		// Token: 0x060000FD RID: 253 RVA: 0x0000723C File Offset: 0x0000543C
		protected override void Explode()
		{
			Map map = base.Map;
			this.Destroy(DestroyMode.Vanish);
			if (this.def.projectile.explosionEffect != null)
			{
				Effecter effecter = this.def.projectile.explosionEffect.Spawn();
				if (this.def.projectile.explosionEffectLifetimeTicks != 0)
				{
					map.effecterMaintainer.AddEffecterToMaintain(effecter, IntVec3Utility.ToIntVec3(base.Position.ToVector3()), this.def.projectile.explosionEffectLifetimeTicks);
				}
				else
				{
					effecter.Trigger(new TargetInfo(base.Position, map, false), new TargetInfo(base.Position, map, false), -1);
					effecter.Cleanup();
				}
			}
			IntVec3 position = base.Position;
			float explosionRadius = this.def.projectile.explosionRadius;
			Thing launcher = this.launcher;
			int damageAmount = this.DamageAmount;
			float armorPenetration = this.ArmorPenetration;
			SoundDef soundExplode = this.def.projectile.soundExplode;
			ThingDef equipmentDef = this.equipmentDef;
			ThingDef def = this.def;
			ThingDef postExplosionSpawnThingDefWater = this.def.projectile.postExplosionSpawnThingDefWater;
			float postExplosionSpawnChance = this.def.projectile.postExplosionSpawnChance;
			int postExplosionSpawnThingCount = this.def.projectile.postExplosionSpawnThingCount;
			GasType? postExplosionGasType = this.def.projectile.postExplosionGasType;
			ThingDef preExplosionSpawnThingDef = this.def.projectile.preExplosionSpawnThingDef;
			float preExplosionSpawnChance = this.def.projectile.preExplosionSpawnChance;
			int preExplosionSpawnThingCount = this.def.projectile.preExplosionSpawnThingCount;
			bool applyDamageToExplosionCellsNeighbors = this.def.projectile.applyDamageToExplosionCellsNeighbors;
			float explosionChanceToStartFire = this.def.projectile.explosionChanceToStartFire;
			bool explosionDamageFalloff = this.def.projectile.explosionDamageFalloff;
			Vector3Utility.AngleToFlat(this.origin, this.destination);
			float screenShakeFactor = this.def.projectile.screenShakeFactor;
			bool doExplosionVFX = this.def.projectile.doExplosionVFX;
			Pawn pawn = launcher as Pawn;
			foreach (Thing thing in GenRadial.RadialDistinctThingsAround(position, map, explosionRadius, true))
			{
				Pawn pawn2 = thing as Pawn;
				if (pawn2 != null)
				{
					if (pawn2.Faction == Faction.OfPlayer)
					{
						using (IEnumerator<Hediff> enumerator2 = (from x in pawn2.health.hediffSet.hediffs
						where x is Hediff_Injury
						select x).GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Hediff hediff = enumerator2.Current;
								Hediff hediff2 = (Hediff_Injury)hediff;
								float num = 0.3f;
								if (pawn != null && pawn.skills != null)
								{
									float num2 = Mathf.Clamp01((float)pawn.skills.GetSkill(SkillDefOf.Medicine).Level / 18f);
									num += num2 * 0.7f;
								}
								hediff2.Tended(num, 0.9f, 1);
							}
							continue;
						}
					}
					DamageInfo dinfo = new DamageInfo(this.def.projectile.damageDef, (float)damageAmount, armorPenetration, -1f, launcher, null, equipmentDef, DamageInfo.SourceCategory.ThingOrUnknown, null, true, true, QualityCategory.Normal, true);
					pawn2.TakeDamage(dinfo);
				}
			}
			GenExplosion.DoExplosion(position, map, explosionRadius, DamageDefOf.Bomb, launcher, 0, -1f, soundExplode, null, null, null, null, 0f, 1, null, false, null, 0f, 1, 0f, false, null, null, null, true, 1f, 0f, true, null, 1f, null, null);
			if (this.def.projectile.filth != null && this.def.projectile.filthCount.TrueMax > 0 && !base.Position.Filled(map))
			{
				FilthMaker.TryMakeFilth(base.Position, map, this.def.projectile.filth, this.def.projectile.filthCount.RandomInRange, FilthSourceFlags.None, true);
			}
		}
	}
}
