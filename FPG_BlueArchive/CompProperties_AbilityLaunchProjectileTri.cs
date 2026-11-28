using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200000E RID: 14
	internal class CompProperties_AbilityLaunchProjectileTri : CompProperties_AbilityEffect
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00003122 File Offset: 0x00001322
		public CompProperties_AbilityLaunchProjectileTri()
		{
			this.compClass = typeof(CompAbilityEffect_LaunchProjectileTri);
		}

		// Token: 0x04000014 RID: 20
		public ThingDef projectileDef;

		// Token: 0x04000015 RID: 21
		public float gap = 5f;

		// Token: 0x04000016 RID: 22
		public float drawPreviewRadius = 3f;
	}
}
