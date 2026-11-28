using System;
using HarmonyLib;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000028 RID: 40
	[StaticConstructorOnStartup]
	internal class BlueArchiveHarmonyStartUp
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x000058F1 File Offset: 0x00003AF1
		static BlueArchiveHarmonyStartUp()
		{
			new Harmony("LotusLand.FPGBlueArchive").PatchAll();
		}
	}
}
