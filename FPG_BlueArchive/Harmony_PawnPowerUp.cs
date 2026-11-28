using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200002C RID: 44
	internal static class Harmony_PawnPowerUp
	{
		// Token: 0x02000060 RID: 96
		[HarmonyPatch(typeof(RecordsUtility), "Notify_PawnKilled")]
		internal static class RecordsUtilityPatch
		{
			// Token: 0x0600018A RID: 394 RVA: 0x00009BE0 File Offset: 0x00007DE0
			private static void Postfix(Pawn killed, Pawn killer)
			{
				if (killed == null || killer == null)
				{
					return;
				}
				CompPawnPowerUp comp = killer.GetComp<CompPawnPowerUp>();
				if (comp == null)
				{
					return;
				}
				comp.Notify_KilledPawn(killed);
			}
		}

		// Token: 0x02000061 RID: 97
		[HarmonyPatch(typeof(DamageWorker_AddInjury), "ApplyToPawn")]
		internal static class DamageWorkerPatch
		{
			// Token: 0x0600018B RID: 395 RVA: 0x00009C08 File Offset: 0x00007E08
			private static void Prefix(ref DamageInfo dinfo, Pawn pawn)
			{
				Pawn pawn2 = dinfo.Instigator as Pawn;
				if (pawn2 != null && pawn2.HasComp<CompPawnPowerUp>())
				{
					CompPawnPowerUp comp = pawn2.GetComp<CompPawnPowerUp>();
					dinfo.SetAmount(dinfo.Amount * (comp.DamageFactor + comp.StarDamageFactor + 1f));
					if (Random.value < comp.IgnoreArmorChance)
					{
						dinfo.SetIgnoreArmor(true);
					}
					if (comp.TryTriggerOneShotKill())
					{
						dinfo.SetIgnoreArmor(true);
						dinfo.SetAmount(float.MaxValue);
						dinfo.SetHitPart(pawn.RaceProps.body.corePart);
						MoteMaker.ThrowText(GenThing.TrueCenter(pawn), pawn.Map, "BA_OneShotKillTriggered".Translate(), Color.red, -1f);
					}
				}
			}
		}
	}
}
