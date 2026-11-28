using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000049 RID: 73
	public class ThoughtWorker_BA_RomanticistPresence : ThoughtWorker
	{
		// Token: 0x0600011B RID: 283 RVA: 0x0000826C File Offset: 0x0000646C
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
			foreach (Pawn pawn in p.MapHeld.mapPawns.FreeColonistsSpawned)
			{
				if (pawn != p && pawn.story.traits.HasTrait(BA_TraitDefOf.BA_Romanticist) && !pawn.HostileTo(p))
				{
					return ThoughtState.ActiveWithReason(this.def.stages[0].description.Formatted(pawn.Named("PAWN")));
				}
			}
			return false;
		}
	}
}
