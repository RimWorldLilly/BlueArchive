using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace FPG_BlueArchive
{
	// Token: 0x0200002B RID: 43
	[HarmonyPatch(typeof(LearningUtility), "LearningRateFactor")]
	internal static class BA_LearningRateFactorHarmony
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x00005944 File Offset: 0x00003B44
		private static void Postfix(ref float __result, Pawn pawn)
		{
			Job curJob = pawn.CurJob;
			if (curJob.targetA.HasThing && curJob.targetA.Thing.def == ThingDefOf.SchoolDesk)
			{
				Pawn pawn2 = curJob.targetB.Thing as Pawn;
				if (pawn2 != null && pawn2.story.traits.HasTrait(BA_TraitDefOf.BA_Teacher))
				{
					__result *= 1.2f;
				}
			}
		}
	}
}
