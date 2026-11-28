using System;
using System.Collections.Generic;
using FixedPawnGenerate;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000023 RID: 35
	public static class FPG_BuleArchiveUtility
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000052C7 File Offset: 0x000034C7
		public static GameComponent_FPG_BuleArchive Manager
		{
			get
			{
				return Current.Game.GetComponent<GameComponent_FPG_BuleArchive>();
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000052D4 File Offset: 0x000034D4
		public static bool TryGeneratePawn(Map map, int fee, out Pawn pawn, FixedPawnDef fixedPawnDef = null, bool skipGachaRate = false)
		{
			pawn = null;
			if (!TradeUtility.ColonyHasEnoughSilver(map, fee))
			{
				Messages.Message("NoEnoughSilver".Translate(fee), MessageTypeDefOf.RejectInput, true);
				return false;
			}
			if (!skipGachaRate && fixedPawnDef == null && Random.value > Mod_FPG_BlueArchive.settings.gachaRate)
			{
				TradeUtility.LaunchSilver(map, fee);
				FPG_BuleArchiveUtility.TryDropGachaFailItem(map);
				return false;
			}
			if (FPG_BuleArchiveUtility.TryDropPawn(map, out pawn, fixedPawnDef))
			{
				TradeUtility.LaunchSilver(map, fee);
				return true;
			}
			return false;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000534C File Offset: 0x0000354C
		public static bool TryGeneratePawn(Map map, int fee, int count = 1)
		{
			if (!TradeUtility.ColonyHasEnoughSilver(map, fee * count))
			{
				Messages.Message("NoEnoughSilver".Translate(fee * count), MessageTypeDefOf.RejectInput, true);
				return false;
			}
			bool result = true;
			for (int i = 0; i < count; i++)
			{
				Pawn pawn;
				result = FPG_BuleArchiveUtility.TryGeneratePawn(map, fee, out pawn, null, false);
			}
			return result;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000053A4 File Offset: 0x000035A4
		private static bool TryDropPawn(Map map, out Pawn pawn, FixedPawnDef fixedPawnDef)
		{
			if (FPG_BuleArchiveUtility.Manager.RemainStudents.Count <= 0)
			{
				Messages.Message("NoMorePawns".Translate(), MessageTypeDefOf.RejectInput, true);
				pawn = null;
				return false;
			}
			if (fixedPawnDef == null)
			{
				fixedPawnDef = FixedPawnUtility.GetRandomFixedPawnDefByWeight(FPG_BuleArchiveUtility.Manager.RemainStudents, true);
			}
			if (!FPG_BuleArchiveUtility.Manager.IsSpawned(fixedPawnDef))
			{
				fixedPawnDef.faction = Find.FactionManager.OfPlayer.def;
				pawn = FixedPawnUtility.GenerateFixedPawnWithDef(fixedPawnDef, true);
				if (pawn.Faction != Find.FactionManager.OfPlayer)
				{
					pawn.SetFaction(Find.FactionManager.OfPlayer, null);
				}
				PawnsArrivalModeDefOf.CenterDrop.Worker.Arrive(new List<Pawn>
				{
					pawn
				}, new IncidentParms
				{
					target = map,
					spawnCenter = DropCellFinder.TradeDropSpot(map)
				});
				Messages.Message("PawnArrived".Translate(pawn.Name.ToStringShort), new LookTargets(pawn.Position, map), MessageTypeDefOf.PositiveEvent, true);
				ChoiceLetter let = LetterMaker.MakeLetter("PawnArriveLable".Translate(), "PawnArriveText".Translate(pawn.Name.ToStringShort), LetterDefOf.PositiveEvent, pawn, null, null, null);
				Find.LetterStack.ReceiveLetter(let, null, 0, true);
				return true;
			}
			Messages.Message("PawnDuplicate".Translate(fixedPawnDef.firstName), MessageTypeDefOf.RejectInput, true);
			pawn = null;
			return false;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000552C File Offset: 0x0000372C
		private static bool TryDropGachaFailItem(Map map)
		{
			List<ItemData> gachaFailItems = Mod_FPG_BlueArchive.settings.gachaFailItems;
			int index = Random.Range(0, gachaFailItems.Count);
			Thing thing = ThingMaker.MakeThing(gachaFailItems[index].def, null);
			thing.stackCount = gachaFailItems[index].amount;
			TradeUtility.SpawnDropPod(DropCellFinder.TradeDropSpot(map), map, thing);
			Messages.Message("BA_GachaFailed".Translate(thing.Label), new LookTargets(thing.Position, map), MessageTypeDefOf.PositiveEvent, true);
			return true;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000055B8 File Offset: 0x000037B8
		public static void AddNewFixedPawn(int index = -1, string tag = "")
		{
			FixedPawnDef randomFixedPawnDefByWeight;
			if (tag == "")
			{
				randomFixedPawnDefByWeight = FixedPawnUtility.GetRandomFixedPawnDefByWeight(DefDatabase<FixedPawnDef>.AllDefsListForReading, true);
			}
			else
			{
				randomFixedPawnDefByWeight = FixedPawnUtility.GetRandomFixedPawnDefByWeight(DefDatabase<FixedPawnDef>.AllDefsListForReading.FindAll((FixedPawnDef x) => x.tags.Contains("BlueArchive")), true);
			}
			Pawn pawn = FixedPawnUtility.GenerateFixedPawnWithDef(randomFixedPawnDefByWeight, true);
			Find.GameInitData.startingAndOptionalPawns.Add(pawn);
			StartingPawnUtility.GeneratePossessions(pawn);
		}
	}
}
