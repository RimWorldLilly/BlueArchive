using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000042 RID: 66
	internal class Projectile_PiercingShot : Bullet
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00007A78 File Offset: 0x00005C78
		public override void Tick()
		{
			base.Tick();
			if (this.landed || base.Map == null)
			{
				return;
			}
			IntVec3 position = base.Position;
			ProjectileProperties projectile = this.def.projectile;
			foreach (Thing thing in GenRadial.RadialDistinctThingsAround(base.Position, base.Map, projectile.explosionRadius, true))
			{
				Pawn pawn = thing as Pawn;
				if (pawn != null && !this.damagedPawn.Contains(pawn) && pawn != this.launcher)
				{
					this.damagedPawn.Add(pawn);
					BattleLogEntry_RangedImpact battleLogEntry_RangedImpact = new BattleLogEntry_RangedImpact(this.launcher, pawn, this.intendedTarget.Thing, this.equipmentDef, this.def, this.targetCoverDef);
					Find.BattleLog.Add(battleLogEntry_RangedImpact);
					Pawn pawn2 = this.launcher as Pawn;
					bool flag = pawn2 == null || !pawn.Drafted;
					DamageInfo dinfo = new DamageInfo(this.def.projectile.damageDef, (float)this.DamageAmount, this.ArmorPenetration, this.ExactRotation.eulerAngles.y, pawn2, null, this.equipmentDef, DamageInfo.SourceCategory.ThingOrUnknown, this.intendedTarget.Thing, flag, true, QualityCategory.Normal, true);
					dinfo.SetWeaponQuality(this.equipmentQuality);
					pawn.TakeDamage(dinfo).AssociateWithLog(battleLogEntry_RangedImpact);
					Pawn_StanceTracker stances = pawn.stances;
					if (stances != null)
					{
						stances.stagger.Notify_BulletImpact(this);
					}
				}
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007C1C File Offset: 0x00005E1C
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Collections.Look<Pawn>(ref this.damagedPawn, "damagedPawn", LookMode.Reference);
			if (Scribe.mode == LoadSaveMode.LoadingVars && this.damagedPawn == null)
			{
				this.damagedPawn = new HashSet<Pawn>();
			}
			if (Scribe.mode == LoadSaveMode.PostLoadInit)
			{
				this.damagedPawn.RemoveWhere((Pawn p) => p == null);
			}
		}

		// Token: 0x0400007F RID: 127
		private HashSet<Pawn> damagedPawn = new HashSet<Pawn>();
	}
}
