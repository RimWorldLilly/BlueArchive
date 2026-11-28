using System;
using System.Collections.Generic;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000018 RID: 24
	internal class CompProperties_WeaponCharges : CompProperties
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00003F97 File Offset: 0x00002197
		public CompProperties_WeaponCharges()
		{
			this.compClass = typeof(CompWeaponCharges);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003FD0 File Offset: 0x000021D0
		public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
		{
			CompProperties_WeaponCharges.<ConfigErrors>d__5 <ConfigErrors>d__ = new CompProperties_WeaponCharges.<ConfigErrors>d__5(-2);
			<ConfigErrors>d__.<>4__this = this;
			<ConfigErrors>d__.<>3__parentDef = parentDef;
			return <ConfigErrors>d__;
		}

		// Token: 0x04000036 RID: 54
		public int maxCharge = 100;

		// Token: 0x04000037 RID: 55
		public int chargePerShot = 5;

		// Token: 0x04000038 RID: 56
		public List<int> chargeStages = new List<int>();

		// Token: 0x04000039 RID: 57
		public int chargeLossInterval = -1;
	}
}
