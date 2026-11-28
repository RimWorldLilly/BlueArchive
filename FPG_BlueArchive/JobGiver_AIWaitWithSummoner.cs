using System;
using RimWorld;
using Verse;
using Verse.AI;

namespace FPG_BlueArchive
{
	// Token: 0x02000036 RID: 54
	internal class JobGiver_AIWaitWithSummoner : ThinkNode_JobGiver
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00005F8C File Offset: 0x0000418C
		protected override Job TryGiveJob(Pawn pawn)
		{
			CompSummon comp = pawn.GetComp<CompSummon>();
			Pawn pawn2 = (comp != null) ? comp.summoner : null;
			if (pawn2 == null || pawn2.Awake())
			{
				return null;
			}
			IntVec3 c = this.CanUseCell(pawn.Position, pawn) ? pawn.Position : this.GetWaitDest(pawn2.Position, pawn);
			if (c.IsValid)
			{
				Job job = JobMaker.MakeJob(JobDefOf.Wait_WithSleeping, c, pawn2);
				job.expiryInterval = 120;
				job.expireRequiresEnemiesNearby = true;
				return job;
			}
			return null;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006010 File Offset: 0x00004210
		private IntVec3 GetWaitDest(IntVec3 root, Pawn mech)
		{
			Map map = mech.Map;
			IntVec3 result;
			if (CellFinder.TryFindRandomReachableNearbyCell(root, map, 1.9f, TraverseParms.For(mech, Danger.Deadly, TraverseMode.ByPawn, false, false, false), (IntVec3 c) => this.CanUseCell(c, mech), null, out result, 999999))
			{
				return result;
			}
			return IntVec3.Invalid;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006078 File Offset: 0x00004278
		private bool CanUseCell(IntVec3 c, Pawn mech)
		{
			Map map = mech.Map;
			return c.Standable(map) && mech.CanReach(c, PathEndMode.OnCell, Danger.Deadly, false, false, TraverseMode.ByPawn) && mech.CanReserve(c, 1, -1, null, false) && c.GetDoor(map) == null;
		}

		// Token: 0x04000066 RID: 102
		private const float RandomCellNearRadius = 1.9f;
	}
}
