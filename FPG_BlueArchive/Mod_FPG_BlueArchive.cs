using System;
using System.Collections.Generic;
using FixedPawnGenerate;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200003D RID: 61
	public class Mod_FPG_BlueArchive : Mod
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000691D File Offset: 0x00004B1D
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00006924 File Offset: 0x00004B24
		public static ModSetting_FPG_BlueArchive settings { get; private set; }

		// Token: 0x060000F2 RID: 242 RVA: 0x0000692C File Offset: 0x00004B2C
		public Mod_FPG_BlueArchive(ModContentPack content) : base(content)
		{
			Mod_FPG_BlueArchive.settings = base.GetSettings<ModSetting_FPG_BlueArchive>();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006950 File Offset: 0x00004B50
		public override void DoSettingsWindowContents(Rect inRect)
		{
			float gapHeight = 6f;
			Listing_Standard listing_Standard = new Listing_Standard();
			Rect rect = inRect;
			rect.width = inRect.width * 0.8f;
			rect.x = inRect.x + (float)((int)((double)inRect.width * 0.1));
			listing_Standard.Begin(rect);
			listing_Standard.GapLine(gapHeight);
			listing_Standard.Gap(gapHeight);
			listing_Standard.CheckboxLabeled("allowDailyBonus".Translate(), ref Mod_FPG_BlueArchive.settings.allowDailyBonus, null, 0f, 1f);
			listing_Standard.Gap(gapHeight);
			Listing_StandardExtentison.TextFieldNumericLabeled<int>(listing_Standard, "DailyBonusTime".Translate(), ref Mod_FPG_BlueArchive.settings.dailyDropTime, ref this.dailyDropTimeBuffer, 0.7f, null, 0f, 23f);
			this.DoSenseiPortraitSettings(listing_Standard);
			Text.Font = GameFont.Medium;
			listing_Standard.GapLine(gapHeight);
			listing_Standard.Gap(gapHeight);
			listing_Standard.Label("BA_GachaTitle".Translate(), -1f, null);
			Text.Font = GameFont.Small;
			listing_Standard.Gap(gapHeight);
			Listing_StandardExtentison.TextFieldNumericLabeled<int>(listing_Standard, "BA_GachaFee".Translate(), ref Mod_FPG_BlueArchive.settings.gachaFee, ref this.gachaFeeBuffer, 0.7f, "BA_GachaFee_description".Translate(), 0f, 1E+09f);
			listing_Standard.Gap(gapHeight);
			Listing_StandardExtentison.TextFieldNumericLabeled<int>(listing_Standard, "BA_SpecifiedGachaFee".Translate(), ref Mod_FPG_BlueArchive.settings.specifiedGacheFee, ref this.specifiedGachaFeeBuffer, 0.7f, "BA_SpecifiedGachaFee_description".Translate(), 0f, 1E+09f);
			listing_Standard.Gap(gapHeight);
			Listing_StandardExtentison.TextFieldNumericLabeled<float>(listing_Standard, "BA_GachaRate".Translate(), ref Mod_FPG_BlueArchive.settings.gachaRate, ref this.gachaRateBuffer, 0.7f, "BA_GachaRate_description".Translate(), 0f, 1f);
			this.DoGachaFaileItemsSettings(listing_Standard);
			listing_Standard.GapLine(gapHeight);
			if (Listing_StandardExtentison.ButtonTextCenter(listing_Standard, "Reset".Translate(), null, 0.1f))
			{
				Mod_FPG_BlueArchive.settings.Reset();
				this.ResetBuffer();
			}
			listing_Standard.End();
			base.DoSettingsWindowContents(inRect);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006B7B File Offset: 0x00004D7B
		public override string SettingsCategory()
		{
			return "Characters - Blue Archive";
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006B84 File Offset: 0x00004D84
		private void ResetBuffer()
		{
			this.gachaRateBuffer = Mod_FPG_BlueArchive.settings.gachaRate.ToString();
			this.dailyDropTimeBuffer = Mod_FPG_BlueArchive.settings.dailyDropTime.ToString();
			this.gachaFeeBuffer = Mod_FPG_BlueArchive.settings.gachaFee.ToString();
			for (int i = 0; i < Mod_FPG_BlueArchive.settings.gachaFailItems.Count; i++)
			{
				this.gachaFailItemsBuffer[i] = Mod_FPG_BlueArchive.settings.gachaFailItems[i].amount.ToString();
			}
			this.senseiPortraitOffsetXBuffer = Mod_FPG_BlueArchive.settings.senseiPortraitOffsetX.ToString();
			this.senseiPortraitOffsetYBuffer = Mod_FPG_BlueArchive.settings.senseiPortraitOffsetY.ToString();
			this.senseiPortraitScaleBuffer = Mod_FPG_BlueArchive.settings.senseiPortraitScale.ToString();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006C4C File Offset: 0x00004E4C
		private void DoGachaFaileItemsSettings(Listing_Standard listing)
		{
			float lineHeight = Text.LineHeight;
			float num = 100f;
			List<ThingDef> list = new List<ThingDef>
			{
				ThingDefOf.Steel,
				ThingDefOf.Plasteel,
				ThingDefOf.Uranium,
				ThingDefOf.Gold,
				ThingDefOf.MealSurvivalPack
			};
			listing.Gap(6f);
			Text.Font = GameFont.Medium;
			Rect rect = listing.GetRect(Text.LineHeight, 1f);
			Widgets.Label(rect, "BA_GachaItemsTitle".Translate());
			Text.Font = GameFont.Small;
			TooltipHandler.TipRegion(rect, "BA_GachaItemsTitle_description".Translate());
			if (Mouse.IsOver(rect))
			{
				Widgets.DrawHighlight(rect);
			}
			listing.Gap(6f);
			rect = listing.GetRect(lineHeight, 1f);
			Rect rect2;
			rect2..ctor(rect.x + rect.width - lineHeight, rect.y, lineHeight, lineHeight);
			Rect rect3 = new Rect(rect2.x - num - 6f, rect.y, num, lineHeight);
			Widgets.Label(rect, "BA_Item".Translate());
			Widgets.Label(rect3, "BA_Amount".Translate());
			if (Widgets.ButtonImage(rect2, TexButton.Add, true, null))
			{
				List<FloatMenuOption> list2 = new List<FloatMenuOption>();
				using (List<ThingDef>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ThingDef thingDef = enumerator.Current;
						list2.Add(new FloatMenuOption(thingDef.label, delegate()
						{
							Mod_FPG_BlueArchive.settings.gachaFailItems.Insert(0, new ItemData(thingDef, (int)(50f / thingDef.BaseMarketValue)));
						}, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					}
				}
				if (list2.Any<FloatMenuOption>())
				{
					Find.WindowStack.Add(new FloatMenu(list2));
				}
			}
			if (Mod_FPG_BlueArchive.settings.gachaFailItems == null)
			{
				Log.Error("gachaFailItems is null");
				return;
			}
			for (int i = 0; i < Mod_FPG_BlueArchive.settings.gachaFailItems.Count; i++)
			{
				ItemData itemData = Mod_FPG_BlueArchive.settings.gachaFailItems[i];
				listing.Gap(6f);
				rect = listing.GetRect(20f, 1f);
				rect2..ctor(rect.x + rect.width - lineHeight, rect.y, lineHeight, lineHeight);
				Rect rect4 = new Rect(rect2.x - num - 6f, rect.y, num, lineHeight);
				Widgets.Label(rect, itemData.def.label ?? "");
				Widgets.TextFieldNumeric<int>(rect4, ref itemData.amount, ref this.gachaFailItemsBuffer[i], 0f, 1E+09f);
				if (Widgets.ButtonImage(rect2, TexButton.Minus, true, null))
				{
					Mod_FPG_BlueArchive.settings.gachaFailItems.Remove(itemData);
				}
				if (Mouse.IsOver(rect))
				{
					Widgets.DrawHighlight(rect);
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006F38 File Offset: 0x00005138
		private void DoSenseiPortraitSettings(Listing_Standard listing)
		{
			float lineHeight = Text.LineHeight;
			listing.GapLine(6f);
			Mod_FPG_BlueArchive.settings.senseiTexturePath = Listing_StandardExtentison.TextEntryLabeled(listing, "BA_senseiTexturePath".Translate(), Mod_FPG_BlueArchive.settings.senseiTexturePath, "BA_senseiTexturePath_description".Translate(), 0.4f, 1);
			if (Mod_FPG_BlueArchive.settings.senseiTexturePath == "")
			{
				Mod_FPG_BlueArchive.settings.senseiTexturePath = "Tachie/Sensei";
			}
			listing.Gap(listing.verticalSpacing);
			Rect rect = listing.GetRect(lineHeight, 1f);
			Rect[] array = this.DivideRect(rect, 3, 5f);
			this.DoTextFieldNumericLabeled<int>(array[0], "BA_senseiPortraitOffsetX".Translate(), ref Mod_FPG_BlueArchive.settings.senseiPortraitOffsetX, ref this.senseiPortraitOffsetXBuffer, 0.5f, "BA_senseiPortraitOffsetX_description".Translate(), 0f, 1E+09f);
			this.DoTextFieldNumericLabeled<int>(array[1], "BA_senseiPortraitOffsetY".Translate(), ref Mod_FPG_BlueArchive.settings.senseiPortraitOffsetY, ref this.senseiPortraitOffsetYBuffer, 0.5f, "BA_senseiPortraitOffsetYBuffer_description".Translate(), 0f, 1E+09f);
			this.DoTextFieldNumericLabeled<float>(array[2], "BA_senseiPortraitScale".Translate(), ref Mod_FPG_BlueArchive.settings.senseiPortraitScale, ref this.senseiPortraitScaleBuffer, 0.5f, "BA_senseiPortraitScaleBuffer_description".Translate(), 0f, 1E+09f);
			listing.Gap(listing.verticalSpacing);
			Mod_FPG_BlueArchive.settings.ApplySenseiPortraitSettings();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000070D4 File Offset: 0x000052D4
		private Rect[] DivideRect(Rect rect, int divisions, float gap = 5f)
		{
			Rect[] array = new Rect[divisions];
			float num = (rect.width - (float)(divisions - 1) * gap) / (float)divisions;
			for (int i = 0; i < divisions; i++)
			{
				array[i] = new Rect(rect.x + (float)i * (num + gap), rect.y, num, rect.height);
			}
			return array;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007130 File Offset: 0x00005330
		private void DoTextFieldNumericLabeled<T>(Rect rect, string label, ref T value, ref string buffer, float labelPct = 0.5f, string tooltip = null, float min = 0f, float max = 1E+09f) where T : struct
		{
			Rect rect2 = GenUI.LeftPart(rect, labelPct);
			Rect rect3 = GenUI.RightPart(rect, 1f - labelPct);
			if (!tooltip.NullOrEmpty())
			{
				if (Mouse.IsOver(rect2))
				{
					Widgets.DrawHighlight(rect2);
				}
				TooltipHandler.TipRegion(rect2, tooltip);
			}
			Widgets.Label(rect2, label);
			Widgets.TextFieldNumeric<T>(rect3, ref value, ref buffer, min, max);
		}

		// Token: 0x04000074 RID: 116
		private string gachaRateBuffer;

		// Token: 0x04000075 RID: 117
		private string dailyDropTimeBuffer;

		// Token: 0x04000076 RID: 118
		private string gachaFeeBuffer;

		// Token: 0x04000077 RID: 119
		private string specifiedGachaFeeBuffer;

		// Token: 0x04000078 RID: 120
		private string[] gachaFailItemsBuffer = new string[100];

		// Token: 0x04000079 RID: 121
		private string senseiPortraitOffsetXBuffer;

		// Token: 0x0400007A RID: 122
		private string senseiPortraitOffsetYBuffer;

		// Token: 0x0400007B RID: 123
		private string senseiPortraitScaleBuffer;
	}
}
