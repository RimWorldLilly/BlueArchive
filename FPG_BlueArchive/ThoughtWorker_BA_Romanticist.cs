using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000048 RID: 72
	public class ThoughtWorker_BA_Romanticist : ThoughtWorker
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00008224 File Offset: 0x00006424
		protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn other)
		{
			if (!p.RaceProps.Humanlike)
			{
				return false;
			}
			if (!RelationsUtility.PawnsKnowEachOther(p, other))
			{
				return false;
			}
			return other.story.traits.HasTrait(BA_TraitDefOf.BA_Romanticist);
		}
	}
}
