using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200001A RID: 26
	internal class CompUseEffect_Eligma : CompUseEffect
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00004068 File Offset: 0x00002268
		public override AcceptanceReport CanBeUsedBy(Pawn p)
		{
			CompPawnPowerUp comp = p.GetComp<CompPawnPowerUp>();
			if (comp == null)
			{
				return "BA_CannotUse".Translate() + "BA_NotBAPawn".Translate();
			}
			if (comp.ReachMaxStar)
			{
				return "BA_CannotUse".Translate() + "BA_MaxStarReached".Translate();
			}
			return true;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000040CC File Offset: 0x000022CC
		public override void DoEffect(Pawn usedBy)
		{
			CompPawnPowerUp comp = usedBy.GetComp<CompPawnPowerUp>();
			if (comp != null)
			{
				int num = Mathf.Min(this.parent.stackCount, comp.EligmaRequiredForNextStar - comp.CurEligma);
				comp.EarnEligma(num);
				this.parent.SplitOff(num).Destroy(DestroyMode.Vanish);
			}
		}
	}
}
