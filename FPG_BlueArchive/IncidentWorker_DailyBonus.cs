using System;
using System.Collections;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200002F RID: 47
	public class IncidentWorker_DailyBonus : IncidentWorker
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00005AC8 File Offset: 0x00003CC8
		protected override bool TryExecuteWorker(IncidentParms parms)
		{
			FPG_BuleArchiveUtility.Manager.dropBonus.Daily();
			int num = 0;
			using (IEnumerator enumerator = Find.Storyteller.incidentQueue.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((QueuedIncident)enumerator.Current).FiringIncident.def == FPGDefOf.FPG_BuleArchiveDailyBonus)
					{
						num++;
					}
				}
			}
			if (num <= 1)
			{
				Find.Storyteller.incidentQueue.Add(FPGDefOf.FPG_BuleArchiveDailyBonus, Find.TickManager.TicksGame + DropBonus.TicksOffset, StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.Misc, DropBonus.PlayerHome), 0);
			}
			return true;
		}
	}
}
