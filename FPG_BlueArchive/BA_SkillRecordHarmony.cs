using System;
using HarmonyLib;
using RimWorld;

namespace FPG_BlueArchive
{
	// Token: 0x0200002A RID: 42
	[HarmonyPatch(typeof(SkillRecord), "Interval")]
	internal static class BA_SkillRecordHarmony
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00005923 File Offset: 0x00003B23
		private static bool Prefix(SkillRecord __instance)
		{
			return !__instance.Pawn.story.traits.HasTrait(BA_TraitDefOf.BA_Hyperthymesia);
		}
	}
}
