using System;
using System.Collections.Generic;
using System.Linq;
using FixedPawnGenerate;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000021 RID: 33
	internal class Dialog_GachaInterface : Window
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004C42 File Offset: 0x00002E42
		private ModSetting_FPG_BlueArchive Settings
		{
			get
			{
				return Mod_FPG_BlueArchive.settings;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004C49 File Offset: 0x00002E49
		public Dialog_GachaInterface() : base(null)
		{
			this.posters = ContentFinder<Texture2D>.GetAllInFolder("UI/GachaPosters").ToList<Texture2D>();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004C80 File Offset: 0x00002E80
		public override void PreOpen()
		{
			this.windowRect = GenUI.Rounded(new Rect(((float)UI.screenWidth - this.InitialSize.x) / 2f, ((float)UI.screenHeight - this.InitialSize.y) / 2f, this.InitialSize.x, this.InitialSize.y));
			this.draggable = true;
			this.forcePause = true;
			this.doCloseX = true;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004CF8 File Offset: 0x00002EF8
		public override Vector2 InitialSize
		{
			get
			{
				return new Vector2(768f, 432f);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004D09 File Offset: 0x00002F09
		public override void OnAcceptKeyPressed()
		{
			base.OnAcceptKeyPressed();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004D14 File Offset: 0x00002F14
		public override void DoWindowContents(Rect inRect)
		{
			int num = (from x in TradeUtility.AllLaunchableThingsForTrade(Find.CurrentMap, null)
			where x.def == ThingDefOf.Silver
			select x).Sum((Thing x) => x.stackCount);
			int gachaFee = this.Settings.gachaFee;
			Rect rect;
			rect..ctor(0f, 0f, 150f, Text.LineHeight);
			rect.x = inRect.x + inRect.width - rect.width - 10f;
			rect.y = inRect.y + 10f;
			this.DrawSilverLeft(rect, num);
			float num2 = (inRect.width / 2f - 30f) / 2f;
			Rect rect2;
			rect2..ctor(0f, 0f, num2, 40f);
			rect2.x = inRect.x + inRect.width - rect2.width - 10f;
			rect2.y = inRect.y + inRect.height - rect2.height - 20f - Text.LineHeight;
			int num3 = Mathf.Min(10, num / gachaFee);
			if (Widgets.ButtonText(rect2, "BA_Gacha".Translate() + string.Format("x{0}", num3), true, true, true, new TextAnchor?(4)))
			{
				this.DoGacha(num3);
			}
			Rect rect3;
			rect3..ctor(0f, 0f, num2, 40f);
			rect3.x = rect2.x - rect3.width - 10f;
			rect3.y = rect2.y;
			if (Widgets.ButtonText(rect3, "BA_Gacha".Translate() + "x1", true, true, true, new TextAnchor?(4)))
			{
				this.DoGacha(1);
			}
			Rect rect4 = GenUI.RightHalf(inRect);
			rect4.y = rect4.y + 20f + rect.height;
			rect4.height = rect2.y - rect4.y - 10f;
			Text.Font = GameFont.Medium;
			string text = "<b>" + "BA_GachaUITitle".Translate() + "</b>";
			float num4 = Text.CalcHeight(text, rect4.width);
			Rect rect5;
			rect5..ctor(rect4.x, rect4.y, rect4.width, num4);
			Widgets.Label(rect5, text);
			Text.Font = GameFont.Small;
			Widgets.TextArea(new Rect(rect4.x, rect5.y + rect5.height + 10f, rect4.width, rect4.height - rect5.height - 10f), "BA_GachaUIDesc".Translate(this.Settings.gachaFee, this.Settings.gachaRate * 100f, this.Settings.specifiedGacheFee), true);
			Rect rect6 = GenUI.LeftHalf(inRect);
			try
			{
				Widgets.DrawTextureFitted(rect6, this.posters[this.posterIndex], 1f);
			}
			catch (Exception ex)
			{
				Log.Error("[FPG_BlueArchive] Draw gacha poster error: " + ex.Message);
			}
			if (Widgets.ButtonInvisible(rect6, true))
			{
				this.posterIndex++;
				if (this.posterIndex >= this.posters.Count)
				{
					this.posterIndex = 0;
				}
			}
			Rect rect7;
			rect7..ctor(rect4.x, 0f, inRect.width / 2f, Text.LineHeight);
			rect7.y = inRect.y + inRect.height - rect7.height - 10f;
			this.DrawSpecifiedGacha(rect7);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005120 File Offset: 0x00003320
		private void DoGacha(int count)
		{
			FPG_BuleArchiveUtility.TryGeneratePawn(Find.CurrentMap, this.Settings.gachaFee, count);
			this.Close(true);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005140 File Offset: 0x00003340
		private void DoSpecifiedGacha(string characterCode)
		{
			FixedPawnDef named = DefDatabase<FixedPawnDef>.GetNamed(this.specifiedGachaInput, false);
			if (named != null)
			{
				Pawn pawn;
				FPG_BuleArchiveUtility.TryGeneratePawn(Current.Game.CurrentMap, this.Settings.specifiedGacheFee, out pawn, named, false);
			}
			else
			{
				Messages.Message("WrongDefName".Translate(), MessageTypeDefOf.RejectInput, true);
			}
			this.Close(true);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000051A0 File Offset: 0x000033A0
		private void DrawSpecifiedGacha(Rect rect)
		{
			string text = "BA_CharacterCode".Translate();
			Rect rect2 = GenUI.LeftPartPixels(rect, Text.CalcSize(text).x + 10f);
			Widgets.Label(rect2, text);
			Rect rect3;
			rect3..ctor(rect.x + rect2.width, rect.y, 120f, rect.height);
			this.specifiedGachaInput = Widgets.TextField(rect3, this.specifiedGachaInput);
			string text2 = "BA_SpecifiedGacha".Translate();
			float num = Text.CalcSize(text2).x + 10f;
			if (Widgets.ButtonText(GenUI.RightPartPixels(rect, num), text2, true, true, true, null))
			{
				this.DoSpecifiedGacha(this.specifiedGachaInput);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005264 File Offset: 0x00003464
		private void DrawSilverLeft(Rect rect, int silverLeft)
		{
			Rect rect2 = GenUI.LeftPartPixels(rect, rect.height);
			Widgets.DrawTextureFitted(rect2, ThingDefOf.Silver.uiIcon, 1f);
			Rect rect3 = GenUI.RightPartPixels(rect, rect.width - rect2.width - 5f);
			Text.Anchor = 3;
			Widgets.Label(rect3, silverLeft.ToString());
			Text.Anchor = 0;
		}

		// Token: 0x04000058 RID: 88
		private string specifiedGachaInput = "";

		// Token: 0x04000059 RID: 89
		private List<Texture2D> posters = new List<Texture2D>();

		// Token: 0x0400005A RID: 90
		private int posterIndex;
	}
}
