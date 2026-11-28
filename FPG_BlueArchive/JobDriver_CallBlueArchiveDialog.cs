using System;
using System.Collections.Generic;
using Verse.AI;

namespace FPG_BlueArchive
{
	// Token: 0x02000033 RID: 51
	internal class JobDriver_CallBlueArchiveDialog : JobDriver
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00005EE5 File Offset: 0x000040E5
		public override bool TryMakePreToilReservations(bool errorOnFailed)
		{
			return this.pawn.Reserve(this.job.targetA, this.job, 1, -1, null, errorOnFailed, false);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005F08 File Offset: 0x00004108
		protected override IEnumerable<Toil> MakeNewToils()
		{
			JobDriver_CallBlueArchiveDialog.<MakeNewToils>d__1 <MakeNewToils>d__ = new JobDriver_CallBlueArchiveDialog.<MakeNewToils>d__1(-2);
			<MakeNewToils>d__.<>4__this = this;
			return <MakeNewToils>d__;
		}
	}
}
