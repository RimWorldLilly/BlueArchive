using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200000F RID: 15
	internal class CompProperties_AbilitySummons : CompProperties_AbilityEffect
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00003150 File Offset: 0x00001350
		public CompProperties_AbilitySummons()
		{
			this.compClass = typeof(CompAbilityEffect_Summons);
		}

		// Token: 0x04000017 RID: 23
		public PawnKindDef pawnKind;

		// Token: 0x04000018 RID: 24
		public int pawnCount = 1;

		// Token: 0x04000019 RID: 25
		public EffecterDef spawnedMechEffecter;

		// Token: 0x0400001A RID: 26
		public bool attachSpawnedMechEffecter;

		// Token: 0x0400001B RID: 27
		public EffecterDef spawnEffecter;

		// Token: 0x0400001C RID: 28
		public bool attachSpawnedEffecter;

		// Token: 0x0400001D RID: 29
		public int mechRemainTicksOverride = -1;
	}
}
