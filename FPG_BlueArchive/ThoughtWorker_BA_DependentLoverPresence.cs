using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000045 RID: 69
	internal class ThoughtWorker_BA_DependentLoverPresence : ThoughtWorker
	{
		// Token: 0x06000110 RID: 272 RVA: 0x00007FF4 File Offset: 0x000061F4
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
			Pawn lover = this.GetLover(p);
			if (lover != null && lover.story.traits.HasTrait(BA_TraitDefOf.BA_DependentLover))
			{
				return ThoughtState.ActiveAtStage(0);
			}
			return false;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00008056 File Offset: 0x00006256
		public override string PostProcessDescription(Pawn p, string description)
		{
			Pawn lover = this.GetLover(p);
			return description.Formatted((lover != null) ? lover.Named("PAWN") : "null");
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008084 File Offset: 0x00006284
		public override string PostProcessLabel(Pawn p, string label)
		{
			Pawn lover = this.GetLover(p);
			return label.Formatted((lover != null) ? lover.Named("PAWN") : "null");
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000080B2 File Offset: 0x000062B2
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
