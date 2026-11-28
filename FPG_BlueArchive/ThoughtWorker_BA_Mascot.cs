using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000046 RID: 70
	public class ThoughtWorker_BA_Mascot : ThoughtWorker
	{
		// Token: 0x06000115 RID: 277 RVA: 0x000080F6 File Offset: 0x000062F6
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
			return other.story.traits.HasTrait(BA_TraitDefOf.BA_Mascot);
		}
	}
}
