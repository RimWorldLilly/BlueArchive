using System;
using System.Collections.Generic;
using FPG_BlueArchive.Misc;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000006 RID: 6
	internal class CompAbilityEffect_LaunchProjectileTri : CompAbilityEffect
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002765 File Offset: 0x00000965
		private Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002772 File Offset: 0x00000972
		private new CompProperties_AbilityLaunchProjectileTri Props
		{
			get
			{
				return (CompProperties_AbilityLaunchProjectileTri)this.props;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002780 File Offset: 0x00000980
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			if (this.Props.projectileDef == null)
			{
				return;
			}
			foreach (LocalTargetInfo localTargetInfo in this.GetTargets(target))
			{
				if (localTargetInfo.IsValid && localTargetInfo.Cell.InBounds(this.Caster.Map))
				{
					((Projectile)GenSpawn.Spawn(this.Props.projectileDef, this.Caster.Position, this.Caster.Map, WipeMode.Vanish)).Launch(this.Caster, this.Caster.DrawPos, localTargetInfo, localTargetInfo, ProjectileHitFlags.IntendedTarget, false, null, null);
				}
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002850 File Offset: 0x00000A50
		public override void DrawEffectPreview(LocalTargetInfo target)
		{
			base.DrawEffectPreview(target);
			if (this.Props.projectileDef == null || this.Props.drawPreviewRadius <= 0f)
			{
				return;
			}
			List<IntVec3> list = new List<IntVec3>();
			foreach (LocalTargetInfo localTargetInfo in this.GetTargets(target))
			{
				if (localTargetInfo.IsValid && localTargetInfo.Cell.InBounds(this.Caster.Map))
				{
					list.AddRange(GenRadial.RadialCellsAround(localTargetInfo.Cell, this.Props.drawPreviewRadius, true));
				}
			}
			GenDraw.DrawFieldEdges(list);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002910 File Offset: 0x00000B10
		private List<LocalTargetInfo> GetTargets(LocalTargetInfo target)
		{
			return GenDrawUtility.GetAreaMutsuki((target.Cell - this.Caster.Position).ToVector3().normalized, target, this.Props.gap);
		}
	}
}
