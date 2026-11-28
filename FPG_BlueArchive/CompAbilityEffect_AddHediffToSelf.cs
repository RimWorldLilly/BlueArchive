using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000002 RID: 2
	internal class CompAbilityEffect_AddHediffToSelf : CompAbilityEffect
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public new CompProperties_AbilityAddHediffToSelf Props
		{
			get
			{
				return (CompProperties_AbilityAddHediffToSelf)this.props;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x0000205D File Offset: 0x0000025D
		private Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			BodyPartRecord part = null;
			if (this.Props.bodyPart != null)
			{
				List<BodyPartRecord> list = (from x in this.Caster.RaceProps.body.AllParts
				where x.def == this.Props.bodyPart
				select x).ToList<BodyPartRecord>();
				if (this.Props.bodyPartIndex < list.Count && this.Props.bodyPartIndex >= 0)
				{
					part = list[this.Props.bodyPartIndex];
				}
			}
			this.Caster.health.AddHediff(this.Props.hediffDef, part, null, null);
		}
	}
}
