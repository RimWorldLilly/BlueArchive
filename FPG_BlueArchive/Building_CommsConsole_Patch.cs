using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000027 RID: 39
	[HarmonyPatch(typeof(Building_CommsConsole), "GetFloatMenuOptions")]
	internal static class Building_CommsConsole_Patch
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x000058D3 File Offset: 0x00003AD3
		private static IEnumerable<FloatMenuOption> Postfix(IEnumerable<FloatMenuOption> __result, Building_CommsConsole __instance, Pawn myPawn)
		{
			Building_CommsConsole_Patch.<Postfix>d__0 <Postfix>d__ = new Building_CommsConsole_Patch.<Postfix>d__0(-2);
			<Postfix>d__.<>3____result = __result;
			<Postfix>d__.<>3____instance = __instance;
			<Postfix>d__.<>3__myPawn = myPawn;
			return <Postfix>d__;
		}
	}
}
