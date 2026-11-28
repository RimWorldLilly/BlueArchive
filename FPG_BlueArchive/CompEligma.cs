using System;
using System.Collections.Generic;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000012 RID: 18
	internal class CompEligma : ThingComp
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000031B1 File Offset: 0x000013B1
		public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
		{
			CompEligma.<CompFloatMenuOptions>d__0 <CompFloatMenuOptions>d__ = new CompEligma.<CompFloatMenuOptions>d__0(-2);
			<CompFloatMenuOptions>d__.<>4__this = this;
			<CompFloatMenuOptions>d__.<>3__selPawn = selPawn;
			return <CompFloatMenuOptions>d__;
		}
	}
}
