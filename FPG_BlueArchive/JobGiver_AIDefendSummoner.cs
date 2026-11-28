using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000034 RID: 52
	internal class JobGiver_AIDefendSummoner : JobGiver_AIDefendPawn
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00005F20 File Offset: 0x00004120
		protected override Pawn GetDefendee(Pawn pawn)
		{
			CompSummon comp = pawn.GetComp<CompSummon>();
			if (comp == null)
			{
				return null;
			}
			return comp.summoner;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005F33 File Offset: 0x00004133
		protected override float GetFlagRadius(Pawn pawn)
		{
			return 5f;
		}
	}
}
