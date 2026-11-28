using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000013 RID: 19
	public class CompForeseeDream : ThingComp
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000031D8 File Offset: 0x000013D8
		public CompProperties_ForeseeDream Props
		{
			get
			{
				return (CompProperties_ForeseeDream)this.props;
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000031E8 File Offset: 0x000013E8
		public override void CompTick()
		{
			base.CompTick();
			foreach (StorytellerComp storytellerComp in Find.Storyteller.storytellerComps)
			{
				StorytellerComp_CategoryMTB storytellerComp_CategoryMTB = storytellerComp as StorytellerComp_CategoryMTB;
				if (storytellerComp_CategoryMTB != null)
				{
					storytellerComp_CategoryMTB.DebugTablesIncidentChances();
				}
			}
		}
	}
}
