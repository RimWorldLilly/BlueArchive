using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive.Extensions
{
	// Token: 0x0200004F RID: 79
	internal static class PawnExtension
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00008727 File Offset: 0x00006927
		internal static bool IsAvaliable(this Pawn pawn)
		{
			return pawn != null && pawn.Awake() && !pawn.Downed && !pawn.Dead && pawn.Spawned;
		}
	}
}
