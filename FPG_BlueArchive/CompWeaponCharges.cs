using System;
using System.Collections.Generic;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200001B RID: 27
	internal class CompWeaponCharges : ThingComp
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00004122 File Offset: 0x00002322
		public CompProperties_WeaponCharges Props
		{
			get
			{
				return (CompProperties_WeaponCharges)this.props;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000412F File Offset: 0x0000232F
		protected Pawn Holder
		{
			get
			{
				ThingWithComps parent = this.parent;
				Pawn_EquipmentTracker pawn_EquipmentTracker = ((parent != null) ? parent.ParentHolder : null) as Pawn_EquipmentTracker;
				if (pawn_EquipmentTracker == null)
				{
					return null;
				}
				return pawn_EquipmentTracker.pawn;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004153 File Offset: 0x00002353
		public float CurrentChargePercent
		{
			get
			{
				return (float)this.currentCharge / (float)this.Props.maxCharge;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004169 File Offset: 0x00002369
		public int CurrentCharge
		{
			get
			{
				return this.currentCharge;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004174 File Offset: 0x00002374
		public int Stage
		{
			get
			{
				int result = 0;
				for (int i = 0; i < this.Props.chargeStages.Count; i++)
				{
					if (this.currentCharge >= this.Props.chargeStages[i])
					{
						result = i + 1;
					}
				}
				return result;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000041BC File Offset: 0x000023BC
		public override IEnumerable<Gizmo> CompGetGizmosExtra()
		{
			CompWeaponCharges.<CompGetGizmosExtra>d__13 <CompGetGizmosExtra>d__ = new CompWeaponCharges.<CompGetGizmosExtra>d__13(-2);
			<CompGetGizmosExtra>d__.<>4__this = this;
			return <CompGetGizmosExtra>d__;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000041CC File Offset: 0x000023CC
		public override void Notify_UsedWeapon(Pawn pawn)
		{
			base.Notify_UsedWeapon(pawn);
			if (this.currentCharge == 0)
			{
				this.nextLossTick = (long)(Find.TickManager.TicksGame + this.Props.chargeLossInterval);
			}
			this.currentCharge += this.Props.chargePerShot;
			if (this.currentCharge > this.Props.maxCharge)
			{
				this.currentCharge = this.Props.maxCharge;
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004244 File Offset: 0x00002444
		public override void CompTick()
		{
			base.CompTick();
			if (this.Props.chargeLossInterval <= 0)
			{
				return;
			}
			long num = (long)Find.TickManager.TicksGame;
			if (this.currentCharge > 0 && num >= this.nextLossTick)
			{
				this.currentCharge--;
				this.nextLossTick += (long)this.Props.chargeLossInterval;
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000042AB File Offset: 0x000024AB
		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Values.Look<int>(ref this.currentCharge, "currentCharge", 0, false);
			Scribe_Values.Look<long>(ref this.nextLossTick, "nextLossTick", -1L, false);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000042D8 File Offset: 0x000024D8
		public void ConsumeCharge()
		{
			if (this.Stage == 0)
			{
				return;
			}
			this.currentCharge -= this.Props.chargeStages[this.Stage - 1];
		}

		// Token: 0x0400003B RID: 59
		private WeaponChargesGizmo gizmo;

		// Token: 0x0400003C RID: 60
		private long nextLossTick = -1L;

		// Token: 0x0400003D RID: 61
		private int currentCharge;
	}
}
