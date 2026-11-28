using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000025 RID: 37
	[HarmonyPatch(typeof(PregnancyUtility), "ApplyBirthOutcome")]
	internal static class BA_BirthHarmony
	{
		// Token: 0x060000AF RID: 175 RVA: 0x000057B8 File Offset: 0x000039B8
		private static void Postfix(ref Thing __result, Pawn geneticMother)
		{
			XenotypeDef named = DefDatabase<XenotypeDef>.GetNamed("KivotosStudent", false);
			if (named == null)
			{
				return;
			}
			XenotypeDef xenotypeDef;
			if (geneticMother == null)
			{
				xenotypeDef = null;
			}
			else
			{
				Pawn_GeneTracker genes = geneticMother.genes;
				xenotypeDef = ((genes != null) ? genes.Xenotype : null);
			}
			if (xenotypeDef != named)
			{
				return;
			}
			Pawn pawn = __result as Pawn;
			if (pawn == null || pawn.gender != Gender.Female)
			{
				return;
			}
			pawn.genes.SetXenotypeDirect(named);
			pawn.genes.ClearXenogenes();
			foreach (GeneDef geneDef in named.genes)
			{
				pawn.genes.AddGene(geneDef, false);
			}
			GeneDef named2 = DefDatabase<GeneDef>.GetNamed("KivotosStudentBalance", false);
			GeneDef named3 = DefDatabase<GeneDef>.GetNamed("BA_KivotosStudentGeneral", false);
			if (named2 == null || named3 == null)
			{
				return;
			}
			Gene gene = pawn.genes.GetGene(named2);
			if (gene != null)
			{
				pawn.genes.RemoveGene(gene);
				pawn.genes.AddGene(named3, false);
			}
		}
	}
}
