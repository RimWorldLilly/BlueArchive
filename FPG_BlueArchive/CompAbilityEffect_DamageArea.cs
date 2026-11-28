using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000004 RID: 4
	internal class CompAbilityEffect_DamageArea : CompAbilityEffect
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000228B File Offset: 0x0000048B
		public new CompProperties_AbilityDamageArea Props
		{
			get
			{
				return this.props as CompProperties_AbilityDamageArea;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002298 File Offset: 0x00000498
		public Pawn Caster
		{
			get
			{
				return this.parent.pawn;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000022A5 File Offset: 0x000004A5
		public float Radius
		{
			get
			{
				return this.parent.verb.EffectiveRange;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022B7 File Offset: 0x000004B7
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			this.damageCountRemain = this.Props.damageCount;
			this.curTarget = target;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022DC File Offset: 0x000004DC
		public override void CompTick()
		{
			base.CompTick();
			if (this.damageCountRemain <= 0)
			{
				return;
			}
			if (this.damageTicksCD == 0)
			{
				this.DamageOnce(this.curTarget);
				this.damageCountRemain--;
				this.damageTicksCD = this.Props.damageTicksInterval;
			}
			else
			{
				this.damageTicksCD--;
			}
			if (Find.TickManager.TicksGame % this.Props.effectTicksInterval == 0)
			{
				IntVec3 a = this.DamageArea(this.curTarget).RandomElement<IntVec3>();
				FleckMaker.Static(a.ToVector3Shifted(), this.Caster.Map, FleckDefOf.ShotHit_Dirt, 1f);
				Vector3 vector = Vector3Utility.Yto0((a - this.Caster.Position).ToVector3());
				float num = Vector3.Magnitude(vector);
				int num2 = 30;
				MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(this.Props.effectMote, null);
				GenSpawn.Spawn(moteThrown, this.Caster.Position, Find.CurrentMap, WipeMode.Vanish);
				moteThrown.exactPosition = this.Caster.DrawPos;
				moteThrown.exactRotation = Vector3Utility.AngleFlat(vector);
				moteThrown.SetVelocity(Vector3Utility.AngleFlat(vector), (float)num2);
				moteThrown.airTimeLeft = num / (float)num2 * 60f;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000241C File Offset: 0x0000061C
		public override void DrawEffectPreview(LocalTargetInfo target)
		{
			base.DrawEffectPreview(target);
			GenDraw.DrawFieldEdges(this.DamageArea(target));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002434 File Offset: 0x00000634
		private void DamageOnce(LocalTargetInfo target)
		{
			List<IntVec3> list = this.DamageArea(target);
			List<Thing> list2 = new List<Thing>
			{
				this.Caster
			};
			foreach (IntVec3 c in list)
			{
				foreach (Thing thing in c.GetThingList(this.Caster.Map))
				{
					Pawn pawn = thing as Pawn;
					if (pawn != null && !list2.Contains(pawn) && !pawn.Faction.HostileTo(this.Caster.Faction))
					{
						list2.Add(thing);
					}
				}
			}
			IntVec3 position = this.Caster.Position;
			Map map = this.Caster.Map;
			float radius = this.Radius;
			DamageDef damageDef = this.Props.damageDef;
			Thing caster = this.Caster;
			int damageAmount = this.Props.damageAmount;
			float num = -1f;
			SoundDef soundDef = null;
			ThingDef thingDef = null;
			ThingDef thingDef2 = null;
			Thing thing2 = null;
			ThingDef thingDef3 = null;
			float num2 = 0f;
			int num3 = 1;
			List<IntVec3> list3 = list;
			List<Thing> list4 = list2;
			GenExplosion.DoExplosion(position, map, radius, damageDef, caster, damageAmount, num, soundDef, thingDef, thingDef2, thing2, thingDef3, num2, num3, null, false, null, 0f, 1, 0f, false, null, list4, null, false, 1f, 0f, false, null, 1f, null, list3);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025AC File Offset: 0x000007AC
		private List<IntVec3> DamageArea(LocalTargetInfo target)
		{
			new List<IntVec3>();
			Vector3 dir = Vector3Utility.Yto0(target.Cell.ToVector3Shifted()) - Vector3Utility.Yto0(this.Caster.Position.ToVector3Shifted());
			List<IntVec3> list = GenRadial.RadialCellsAround(this.Caster.Position, this.Radius, false).ToList<IntVec3>();
			list.RemoveWhere((IntVec3 x) => !base.<DamageArea>g__ValidCell|1(x));
			return list;
		}

		// Token: 0x04000001 RID: 1
		private int damageTicksCD;

		// Token: 0x04000002 RID: 2
		private int damageCountRemain;

		// Token: 0x04000003 RID: 3
		private LocalTargetInfo curTarget;
	}
}
