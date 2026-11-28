using System;
using RimWorld.Planet;
using Verse;
using Verse.AI;

namespace FPG_BlueArchive
{
	// Token: 0x02000038 RID: 56
	internal class JobGiver_WanderSummoner : JobGiver_Wander
	{
		// Token: 0x060000DB RID: 219 RVA: 0x000060F0 File Offset: 0x000042F0
		public JobGiver_WanderSummoner()
		{
			this.wanderRadius = 3f;
			this.ticksBetweenWandersRange = new IntRange(125, 200);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006115 File Offset: 0x00004315
		private GlobalTargetInfo Target(Pawn pawn)
		{
			return pawn.GetComp<CompSummon>().summoner;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006128 File Offset: 0x00004328
		protected override Job TryGiveJob(Pawn pawn)
		{
			GlobalTargetInfo globalTargetInfo = this.Target(pawn);
			if (globalTargetInfo.Map != pawn.Map)
			{
				return null;
			}
			Job job = base.TryGiveJob(pawn);
			job.reportStringOverride = "Escorting".Translate(globalTargetInfo.Thing.Named("TARGET"));
			return job;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000617C File Offset: 0x0000437C
		protected override IntVec3 GetWanderRoot(Pawn pawn)
		{
			return this.Target(pawn).Cell;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006198 File Offset: 0x00004398
		protected override void DecorateGotoJob(Job job)
		{
			job.expiryInterval = 120;
			job.expireRequiresEnemiesNearby = true;
		}
	}
}
