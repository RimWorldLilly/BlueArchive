using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000041 RID: 65
	public class Projectile_MutsukiEx : Projectile_Explosive
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00007950 File Offset: 0x00005B50
		protected override void Explode()
		{
			if (this.subProjectile != null && !this.targetVecs.NullOrEmpty<Vector3>())
			{
				foreach (Vector3 vector in this.targetVecs)
				{
					LocalTargetInfo localTargetInfo = new LocalTargetInfo(IntVec3Utility.ToIntVec3(base.Position.ToVector3() + vector));
					if (localTargetInfo.IsValid && localTargetInfo.Cell.InBounds(base.Map))
					{
						((Projectile)GenSpawn.Spawn(this.subProjectile, base.Position, base.Map, WipeMode.Vanish)).Launch(base.Launcher, this.DrawPos, localTargetInfo, localTargetInfo, ProjectileHitFlags.IntendedTarget, false, null, null);
					}
				}
			}
			base.Explode();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007A34 File Offset: 0x00005C34
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Defs.Look<ThingDef>(ref this.subProjectile, "subProjectile");
			Scribe_Collections.Look<Vector3>(ref this.targetVecs, "targetVecs", LookMode.Value, Array.Empty<object>());
		}

		// Token: 0x0400007D RID: 125
		public ThingDef subProjectile;

		// Token: 0x0400007E RID: 126
		public List<Vector3> targetVecs = new List<Vector3>();
	}
}
