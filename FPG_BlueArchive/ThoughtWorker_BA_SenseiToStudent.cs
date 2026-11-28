using System;
using FixedPawnGenerate;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200004C RID: 76
	internal class ThoughtWorker_BA_SenseiToStudent : ThoughtWorker
	{
		// Token: 0x06000121 RID: 289 RVA: 0x000084D0 File Offset: 0x000066D0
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
			if (!p.story.traits.HasTrait(BA_TraitDefOf.BA_Sensei))
			{
				return false;
			}
			FixedPawnDef fixedPawnDef = PawnExtension.GetFixedPawnDef(other);
			if (fixedPawnDef == null || !fixedPawnDef.tags.Contains("BlueArchive"))
			{
				return false;
			}
			return true;
		}
	}
}
