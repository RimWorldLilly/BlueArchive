using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200000A RID: 10
	internal class CompProperties_AbilityAddHediffToSelf : CompProperties_AbilityEffect
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00003052 File Offset: 0x00001252
		public CompProperties_AbilityAddHediffToSelf()
		{
			this.compClass = typeof(CompAbilityEffect_AddHediffToSelf);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003071 File Offset: 0x00001271
		public override IEnumerable<string> ConfigErrors(AbilityDef parentDef)
		{
			CompProperties_AbilityAddHediffToSelf.<ConfigErrors>d__4 <ConfigErrors>d__ = new CompProperties_AbilityAddHediffToSelf.<ConfigErrors>d__4(-2);
			<ConfigErrors>d__.<>4__this = this;
			<ConfigErrors>d__.<>3__parentDef = parentDef;
			return <ConfigErrors>d__;
		}

		// Token: 0x04000005 RID: 5
		public HediffDef hediffDef;

		// Token: 0x04000006 RID: 6
		public BodyPartDef bodyPart;

		// Token: 0x04000007 RID: 7
		public int bodyPartIndex = -1;
	}
}
