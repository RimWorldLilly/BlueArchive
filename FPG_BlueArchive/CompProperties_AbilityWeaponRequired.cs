using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000010 RID: 16
	internal class CompProperties_AbilityWeaponRequired : CompProperties_AbilityEffect
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00003176 File Offset: 0x00001376
		public CompProperties_AbilityWeaponRequired()
		{
			this.compClass = typeof(CompAbilityEffect_WeaponRequired);
		}

		// Token: 0x0400001E RID: 30
		public ThingDef weaponDef;
	}
}
