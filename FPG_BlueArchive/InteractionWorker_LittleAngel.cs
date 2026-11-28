using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000031 RID: 49
	internal class InteractionWorker_LittleAngel : InteractionWorker
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00005E14 File Offset: 0x00004014
		public override float RandomSelectionWeight(Pawn initiator, Pawn recipient)
		{
			if (!initiator.story.traits.HasTrait(BA_TraitDefOf.BA_LittleAngel))
			{
				return 0f;
			}
			if (!recipient.story.traits.HasTrait(BA_TraitDefOf.BA_Sensei))
			{
				return 0f;
			}
			return 1.2f;
		}
	}
}
