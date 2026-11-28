using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000005 RID: 5
	internal class CompAbilityEffect_LaunchProjectileCharges : CompAbilityEffect
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002639 File Offset: 0x00000839
		private Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002648 File Offset: 0x00000848
		private CompWeaponCharges Comp
		{
			get
			{
				if (this.Caster == null || this.Caster.equipment.Primary == null || !this.Caster.equipment.Primary.HasComp<CompWeaponCharges>())
				{
					return null;
				}
				return this.Caster.equipment.Primary.GetComp<CompWeaponCharges>();
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000269D File Offset: 0x0000089D
		public new CompProperties_AbilityLaunchProjectileCharges Props
		{
			get
			{
				return (CompProperties_AbilityLaunchProjectileCharges)this.props;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000026AA File Offset: 0x000008AA
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			this.LaunchProjectileWithCharge(target);
			this.Comp.ConsumeCharge();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000026C8 File Offset: 0x000008C8
		private void LaunchProjectileWithCharge(LocalTargetInfo target)
		{
			int stage = this.Comp.Stage;
			if (stage >= 0 && stage < this.Props.stageProjectiles.Count)
			{
				ThingDef def = this.Props.stageProjectiles[stage];
				Pawn caster = this.Caster;
				((Projectile)GenSpawn.Spawn(def, caster.Position, caster.Map, WipeMode.Vanish)).Launch(caster, caster.DrawPos, target, target, ProjectileHitFlags.IntendedTarget, false, null, null);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002739 File Offset: 0x00000939
		public override bool AICanTargetNow(LocalTargetInfo target)
		{
			return target.Pawn != null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002745 File Offset: 0x00000945
		public override void CompTick()
		{
			base.CompTick();
			CompWeaponCharges comp = this.Comp;
			if (comp == null)
			{
				return;
			}
			comp.CompTick();
		}
	}
}
