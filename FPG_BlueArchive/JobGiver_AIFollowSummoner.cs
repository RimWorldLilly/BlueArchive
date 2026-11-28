using System;
using RimWorld;
using Verse;
using Verse.AI;

namespace FPG_BlueArchive
{
	// Token: 0x02000035 RID: 53
	internal class JobGiver_AIFollowSummoner : JobGiver_AIFollowPawn
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005F42 File Offset: 0x00004142
		protected override int FollowJobExpireInterval
		{
			get
			{
				return 200;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005F49 File Offset: 0x00004149
		protected override Pawn GetFollowee(Pawn pawn)
		{
			CompSummon comp = pawn.GetComp<CompSummon>();
			if (comp == null)
			{
				return null;
			}
			return comp.summoner;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005F5C File Offset: 0x0000415C
		protected override float GetRadius(Pawn pawn)
		{
			return 5f;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005F63 File Offset: 0x00004163
		protected override Job TryGiveJob(Pawn pawn)
		{
			CompSummon comp = pawn.GetComp<CompSummon>();
			if (((comp != null) ? comp.summoner : null) == null)
			{
				return null;
			}
			return base.TryGiveJob(pawn);
		}
	}
}
