using System;
using FixedPawnGenerate;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200004B RID: 75
	public class ThoughtWorker_BA_SenseiPresence : ThoughtWorker
	{
		// Token: 0x0600011F RID: 287 RVA: 0x000083C8 File Offset: 0x000065C8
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
			FixedPawnDef fixedPawnDef = PawnExtension.GetFixedPawnDef(p);
			if (fixedPawnDef == null || !fixedPawnDef.tags.Contains("BlueArchive"))
			{
				return false;
			}
			foreach (Pawn pawn in p.MapHeld.mapPawns.FreeColonistsSpawned)
			{
				if (pawn != p && pawn.story.traits.HasTrait(BA_TraitDefOf.BA_Sensei) && !pawn.HostileTo(p))
				{
					return ThoughtState.ActiveWithReason(this.def.stages[0].description.Formatted(pawn.Named("PAWN")));
				}
			}
			return false;
		}
	}
}
