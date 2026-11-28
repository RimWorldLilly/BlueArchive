using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000032 RID: 50
	internal class InteractionWorker_Mesugaki : InteractionWorker
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00005E68 File Offset: 0x00004068
		public override float RandomSelectionWeight(Pawn initiator, Pawn recipient)
		{
			if (!initiator.story.traits.HasTrait(BA_TraitDefOf.BA_Mesugaki))
			{
				return 0f;
			}
			if (recipient.ageTracker.AgeBiologicalYears <= initiator.ageTracker.AgeBiologicalYears || recipient.gender != Gender.Male)
			{
				return 0f;
			}
			float result = 0.5f;
			if (recipient.story.traits.HasTrait(BA_TraitDefOf.BA_Sensei))
			{
				result = 1f;
			}
			return result;
		}
	}
}
