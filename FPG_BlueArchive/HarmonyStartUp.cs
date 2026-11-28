using System;
using HarmonyLib;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000029 RID: 41
	[StaticConstructorOnStartup]
	internal class HarmonyStartUp
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x0000590A File Offset: 0x00003B0A
		static HarmonyStartUp()
		{
			new Harmony("LotusLand.FPGBlueArchive").PatchAll();
		}
	}
}
