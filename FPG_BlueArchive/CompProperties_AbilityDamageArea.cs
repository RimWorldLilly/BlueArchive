using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200000C RID: 12
	internal class CompProperties_AbilityDamageArea : CompProperties_AbilityEffect
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000030CC File Offset: 0x000012CC
		public CompProperties_AbilityDamageArea()
		{
			this.compClass = typeof(CompAbilityEffect_DamageArea);
		}

		// Token: 0x0400000C RID: 12
		public float angle = 45f;

		// Token: 0x0400000D RID: 13
		public int damageAmount = 10;

		// Token: 0x0400000E RID: 14
		public int damageTicksInterval = 60;

		// Token: 0x0400000F RID: 15
		public int damageCount;

		// Token: 0x04000010 RID: 16
		public DamageDef damageDef;

		// Token: 0x04000011 RID: 17
		public int effectTicksInterval;

		// Token: 0x04000012 RID: 18
		public ThingDef effectMote;
	}
}
