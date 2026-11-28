using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000019 RID: 25
	internal class CompSummon : ThingComp
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00003FF0 File Offset: 0x000021F0
		public override void PostDraw()
		{
			base.PostDraw();
			Pawn pawn = this.parent as Pawn;
			if (this.summoner != null && Find.Selector.IsSelected(this.summoner) && !pawn.Dead)
			{
				GenDraw.DrawLineBetween(GenThing.TrueCenter(pawn), GenThing.TrueCenter(this.summoner));
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004047 File Offset: 0x00002247
		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_References.Look<Pawn>(ref this.summoner, "summoner", false);
		}

		// Token: 0x0400003A RID: 58
		public Pawn summoner;
	}
}
