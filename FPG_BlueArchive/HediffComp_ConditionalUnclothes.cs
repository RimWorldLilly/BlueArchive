using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200002E RID: 46
	internal class HediffComp_ConditionalUnclothes : HediffComp
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x000059CC File Offset: 0x00003BCC
		public override void CompPostTick(ref float severityAdjustment)
		{
			base.CompPostTick(ref severityAdjustment);
			if (!base.Pawn.story.traits.HasTrait(BA_TraitDefOf.BA_TrinitySexualJokeMaster))
			{
				this.parent.Severity = 0.1f;
				return;
			}
			this.parent.Severity = (this.Unclothed() ? 1f : 0.1f);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005A2C File Offset: 0x00003C2C
		public override bool CompDisallowVisible()
		{
			return !this.parent.CurStage.becomeVisible;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005A44 File Offset: 0x00003C44
		private bool Unclothed()
		{
			Pawn pawn = base.Pawn;
			if (pawn.apparel == null)
			{
				return true;
			}
			using (List<Apparel>.Enumerator enumerator = pawn.apparel.WornApparel.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.def.apparel.countsAsClothingForNudity)
					{
						return false;
					}
				}
			}
			return true;
		}
	}
}
