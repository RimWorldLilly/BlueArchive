using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200003E RID: 62
	internal class PawnRenderNodeWorker_StudentHalo : PawnRenderNodeWorker_FlipWhenCrawling
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000718C File Offset: 0x0000538C
		public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
		{
			Pawn pawn = parms.pawn;
			return pawn != null && pawn.gender == Gender.Female && !pawn.Dead && !pawn.Downed && pawn.CurJobDef != JobDefOf.LayDown && pawn.CurJobDef != JobDefOf.LayDownResting && base.CanDrawNow(node, parms);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000071E0 File Offset: 0x000053E0
		public override Material GetFinalizedMaterial(PawnRenderNode node, PawnDrawParms parms)
		{
			Material material = base.GetMaterial(node, parms);
			Pawn_StoryTracker story = parms.pawn.story;
			material.color = (((story != null) ? story.favoriteColor : null) ?? Color.red);
			return material;
		}
	}
}
