using System;
using System.Collections.Generic;
using System.Linq;
using FixedPawnGenerate;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200003C RID: 60
	public class ModSetting_FPG_BlueArchive : ModSettings
	{
		// Token: 0x060000EB RID: 235 RVA: 0x000065BC File Offset: 0x000047BC
		public void Reset()
		{
			this.allowDailyBonus = true;
			this.dailyDropTime = 8;
			this.gachaFee = 5000;
			this.specifiedGacheFee = 5000;
			this.gachaRate = 1f;
			this.senseiTexturePath = "Tachie/Sensei";
			this.senseiPortraitOffsetX = 90;
			this.senseiPortraitOffsetY = 20;
			this.senseiPortraitScale = 0.5f;
			this.ResetGachaFailItems();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006624 File Offset: 0x00004824
		private void ResetGachaFailItems()
		{
			this.gachaFailItems.Clear();
			this.gachaFailItems.AddRange(new ItemData[]
			{
				new ItemData("Plasteel", 6),
				new ItemData("Steel", 25),
				new ItemData("Uranium", 8),
				new ItemData("Gold", 5),
				new ItemData("MealSurvivalPack", 2)
			});
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006694 File Offset: 0x00004894
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look<int>(ref this.dailyDropTime, "dailyDropTime", 8, false);
			Scribe_Values.Look<bool>(ref this.allowDailyBonus, "allowDailyBonus", true, false);
			Scribe_Values.Look<string>(ref this.senseiTexturePath, "senseiTexturePath", "Tachie/Sensei", false);
			Scribe_Values.Look<int>(ref this.senseiPortraitOffsetX, "senseiPortraitOffsetX", 90, false);
			Scribe_Values.Look<int>(ref this.senseiPortraitOffsetY, "senseiPortraitOffsetY", 20, false);
			Scribe_Values.Look<float>(ref this.senseiPortraitScale, "senseiPortraitScale", 0.5f, false);
			Scribe_Values.Look<int>(ref this.gachaFee, "gachaFee", 5000, false);
			Scribe_Values.Look<int>(ref this.specifiedGacheFee, "specifiedGacheFee", 5000, false);
			Scribe_Values.Look<float>(ref this.gachaRate, "gachaRate", 1f, false);
			Scribe_Collections.Look<ItemData>(ref this.gachaFailItems, "gachaFailItems", LookMode.Deep, Array.Empty<object>());
			if (Scribe.mode == LoadSaveMode.LoadingVars && this.gachaFailItems == null)
			{
				this.gachaFailItems = new List<ItemData>();
				this.ResetGachaFailItems();
			}
			if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs && this.gachaFailItems != null)
			{
				if (this.gachaFailItems.RemoveAll((ItemData x) => x == null) != 0)
				{
					Log.Warning("Some items in gachaFailItems is null");
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000067DC File Offset: 0x000049DC
		public void ApplySenseiPortraitSettings()
		{
			CompProperties_Tachie compProperties_Tachie = (CompProperties_Tachie)DefDatabase<FixedPawnDef>.GetNamed("Sensei", true).comps.First((CompProperties x) => x is CompProperties_Tachie);
			compProperties_Tachie.texture = this.senseiTexturePath;
			compProperties_Tachie.offsetX = (float)this.senseiPortraitOffsetX;
			compProperties_Tachie.offsetY = (float)this.senseiPortraitOffsetY;
			compProperties_Tachie.scale = this.senseiPortraitScale;
		}

		// Token: 0x0400006A RID: 106
		public bool allowDailyBonus = true;

		// Token: 0x0400006B RID: 107
		public int dailyDropTime = 8;

		// Token: 0x0400006C RID: 108
		public int gachaFee = 5000;

		// Token: 0x0400006D RID: 109
		public int specifiedGacheFee = 5000;

		// Token: 0x0400006E RID: 110
		public string senseiTexturePath = "Tachie/Sensei";

		// Token: 0x0400006F RID: 111
		public int senseiPortraitOffsetX = 90;

		// Token: 0x04000070 RID: 112
		public int senseiPortraitOffsetY = 20;

		// Token: 0x04000071 RID: 113
		public float senseiPortraitScale = 0.5f;

		// Token: 0x04000072 RID: 114
		public float gachaRate = 1f;

		// Token: 0x04000073 RID: 115
		public List<ItemData> gachaFailItems = new List<ItemData>
		{
			new ItemData("Plasteel", 6),
			new ItemData("Steel", 25),
			new ItemData("Uranium", 8),
			new ItemData("Gold", 5),
			new ItemData("MealSurvivalPack", 2)
		};
	}
}
