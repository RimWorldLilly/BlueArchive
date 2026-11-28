using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000026 RID: 38
	[HarmonyPatch(typeof(Pawn_EquipmentTracker), "GetGizmos")]
	internal static class BA_WeaponGizmoHarmony
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x000058BC File Offset: 0x00003ABC
		private static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Pawn_EquipmentTracker __instance)
		{
			BA_WeaponGizmoHarmony.<Postfix>d__0 <Postfix>d__ = new BA_WeaponGizmoHarmony.<Postfix>d__0(-2);
			<Postfix>d__.<>3____result = __result;
			<Postfix>d__.<>3____instance = __instance;
			return <Postfix>d__;
		}
	}
}
