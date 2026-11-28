using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000043 RID: 67
	public class ThoughtWorker_BA_Bookworm : ThoughtWorker
	{
		// Token: 0x06000108 RID: 264 RVA: 0x00007CA4 File Offset: 0x00005EA4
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
			if (!p.story.traits.HasTrait(BA_TraitDefOf.BA_Bookworm))
			{
				return false;
			}
			int num = this.BooksCount(p.MapHeld);
			if (num > 0 && num <= 4)
			{
				return ThoughtState.ActiveAtStage(0);
			}
			if (num > 4 && num <= 9)
			{
				return ThoughtState.ActiveAtStage(1);
			}
			if (num > 9)
			{
				return ThoughtState.ActiveAtStage(2);
			}
			return false;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007D34 File Offset: 0x00005F34
		private int BooksCount(Map map)
		{
			ThingCategoryDef categotyDef = DefDatabase<ThingCategoryDef>.GetNamed("Books", true);
			int num = 0;
			foreach (Building thing in map.listerBuildings.allBuildingsColonist)
			{
				ThingOwner thingOwner = thing.TryGetInnerInteractableThingOwner();
				if (thingOwner != null)
				{
					foreach (Thing thing2 in ((IEnumerable<Thing>)thingOwner))
					{
						if (thing2.def.IsWithinCategory(categotyDef))
						{
							num += thing2.stackCount;
						}
					}
				}
			}
			IEnumerable<Thing> allThings = map.listerThings.AllThings;
			Func<Thing, bool> <>9__0;
			Func<Thing, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((Thing x) => x.def.IsWithinCategory(categotyDef)));
			}
			foreach (Thing thing3 in allThings.Where(predicate))
			{
				num += thing3.stackCount;
			}
			return num;
		}
	}
}
