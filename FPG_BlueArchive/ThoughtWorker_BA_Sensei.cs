using System;
using FixedPawnGenerate;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200004A RID: 74
	public class ThoughtWorker_BA_Sensei : ThoughtWorker
	{
		// Token: 0x0600011D RID: 285 RVA: 0x00008350 File Offset: 0x00006550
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
			FixedPawnDef fixedPawnDef = PawnExtension.GetFixedPawnDef(p);
			if (fixedPawnDef == null || !fixedPawnDef.tags.Contains("BlueArchive"))
			{
				return false;
			}
			return other.story.traits.HasTrait(BA_TraitDefOf.BA_Sensei);
		}
	}
}
