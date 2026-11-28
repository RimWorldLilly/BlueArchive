using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive.Misc
{
	// Token: 0x0200004E RID: 78
	internal static class GenDrawUtility
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00008680 File Offset: 0x00006880
		public static List<LocalTargetInfo> GetAreaMutsuki(Vector3 dir, LocalTargetInfo target, float gap)
		{
			List<LocalTargetInfo> list = new List<LocalTargetInfo>();
			list.Add(target);
			Vector3 normalized = new Vector3(-dir.z, 0f, dir.x).normalized;
			Vector3 normalized2 = new Vector3(dir.z, 0f, -dir.x).normalized;
			LocalTargetInfo item = new LocalTargetInfo(target.Cell + IntVec3Utility.ToIntVec3(normalized * gap));
			LocalTargetInfo item2 = new LocalTargetInfo(target.Cell + IntVec3Utility.ToIntVec3(normalized2 * gap));
			list.Add(item);
			list.Add(item2);
			return list;
		}
	}
}
