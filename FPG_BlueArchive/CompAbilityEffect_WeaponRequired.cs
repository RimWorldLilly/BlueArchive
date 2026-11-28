using System;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000009 RID: 9
	internal class CompAbilityEffect_WeaponRequired : CompAbilityEffect
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002FC7 File Offset: 0x000011C7
		private new CompProperties_AbilityWeaponRequired Props
		{
			get
			{
				return (CompProperties_AbilityWeaponRequired)this.props;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002FD4 File Offset: 0x000011D4
		public override bool GizmoDisabled(out string reason)
		{
			Pawn pawn = this.parent.pawn;
			Pawn_EquipmentTracker equipment = pawn.equipment;
			if (((equipment != null) ? equipment.Primary : null) == null || pawn.equipment.Primary.def != this.Props.weaponDef)
			{
				reason = "BA_Reason_WeaponRequired".Translate(this.Props.weaponDef.label);
				return true;
			}
			reason = null;
			return false;
		}
	}
}
