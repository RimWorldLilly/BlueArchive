using System;
using RimWorld.Planet;
using Verse;
using Verse.AI;

namespace FPG_BlueArchive
{
	// Token: 0x02000037 RID: 55
	internal class JobGiver_ExitMapFollowSummoner : JobGiver_ExitMapBest
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x000060CE File Offset: 0x000042CE
		public JobGiver_ExitMapFollowSummoner()
		{
			this.failIfCantJoinOrCreateCaravan = true;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000060DD File Offset: 0x000042DD
		protected override Job TryGiveJob(Pawn pawn)
		{
			if (!CaravanExitMapUtility.CanExitMapAndJoinOrCreateCaravanNow(pawn))
			{
				return null;
			}
			return base.TryGiveJob(pawn);
		}
	}
}
