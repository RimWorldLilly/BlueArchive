using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000047 RID: 71
	public class ThoughtWorker_BA_MascotPresence : ThoughtWorker
	{
		// Token: 0x06000117 RID: 279 RVA: 0x00008140 File Offset: 0x00006340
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
				if (pawn != p && pawn.story.traits.HasTrait(BA_TraitDefOf.BA_Mascot) && !pawn.HostileTo(p))
				{
					return ThoughtState.ActiveWithReason(this.def.stages[0].description.Formatted(pawn.Named("PAWN")));
				}
			}
			return false;
		}
	}
}
