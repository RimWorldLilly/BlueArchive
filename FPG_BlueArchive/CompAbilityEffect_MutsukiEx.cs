using System;
using System.Collections.Generic;
using FPG_BlueArchive.Misc;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000007 RID: 7
	internal class CompAbilityEffect_MutsukiEx : CompAbilityEffect
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000295D File Offset: 0x00000B5D
		private Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000296A File Offset: 0x00000B6A
		private new CompProperties_MutsukiEx Props
		{
			get
			{
				return (CompProperties_MutsukiEx)this.props;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002978 File Offset: 0x00000B78
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			if (this.Props.projectileDef != null)
			{
				Pawn pawn = this.parent.pawn;
				Vector3 normalized = (target.Cell - this.Caster.Position).ToVector3().normalized;
				Vector3 item = new Vector3(-normalized.z, 0f, normalized.x) * this.Props.gap;
				Vector3 item2 = new Vector3(normalized.z, 0f, -normalized.x) * this.Props.gap;
				Projectile_MutsukiEx projectile_MutsukiEx = (Projectile_MutsukiEx)GenSpawn.Spawn(this.Props.projectileDef, pawn.Position, pawn.Map, WipeMode.Vanish);
				projectile_MutsukiEx.subProjectile = this.Props.subProjectileDef;
				projectile_MutsukiEx.targetVecs = new List<Vector3>
				{
					item,
					item2
				};
				projectile_MutsukiEx.Launch(pawn, pawn.DrawPos, target, target, ProjectileHitFlags.IntendedTarget, false, null, null);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002A84 File Offset: 0x00000C84
		public override void DrawEffectPreview(LocalTargetInfo target)
		{
			base.DrawEffectPreview(target);
			if (this.Props.projectileDef == null)
			{
				return;
			}
			List<IntVec3> list = new List<IntVec3>();
			foreach (LocalTargetInfo localTargetInfo in GenDrawUtility.GetAreaMutsuki((target.Cell - this.Caster.Position).ToVector3().normalized, target, this.Props.gap))
			{
				if (localTargetInfo.IsValid && localTargetInfo.Cell.InBounds(this.Caster.Map))
				{
					list.AddRange(GenRadial.RadialCellsAround(localTargetInfo.Cell, this.Props.projectileDef.projectile.explosionRadius, true));
				}
			}
			GenDraw.DrawFieldEdges(list);
		}
	}
}
