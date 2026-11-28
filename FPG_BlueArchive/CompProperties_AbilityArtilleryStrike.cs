using System;
using RimWorld;

namespace FPG_BlueArchive
{
	// Token: 0x0200000B RID: 11
	internal class CompProperties_AbilityArtilleryStrike : CompProperties_AbilityEffect
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00003091 File Offset: 0x00001291
		public CompProperties_AbilityArtilleryStrike()
		{
			this.compClass = typeof(CompAbilityEffect_ArtilleryStrike);
		}

		// Token: 0x04000008 RID: 8
		public int warmupTicks = 60;

		// Token: 0x04000009 RID: 9
		public int shellCount = 30;

		// Token: 0x0400000A RID: 10
		public int shellInterval = 18;

		// Token: 0x0400000B RID: 11
		public float radius = 15f;
	}
}
