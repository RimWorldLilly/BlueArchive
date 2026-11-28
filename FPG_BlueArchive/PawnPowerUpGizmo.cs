using System;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200001C RID: 28
	[StaticConstructorOnStartup]
	internal class PawnPowerUpGizmo : Gizmo
	{
		// Token: 0x06000080 RID: 128 RVA: 0x000043B8 File Offset: 0x000025B8
		public PawnPowerUpGizmo(CompPawnPowerUp comp)
		{
			this.comp = comp;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000043C7 File Offset: 0x000025C7
		public override float GetWidth(float maxWidth)
		{
			return 160f;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000043D0 File Offset: 0x000025D0
		public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
		{
			Rect rect;
			rect..ctor(topLeft.x, topLeft.y, this.GetWidth(maxWidth), 75f);
			Widgets.DrawWindowBackground(rect);
			rect = GenUI.ContractedBy(rect, 10f);
			Text.Anchor = 3;
			string text = string.Format("{0} Lv. {1}", this.comp.pawn.NameShortColored, this.comp.Level);
			float num = Text.CalcHeight(text, rect.width);
			Rect rect2;
			rect2..ctor(rect.x, rect.y, rect.width, num);
			Widgets.Label(rect2, text);
			Text.Anchor = 5;
			string text2 = new string('★', this.comp.Star);
			text2 += new string('☆', 3 - this.comp.Star);
			Widgets.Label(rect2, text2);
			Text.Anchor = 0;
			TooltipHandler.TipRegion(rect2, () => this.comp.CurStatDesc, this.comp.GetHashCode());
			Widgets.DrawHighlightIfMouseover(rect2);
			float num2 = rect.height - rect2.height;
			float num3 = num2 - 4f;
			float num4 = (num2 - num3) / 2f;
			Rect rect3;
			rect3..ctor(rect.x, rect2.yMax + num4, rect.width, num3);
			Widgets.FillableBar(rect3, this.comp.ExpPersent, PawnPowerUpGizmo.BarTex, PawnPowerUpGizmo.EmptyBarTex, false);
			Text.Anchor = 4;
			rect3.y -= 2f;
			Text.Anchor = 0;
			Widgets.FillableBar(GenUI.TopPartPixels(rect3, 4f), this.comp.EligmaRequiredForNextStarPercent, PawnPowerUpGizmo.EligmaBarTex, PawnPowerUpGizmo.EmptyBarTex, false);
			for (int i = 1; i < 12; i++)
			{
				this.DrawThreshold(rect3, (float)i / 12f);
			}
			return new GizmoResult(GizmoState.Clear);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000045B8 File Offset: 0x000027B8
		private void DrawThreshold(Rect rect, float percent)
		{
			Rect rect2 = default(Rect);
			rect2.width = 2f;
			rect2.height = 6f;
			rect2.x = rect.x + rect.width * percent - rect2.width / 2f;
			rect2.y = rect.y + (rect.height - rect2.height);
			GUI.DrawTexture(rect2, BaseContent.BlackTex);
		}

		// Token: 0x0400003E RID: 62
		private static readonly Texture2D BarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.34f, 0.42f, 0.43f));

		// Token: 0x0400003F RID: 63
		private static readonly Texture2D EmptyBarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.03f, 0.035f, 0.05f));

		// Token: 0x04000040 RID: 64
		private static readonly Texture2D EligmaBarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.92f, 0.86f, 0.23f));

		// Token: 0x04000041 RID: 65
		private CompPawnPowerUp comp;
	}
}
