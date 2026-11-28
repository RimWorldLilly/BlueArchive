using System;
using System.Linq;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200004D RID: 77
	internal class ThoughtWorker_FlowerLover : ThoughtWorker
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00008550 File Offset: 0x00006750
		protected override ThoughtState CurrentStateInternal(Pawn p)
		{
			if (p.MapHeld == null)
			{
				return false;
			}
			if (!p.IsPlayerControlled && !p.IsPrisonerOfColony)
			{
				return false;
			}
			if (!p.story.traits.HasTrait(BA_TraitDefOf.BA_FlowerLover))
			{
				return false;
			}
			int num = this.FlowersCount(p, 10f);
			if (num > 0 && num <= 3)
			{
				return ThoughtState.ActiveAtStage(0);
			}
			if (num > 3 && num <= 6)
			{
				return ThoughtState.ActiveAtStage(1);
			}
			if (num > 6)
			{
				return ThoughtState.ActiveAtStage(2);
			}
			return false;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000085DD File Offset: 0x000067DD
		private int FlowersCount(Pawn pawn, float range)
		{
			return (from t in GenRadial.RadialDistinctThingsAround(pawn.Position, pawn.MapHeld, range, true)
			where this.PlantBeauty(t) > 1f
			select t).ToList<Thing>().Count;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00008610 File Offset: 0x00006810
		private float PlantBeauty(Thing plant)
		{
			Plant plant2 = plant as Plant;
			if (plant2 != null)
			{
				StatModifier statModifier = plant2.def.statBases.FirstOrDefault((StatModifier s) => s.stat == StatDefOf.Beauty);
				if (statModifier != null)
				{
					return statModifier.value;
				}
			}
			return 0f;
		}
	}
}
