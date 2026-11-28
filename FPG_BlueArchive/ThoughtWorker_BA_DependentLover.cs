using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000044 RID: 68
	internal class ThoughtWorker_BA_DependentLover : ThoughtWorker
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00007E74 File Offset: 0x00006074
		protected override ThoughtState CurrentStateInternal(Pawn p)
		{
			if (p.MapHeld == null)
			{
				return false;
			}
			if (!p.IsPlayerControlled && !p.IsPrisonerOfColony)
			{
				return false;
			}
			if (!p.story.traits.HasTrait(BA_TraitDefOf.BA_DependentLover))
			{
				return false;
			}
			DirectPawnRelation directPawnRelation = p.relations.DirectRelations.Find((DirectPawnRelation x) => x.def == PawnRelationDefOf.Lover || x.def == PawnRelationDefOf.Spouse || x.def == PawnRelationDefOf.Fiance);
			Pawn pawn = (directPawnRelation != null) ? directPawnRelation.otherPawn : null;
			if (pawn == null)
			{
				return false;
			}
			if (pawn.Dead || pawn.Destroyed)
			{
				return ThoughtState.ActiveAtStage(2);
			}
			if (pawn.MapHeld != p.MapHeld)
			{
				return ThoughtState.ActiveAtStage(1);
			}
			if (pawn.MapHeld == p.MapHeld)
			{
				return ThoughtState.ActiveAtStage(0);
			}
			return ThoughtState.Inactive;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00007F51 File Offset: 0x00006151
		public override string PostProcessLabel(Pawn p, string label)
		{
			Pawn lover = this.GetLover(p);
			return label.Formatted((lover != null) ? lover.Named("PAWN") : "null");
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00007F7F File Offset: 0x0000617F
		public override string PostProcessDescription(Pawn p, string description)
		{
			Pawn lover = this.GetLover(p);
			return description.Formatted((lover != null) ? lover.Named("PAWN") : "null");
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007FAD File Offset: 0x000061AD
		private Pawn GetLover(Pawn pawn)
		{
			DirectPawnRelation directPawnRelation = pawn.relations.DirectRelations.Find((DirectPawnRelation x) => x.def == PawnRelationDefOf.Lover || x.def == PawnRelationDefOf.Spouse || x.def == PawnRelationDefOf.Fiance);
			if (directPawnRelation == null)
			{
				return null;
			}
			return directPawnRelation.otherPawn;
		}
	}
}
