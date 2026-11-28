using System;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200001D RID: 29
	[StaticConstructorOnStartup]
	internal class WeaponChargesGizmo : Gizmo
	{
		// Token: 0x06000086 RID: 134 RVA: 0x000046A8 File Offset: 0x000028A8
		public WeaponChargesGizmo(CompWeaponCharges _comp)
		{
			this.comp = _comp;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000046B7 File Offset: 0x000028B7
		public override float GetWidth(float maxWidth)
		{
			return 160f;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000046C0 File Offset: 0x000028C0
		public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
		{
			Rect rect = new Rect(topLeft.x, topLeft.y, this.GetWidth(maxWidth), 75f);
			Widgets.DrawWindowBackground(rect);
			Rect rect2 = GenUI.ContractedBy(rect, 10f);
			Text.Font = GameFont.Small;
			TaggedString taggedString = "BA_ChargeStage".Translate(this.comp.Stage);
			float num = Text.CalcHeight(taggedString, rect2.width);
			Rect rect3;
			rect3..ctor(rect2.x, rect2.y, rect2.width, num);
			Text.Anchor = 3;
			Widgets.Label(rect3, taggedString);
			Text.Anchor = 0;
			float num2 = rect2.height - rect3.height;
			float num3 = num2 - 4f;
			float num4 = (num2 - num3) / 2f;
			Rect rect4;
			rect4..ctor(rect2.x, rect3.yMax + num4, rect2.width, num3);
			Widgets.FillableBar(rect4, (float)this.comp.CurrentCharge / (float)this.comp.Props.maxCharge, WeaponChargesGizmo.BarTex, WeaponChargesGizmo.EmptyBarTex, false);
			Text.Anchor = 4;
			rect4.y -= 2f;
			Widgets.Label(rect4, this.comp.CurrentCharge.ToString() + " / " + this.comp.Props.maxCharge.ToString());
			Text.Anchor = 0;
			for (int i = 0; i < this.comp.Props.chargeStages.Count - 1; i++)
			{
				int num5 = this.comp.Props.chargeStages[i];
				this.DrawThreshold(rect4, (float)num5 / (float)this.comp.Props.maxCharge);
			}
			return new GizmoResult(GizmoState.Clear);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004890 File Offset: 0x00002A90
		private void DrawThreshold(Rect rect, float percent)
		{
			Rect rect2 = default(Rect);
			rect2.width = 2f;
			rect2.height = 6f;
			rect2.x = rect.x + rect.width * percent - rect2.width / 2f;
			rect2.y = rect.y + (rect.height - rect2.height);
			GUI.DrawTexture(rect2, BaseContent.BlackTex);
		}

		// Token: 0x04000042 RID: 66
		private CompWeaponCharges comp;

		// Token: 0x04000043 RID: 67
		private static readonly Texture2D BarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.34f, 0.42f, 0.43f));

		// Token: 0x04000044 RID: 68
		private static readonly Texture2D BarHighlightTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.43f, 0.54f, 0.55f));

		// Token: 0x04000045 RID: 69
		private static readonly Texture2D EmptyBarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.03f, 0.035f, 0.05f));

		// Token: 0x04000046 RID: 70
		private static readonly Texture2D DragBarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.74f, 0.97f, 0.8f));
	}
}
