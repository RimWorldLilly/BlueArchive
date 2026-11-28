using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200000D RID: 13
	internal class CompProperties_AbilityLaunchProjectileCharges : CompProperties_AbilityEffect
	{
		// Token: 0x06000037 RID: 55 RVA: 0x000030FF File Offset: 0x000012FF
		public CompProperties_AbilityLaunchProjectileCharges()
		{
			this.compClass = typeof(CompAbilityEffect_LaunchProjectileCharges);
		}

		// Token: 0x04000013 RID: 19
		public List<ThingDef> stageProjectiles = new List<ThingDef>();
	}
}
