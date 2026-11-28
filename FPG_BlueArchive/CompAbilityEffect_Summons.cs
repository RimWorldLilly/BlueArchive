using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace FPG_BlueArchive
{
	// Token: 0x02000008 RID: 8
	internal class CompAbilityEffect_Summons : CompAbilityEffect
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002B78 File Offset: 0x00000D78
		public new CompProperties_AbilitySummons Props
		{
			get
			{
				return (CompProperties_AbilitySummons)this.props;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002B85 File Offset: 0x00000D85
		public Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002B94 File Offset: 0x00000D94
		public override bool CanCast
		{
			get
			{
				Pawn caster = this.Caster;
				return this.spawnedPawns.Count < this.Props.pawnCount && (caster == null || (caster.Awake() && !caster.Downed && !caster.Dead && caster.Spawned));
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002BE8 File Offset: 0x00000DE8
		private void TrySpawnSummon()
		{
			while (this.spawnedPawns.Count < this.Props.pawnCount)
			{
				PawnGenerationRequest request = new PawnGenerationRequest(this.Props.pawnKind, this.Caster.Faction, PawnGenerationContext.NonPlayer, -1, false, false, false, true, false, 1f, false, true, false, true, true, false, false, false, false, 0f, 0f, null, 1f, null, null, null, null, null, new float?(0f), new float?(0f), null, null, null, null, null, false, false, false, false, null, null, null, null, null, 0f, DevelopmentalStage.Adult, null, null, null, false, false, false, -1, 0, false);
				Pawn caster = this.Caster;
				Lord lord = (caster != null) ? caster.GetLord() : null;
				Pawn pawn = PawnGenerator.GeneratePawn(request);
				GenSpawn.Spawn(pawn, this.Caster.Position, this.Caster.Map, WipeMode.Vanish);
				if (this.spawnedPawns == null)
				{
					this.spawnedPawns = new List<Pawn>();
				}
				this.spawnedPawns.Add(pawn);
				CompMechPowerCell compMechPowerCell = pawn.TryGetComp<CompMechPowerCell>();
				if (compMechPowerCell != null && this.Props.mechRemainTicksOverride > 0)
				{
					typeof(CompMechPowerCell).GetField("powerTicksLeft", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(compMechPowerCell, this.Props.mechRemainTicksOverride);
				}
				CompSummon comp = pawn.GetComp<CompSummon>();
				if (comp != null)
				{
					comp.summoner = this.Caster;
				}
				if (lord != null)
				{
					lord.AddPawn(pawn);
				}
				if (this.Props.spawnedMechEffecter != null)
				{
					Effecter effecter = new Effecter(this.Props.spawnedMechEffecter);
					effecter.Trigger(this.Props.attachSpawnedMechEffecter ? pawn : new TargetInfo(pawn.Position, pawn.Map, false), TargetInfo.Invalid, -1);
					effecter.Cleanup();
				}
			}
			if (this.Props.spawnEffecter != null)
			{
				Effecter effecter2 = new Effecter(this.Props.spawnEffecter);
				effecter2.Trigger(this.Props.attachSpawnedEffecter ? this.Caster : new TargetInfo(this.Caster.Position, this.Caster.Map, false), TargetInfo.Invalid, -1);
				effecter2.Cleanup();
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002E24 File Offset: 0x00001024
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			this.TrySpawnSummon();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002E34 File Offset: 0x00001034
		public override void CompTick()
		{
			base.CompTick();
			if (Find.Selector.IsSelected(this.Caster))
			{
				this.spawnedPawns.RemoveAll((Pawn p) => p == null || p.Dead || !p.Spawned);
				foreach (Pawn pawn in this.spawnedPawns)
				{
					if (!pawn.Dead)
					{
						GenDraw.DrawLineBetween(GenThing.TrueCenter(this.Caster), GenThing.TrueCenter(pawn));
					}
				}
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002EE4 File Offset: 0x000010E4
		public override bool GizmoDisabled(out string reason)
		{
			if (this.spawnedPawns.Count >= this.Props.pawnCount)
			{
				reason = "BA_Reason_SummonReachMax".Translate(this.Props.pawnCount, this.Props.pawnKind.label, this.spawnedPawns.Count);
				return true;
			}
			reason = null;
			return false;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002F58 File Offset: 0x00001158
		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Collections.Look<Pawn>(ref this.spawnedPawns, "spawnedPawns", LookMode.Reference, Array.Empty<object>());
			if (Scribe.mode == LoadSaveMode.PostLoadInit)
			{
				this.spawnedPawns.RemoveAll((Pawn p) => p == null);
			}
		}

		// Token: 0x04000004 RID: 4
		private List<Pawn> spawnedPawns = new List<Pawn>();
	}
}
