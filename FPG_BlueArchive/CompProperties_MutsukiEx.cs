using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000011 RID: 17
	internal class CompProperties_MutsukiEx : CompProperties_AbilityEffect
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0000318E File Offset: 0x0000138E
		public CompProperties_MutsukiEx()
		{
			this.compClass = typeof(CompAbilityEffect_MutsukiEx);
		}

		// Token: 0x0400001F RID: 31
		public ThingDef projectileDef;

		// Token: 0x04000020 RID: 32
		public ThingDef subProjectileDef;

		// Token: 0x04000021 RID: 33
		public float gap = 5f;
	}
}
