using System;
using System.Linq;
using FPG_BlueArchive.Extensions;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000003 RID: 3
	internal class CompAbilityEffect_ArtilleryStrike : CompAbilityEffect
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002133 File Offset: 0x00000333
		public new CompProperties_AbilityArtilleryStrike Props
		{
			get
			{
				return (CompProperties_AbilityArtilleryStrike)this.props;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002140 File Offset: 0x00000340
		public Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002150 File Offset: 0x00000350
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			Map map = this.Caster.Map;
			if (target.HasThing && target.Thing.Map != map)
			{
				return;
			}
			bool flag = false;
			Pawn pawn = (from x in map.mapPawns.FreeColonistsSpawned
			where x.story.traits.HasTrait(BA_TraitDefOf.BA_ArtilleryObserver)
			select x).FirstOrDefault<Pawn>();
			if (pawn.IsAvaliable() && pawn.Position.InHorDistOf(target.Cell, 100f))
			{
				flag = true;
			}
			Bombardment bombardment = (Bombardment)GenSpawn.Spawn(ThingDefOf.Bombardment, target.Cell, map, WipeMode.Vanish);
			bombardment.instigator = this.Caster;
			bombardment.weaponDef = null;
			bombardment.warmupTicks = this.Props.warmupTicks;
			bombardment.explosionCount = (flag ? ((int)((float)this.Props.shellCount * 1.5f)) : this.Props.shellCount);
			bombardment.bombIntervalTicks = this.Props.shellInterval;
			bombardment.impactAreaRadius = (flag ? (this.Props.radius * 0.7f) : this.Props.radius);
		}
	}
}
