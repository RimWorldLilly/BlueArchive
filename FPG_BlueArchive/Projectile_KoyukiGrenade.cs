using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000040 RID: 64
	internal class Projectile_KoyukiGrenade : Projectile_Explosive
	{
		// Token: 0x060000FF RID: 255 RVA: 0x00007670 File Offset: 0x00005870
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
			DamageDef damageDef = this.GetDamageDef();
			Thing launcher = this.launcher;
			int damageAmount = this.DamageAmount;
			float armorPenetration = this.ArmorPenetration;
			SoundDef soundExplode = this.def.projectile.soundExplode;
			ThingDef equipmentDef = this.equipmentDef;
			ThingDef def = this.def;
			Thing thing = this.intendedTarget.Thing;
			ThingDef thingDef = this.def.projectile.postExplosionSpawnThingDef ?? this.def.projectile.filth;
			ThingDef postExplosionSpawnThingDefWater = this.def.projectile.postExplosionSpawnThingDefWater;
			float postExplosionSpawnChance = this.def.projectile.postExplosionSpawnChance;
			int postExplosionSpawnThingCount = this.def.projectile.postExplosionSpawnThingCount;
			GasType? postExplosionGasType = this.def.projectile.postExplosionGasType;
			ThingDef preExplosionSpawnThingDef = this.def.projectile.preExplosionSpawnThingDef;
			float preExplosionSpawnChance = this.def.projectile.preExplosionSpawnChance;
			int preExplosionSpawnThingCount = this.def.projectile.preExplosionSpawnThingCount;
			bool applyDamageToExplosionCellsNeighbors = this.def.projectile.applyDamageToExplosionCellsNeighbors;
			ThingDef thingDef2 = preExplosionSpawnThingDef;
			float num = preExplosionSpawnChance;
			int num2 = preExplosionSpawnThingCount;
			float explosionChanceToStartFire = this.def.projectile.explosionChanceToStartFire;
			bool explosionDamageFalloff = this.def.projectile.explosionDamageFalloff;
			float? num3 = new float?(Vector3Utility.AngleToFlat(this.origin, this.destination));
			FloatRange? floatRange = null;
			float expolosionPropagationSpeed = this.def.projectile.damageDef.expolosionPropagationSpeed;
			float screenShakeFactor = this.def.projectile.screenShakeFactor;
			GenExplosion.DoExplosion(position, map, explosionRadius, damageDef, launcher, damageAmount, armorPenetration, soundExplode, equipmentDef, def, thing, thingDef, postExplosionSpawnChance, postExplosionSpawnThingCount, postExplosionGasType, applyDamageToExplosionCellsNeighbors, thingDef2, num, num2, explosionChanceToStartFire, explosionDamageFalloff, num3, null, floatRange, this.def.projectile.doExplosionVFX, expolosionPropagationSpeed, 0f, true, postExplosionSpawnThingDefWater, screenShakeFactor, null, null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007904 File Offset: 0x00005B04
		protected DamageDef GetDamageDef()
		{
			ModExtension_RandomGrenade modExtension = this.def.GetModExtension<ModExtension_RandomGrenade>();
			List<DamageDef> list = (modExtension != null) ? modExtension.randomDamages : null;
			if (list.NullOrEmpty<DamageDef>())
			{
				Log.Error("KoyukiGrenade has no random damages defined. using Bomb as default.");
				return DamageDefOf.Bomb;
			}
			return list.RandomElement<DamageDef>();
		}
	}
}
