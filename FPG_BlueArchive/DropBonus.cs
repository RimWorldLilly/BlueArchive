using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000030 RID: 48
	internal class DropBonus : IExposable
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005B88 File Offset: 0x00003D88
		private static float dailyDropTime
		{
			get
			{
				return (float)Mod_FPG_BlueArchive.settings.dailyDropTime;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00005B98 File Offset: 0x00003D98
		public static int TicksOffset
		{
			get
			{
				float num = GenLocalDate.HourFloat(DropBonus.PlayerHome);
				int ticksGame = Find.TickManager.TicksGame;
				int num2 = (int)((DropBonus.dailyDropTime - num) * 2500f);
				if (num2 <= 100)
				{
					num2 += 60000;
				}
				return num2;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005BD8 File Offset: 0x00003DD8
		public static Map PlayerHome
		{
			get
			{
				foreach (Map map in Find.Maps)
				{
					if (map.IsPlayerHome)
					{
						return map;
					}
				}
				return null;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005C34 File Offset: 0x00003E34
		public void Daily()
		{
			if (!Mod_FPG_BlueArchive.settings.allowDailyBonus)
			{
				return;
			}
			Map playerHome = DropBonus.PlayerHome;
			Thing thing = ThingMaker.MakeThing(DropBonus.bonusItemType[this.index], null);
			thing.stackCount = DropBonus.bonusItemCount[this.index];
			int num = this.index + 1;
			this.index = num;
			if (num >= 10)
			{
				this.index = 0;
			}
			TradeUtility.SpawnDropPod(DropCellFinder.TradeDropSpot(playerHome), playerHome, thing);
			string value = thing.def.label + "x" + thing.stackCount.ToString();
			IncidentDef fpg_BuleArchiveDailyBonus = FPGDefOf.FPG_BuleArchiveDailyBonus;
			ChoiceLetter let = LetterMaker.MakeLetter(fpg_BuleArchiveDailyBonus.letterLabel, fpg_BuleArchiveDailyBonus.letterText.Translate(value), fpg_BuleArchiveDailyBonus.letterDef, thing, null, null, null);
			Find.LetterStack.ReceiveLetter(let, null, 0, true);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005D15 File Offset: 0x00003F15
		public void ExposeData()
		{
			Scribe_Values.Look<int>(ref this.index, "index", 0, false);
		}

		// Token: 0x04000063 RID: 99
		public int index;

		// Token: 0x04000064 RID: 100
		private static readonly List<ThingDef> bonusItemType = new List<ThingDef>
		{
			ThingDefOf.Steel,
			ThingDefOf.Plasteel,
			ThingDefOf.Uranium,
			ThingDefOf.Steel,
			ThingDefOf.Gold,
			ThingDefOf.Steel,
			ThingDefOf.Plasteel,
			ThingDefOf.Uranium,
			ThingDefOf.Steel,
			ThingDefOf.Gold
		};

		// Token: 0x04000065 RID: 101
		private static readonly List<int> bonusItemCount = new List<int>
		{
			50,
			10,
			10,
			50,
			2,
			100,
			20,
			20,
			100,
			4
		};
	}
}
