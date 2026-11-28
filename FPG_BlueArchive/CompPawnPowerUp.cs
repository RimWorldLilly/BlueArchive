using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FixedPawnGenerate;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000014 RID: 20
	internal class CompPawnPowerUp : ThingComp
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000324C File Offset: 0x0000144C
		public Pawn pawn
		{
			get
			{
				return this.parent as Pawn;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003259 File Offset: 0x00001459
		public CompProperties_PawnPowerUp Props
		{
			get
			{
				return (CompProperties_PawnPowerUp)this.props;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003266 File Offset: 0x00001466
		public int Level
		{
			get
			{
				return this.currentLevel;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000326E File Offset: 0x0000146E
		public int Star
		{
			get
			{
				return this.currentStar;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003276 File Offset: 0x00001476
		public StarStage CurStarStage
		{
			get
			{
				if (this.currentStar <= 0 || this.currentStar > this.Props.starStages.Count)
				{
					return null;
				}
				return this.Props.starStages[this.currentStar - 1];
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000032B3 File Offset: 0x000014B3
		public bool ReachMaxStar
		{
			get
			{
				return this.currentStar >= this.Props.starStages.Count;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000032D0 File Offset: 0x000014D0
		public float DamageFactor
		{
			get
			{
				return (float)this.currentLevel * this.Props.damageFactorPerLevel * (this.HasUniqueWeapon ? 1f : 0.1f);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000032FA File Offset: 0x000014FA
		public int ExpRequiredForNextLevel
		{
			get
			{
				return (int)this.Props.expCurve.Evaluate((float)(this.currentLevel + 1));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003316 File Offset: 0x00001516
		public float ExpPersent
		{
			get
			{
				return (float)this.currentExp / (float)this.ExpRequiredForNextLevel;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003328 File Offset: 0x00001528
		public int EligmaRequiredForNextStar
		{
			get
			{
				if (this.currentStar > 0 && this.currentStar < this.Props.starStages.Count)
				{
					return this.Props.starStages[this.currentStar].eligmaRequired;
				}
				StarStage curStarStage = this.CurStarStage;
				if (curStarStage == null)
				{
					return 1;
				}
				return curStarStage.eligmaRequired;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003383 File Offset: 0x00001583
		public float EligmaRequiredForNextStarPercent
		{
			get
			{
				return (float)this.currentEligma / (float)this.EligmaRequiredForNextStar;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003394 File Offset: 0x00001594
		public int CurEligma
		{
			get
			{
				return this.currentEligma;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000339C File Offset: 0x0000159C
		public float StarDamageFactor
		{
			get
			{
				StarStage curStarStage = this.CurStarStage;
				return (((curStarStage != null) ? new float?(curStarStage.damageFactor) : null) * (this.HasUniqueWeapon ? 1f : 0.1f)).GetValueOrDefault();
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003408 File Offset: 0x00001608
		public float IgnoreArmorChance
		{
			get
			{
				if (!this.HasUniqueWeapon)
				{
					return 0f;
				}
				StarStage curStarStage = this.CurStarStage;
				if (curStarStage == null)
				{
					return 0f;
				}
				return curStarStage.ignoreArmorChance;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0000342D File Offset: 0x0000162D
		public float RangedDodgeChance
		{
			get
			{
				StarStage curStarStage = this.CurStarStage;
				if (curStarStage == null)
				{
					return 0f;
				}
				return curStarStage.rangedDodgeChance;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003444 File Offset: 0x00001644
		public string CurStatDesc
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (!this.HasUniqueWeapon)
				{
					stringBuilder.AppendLine(ColoredText.Colorize("BA_PawnPowerUp_NoUniqueWeapon".Translate(), Color.red));
					stringBuilder.AppendLine();
				}
				if (this.currentLevel >= this.Props.maxLevel)
				{
					stringBuilder.AppendLine("BA_Level".Translate() + string.Format(": Max ({0})", this.currentLevel));
					stringBuilder.AppendLine("BA_Exp".Translate() + ": Max");
				}
				else
				{
					stringBuilder.AppendLine("BA_Level".Translate() + string.Format(": {0}", this.currentLevel));
					stringBuilder.AppendLine("BA_Exp".Translate() + string.Format(": {0} / {1}", this.currentExp, this.ExpRequiredForNextLevel));
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("BA_LevelBonus".Translate());
				stringBuilder.AppendLine("    {0} : {1}%".Formatted("BA_DamageBonus".Translate(), (this.DamageFactor * 100f).ToString("F0")));
				foreach (StatModifier statModifier in this.Props.statOffsets)
				{
					float statOffset = this.GetStatOffset(statModifier.stat);
					if (!Mathf.Approximately(statOffset, 0f))
					{
						stringBuilder.AppendLine("    " + statModifier.stat.LabelCap + ": " + statModifier.stat.Worker.ValueToString(statOffset, false, ToStringNumberSense.Offset));
					}
				}
				foreach (StatModifier statModifier2 in this.Props.statFactors)
				{
					float statFactor = this.GetStatFactor(statModifier2.stat);
					if (!Mathf.Approximately(statFactor, 1f))
					{
						stringBuilder.AppendLine("    " + statModifier2.stat.LabelCap + ": " + statModifier2.stat.Worker.ValueToString(statFactor, false, ToStringNumberSense.Factor));
					}
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("BA_Star".Translate() + ": " + new string('★', this.currentStar) + new string('☆', 3 - this.currentStar));
				if (this.ReachMaxStar)
				{
					stringBuilder.AppendLine("BA_MaxStarReached".Translate());
				}
				else
				{
					stringBuilder.AppendLine("BA_EligmaRequired".Translate(this.EligmaRequiredForNextStar - this.currentEligma));
				}
				if (this.StarDamageFactor > 0f)
				{
					stringBuilder.AppendLine("    " + "BA_DamageBonus".Translate() + ": " + ((this.StarDamageFactor * 100f).ToString("F0") + "%"));
				}
				if (this.IgnoreArmorChance > 0f)
				{
					stringBuilder.AppendLine("    " + "BA_IgnoreArmorChanceDesc".Translate(this.IgnoreArmorChance * 100f));
				}
				if (this.RangedDodgeChance > 0f)
				{
					stringBuilder.AppendLine("    " + "BA_RangedDodgeChanceDesc".Translate(this.RangedDodgeChance * 100f));
				}
				if (this.Level >= this.Props.oneShotKillMinLevel && this.Star >= this.Props.oneShotKillMinStar && this.HasUniqueWeapon)
				{
					stringBuilder.AppendLine("    " + "BA_OneShotKillChanceDesc".Translate(this.Props.oneShotKillChanceBase * 100f));
					if (DebugSettings.ShowDevGizmos)
					{
						stringBuilder.AppendLine("    Dev: Actucal OSK chance: " + (this.OneShotKillChance * 100f).ToString("F2") + "%");
					}
				}
				return stringBuilder.ToString().TrimEndNewlines();
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000391C File Offset: 0x00001B1C
		public bool HasUniqueWeapon
		{
			get
			{
				return this.hasUniqueWeaponInt;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003924 File Offset: 0x00001B24
		private float OneShotKillChance
		{
			get
			{
				Thing primary = this.pawn.equipment.Primary;
				CompEquippable primaryEq = this.pawn.equipment.PrimaryEq;
				if (primary == null || primaryEq == null)
				{
					return 0f;
				}
				int burstShotCount = primaryEq.PrimaryVerb.verbProps.burstShotCount;
				float statValueForPawn = primary.GetStatValueForPawn(StatDefOf.RangedWeapon_Cooldown, this.pawn, true);
				float warmupTime = primaryEq.PrimaryVerb.verbProps.warmupTime;
				float num = 60f / (statValueForPawn + warmupTime) * (float)burstShotCount;
				return this.Props.oneShotKillChanceBase * 100f / num;
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000039B8 File Offset: 0x00001BB8
		public override void CompTick()
		{
			base.CompTick();
			if (this.pawn.IsHashIntervalTick(30))
			{
				FixedPawnDef fixedPawnDef = PawnExtension.GetFixedPawnDef(this.pawn);
				ThingDef thingDef;
				if (fixedPawnDef == null)
				{
					thingDef = null;
				}
				else
				{
					List<FixedPawnDef.ThingData> equipment = fixedPawnDef.equipment;
					if (equipment == null)
					{
						thingDef = null;
					}
					else
					{
						FixedPawnDef.ThingData thingData = equipment.FirstOrDefault<FixedPawnDef.ThingData>();
						thingDef = ((thingData != null) ? thingData.thing : null);
					}
				}
				ThingDef thingDef2 = thingDef;
				if (thingDef2 == null)
				{
					this.hasUniqueWeaponInt = true;
				}
				else if (thingDef2 != null && this.pawn.equipment.Primary != null && this.pawn.equipment.Primary.def == thingDef2)
				{
					this.hasUniqueWeaponInt = true;
				}
				else
				{
					this.hasUniqueWeaponInt = false;
				}
			}
			if (this.oneShotKillCooldown > 0)
			{
				this.oneShotKillCooldown--;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003A6C File Offset: 0x00001C6C
		public override void Notify_KilledPawn(Pawn pawn)
		{
			base.Notify_KilledPawn(pawn);
			PawnKindDef kindDef = pawn.kindDef;
			int num = (int)(((kindDef != null) ? kindDef.combatPower : 10f) / 10f);
			this.EarnExp(num);
			MoteMaker.ThrowText(GenThing.TrueCenter(this.pawn), this.pawn.Map, string.Format("{0} Exp", num), Color.yellow, -1f);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003ADC File Offset: 0x00001CDC
		public override float GetStatFactor(StatDef stat)
		{
			float statFactorFromList = this.Props.statFactors.GetStatFactorFromList(stat);
			if (statFactorFromList != 1f)
			{
				return statFactorFromList * (float)this.currentLevel;
			}
			return base.GetStatFactor(stat);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003B14 File Offset: 0x00001D14
		public override float GetStatOffset(StatDef stat)
		{
			float statOffsetFromList = this.Props.statOffsets.GetStatOffsetFromList(stat);
			if (statOffsetFromList != 0f)
			{
				return statOffsetFromList * (float)this.currentLevel;
			}
			return base.GetStatOffset(stat);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003B4C File Offset: 0x00001D4C
		public override IEnumerable<Gizmo> CompGetGizmosExtra()
		{
			CompPawnPowerUp.<CompGetGizmosExtra>d__46 <CompGetGizmosExtra>d__ = new CompPawnPowerUp.<CompGetGizmosExtra>d__46(-2);
			<CompGetGizmosExtra>d__.<>4__this = this;
			return <CompGetGizmosExtra>d__;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003B5C File Offset: 0x00001D5C
		public virtual void GetStatsExplanation(StatDef stat, StringBuilder sb)
		{
			StringBuilder stringBuilder = new StringBuilder();
			float statOffset = this.GetStatOffset(stat);
			if (!Mathf.Approximately(statOffset, 0f))
			{
				stringBuilder.AppendLine("BA_LevelBonus".Translate() + ": " + stat.Worker.ValueToString(statOffset, false, ToStringNumberSense.Offset));
			}
			float statFactor = this.GetStatFactor(stat);
			if (!Mathf.Approximately(statFactor, 1f))
			{
				stringBuilder.AppendLine("BA_LevelBonus".Translate() + ": " + stat.Worker.ValueToString(statFactor, false, ToStringNumberSense.Factor));
			}
			if (stringBuilder.Length == 0)
			{
				return;
			}
			sb.Append(stringBuilder.ToString());
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003C18 File Offset: 0x00001E18
		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Values.Look<int>(ref this.currentExp, "currentExp", 0, false);
			Scribe_Values.Look<int>(ref this.currentLevel, "currentLevel", 1, false);
			Scribe_Values.Look<int>(ref this.currentStar, "currentStar", 0, false);
			Scribe_Values.Look<int>(ref this.currentEligma, "currentEligma", 0, false);
			Scribe_Values.Look<int>(ref this.oneShotKillCooldown, "oneShotKillCooldown", 0, false);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003C88 File Offset: 0x00001E88
		public void EarnExp(int amount)
		{
			this.currentExp += amount;
			while (this.currentExp >= this.ExpRequiredForNextLevel)
			{
				this.currentExp -= this.ExpRequiredForNextLevel;
				this.currentLevel++;
			}
			if (this.currentLevel >= this.Props.maxLevel)
			{
				this.currentLevel = this.Props.maxLevel;
				this.currentExp = 0;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003D00 File Offset: 0x00001F00
		public void EarnEligma(int amount)
		{
			this.currentEligma += amount;
			if (this.currentEligma >= this.EligmaRequiredForNextStar)
			{
				this.currentEligma -= this.EligmaRequiredForNextStar;
				this.currentStar++;
			}
			if (this.ReachMaxStar)
			{
				this.currentEligma = 0;
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003D5C File Offset: 0x00001F5C
		public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
		{
			absorbed = false;
			if (dinfo.Tool == null && Random.value < this.RangedDodgeChance)
			{
				absorbed = true;
				MoteMaker.ThrowText(GenThing.TrueCenter(this.pawn), this.pawn.Map, "BA_RangedDodge".Translate(), -1f);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003DB4 File Offset: 0x00001FB4
		public bool TryTriggerOneShotKill()
		{
			if (this.Level < this.Props.oneShotKillMinLevel || this.Star < this.Props.oneShotKillMinStar || this.oneShotKillCooldown > 0 || !this.HasUniqueWeapon)
			{
				return false;
			}
			if (Random.value < this.OneShotKillChance)
			{
				this.oneShotKillCooldown = this.Props.oneShotKillCooldown;
				return true;
			}
			return false;
		}

		// Token: 0x04000022 RID: 34
		private bool hasUniqueWeaponInt;

		// Token: 0x04000023 RID: 35
		private int oneShotKillCooldown;

		// Token: 0x04000024 RID: 36
		private int currentExp;

		// Token: 0x04000025 RID: 37
		private int currentLevel = 1;

		// Token: 0x04000026 RID: 38
		private int currentStar;

		// Token: 0x04000027 RID: 39
		private int currentEligma;
	}
}
