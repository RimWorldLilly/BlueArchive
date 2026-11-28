using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000017 RID: 23
	internal class CompProperties_PawnPowerUp : CompProperties
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00003EF0 File Offset: 0x000020F0
		public CompProperties_PawnPowerUp()
		{
			this.compClass = typeof(CompPawnPowerUp);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003F77 File Offset: 0x00002177
		public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
		{
			CompProperties_PawnPowerUp.<ConfigErrors>d__11 <ConfigErrors>d__ = new CompProperties_PawnPowerUp.<ConfigErrors>d__11(-2);
			<ConfigErrors>d__.<>4__this = this;
			<ConfigErrors>d__.<>3__parentDef = parentDef;
			return <ConfigErrors>d__;
		}

		// Token: 0x0400002C RID: 44
		public List<StatModifier> statOffsets = new List<StatModifier>();

		// Token: 0x0400002D RID: 45
		public List<StatModifier> statFactors = new List<StatModifier>();

		// Token: 0x0400002E RID: 46
		public SimpleCurve expCurve = new SimpleCurve();

		// Token: 0x0400002F RID: 47
		public float damageFactorPerLevel = 0.1f;

		// Token: 0x04000030 RID: 48
		public int maxLevel = 100;

		// Token: 0x04000031 RID: 49
		public List<StarStage> starStages = new List<StarStage>();

		// Token: 0x04000032 RID: 50
		public float oneShotKillChanceBase = 0.02f;

		// Token: 0x04000033 RID: 51
		public int oneShotKillCooldown = 300;

		// Token: 0x04000034 RID: 52
		public int oneShotKillMinLevel = 60;

		// Token: 0x04000035 RID: 53
		public int oneShotKillMinStar = 3;
	}
}
