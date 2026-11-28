using System;
using FixedPawnGenerate;
using RimWorld;
using UnityEngine;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000020 RID: 32
	internal class Dialog_EnterCharacterDef : Window
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00004A66 File Offset: 0x00002C66
		public Dialog_EnterCharacterDef(int fee) : base(null)
		{
			this.fee = fee;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004A84 File Offset: 0x00002C84
		public override void PreOpen()
		{
			this.lineHeight = Text.CalcHeight("test", this.InitialSize.x);
			this.windowRect = GenUI.Rounded(new Rect(((float)UI.screenWidth - this.InitialSize.x) / 2f, ((float)UI.screenHeight - this.InitialSize.y) / 2f, this.InitialSize.x, this.InitialSize.y));
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004B02 File Offset: 0x00002D02
		public override Vector2 InitialSize
		{
			get
			{
				return new Vector2(260f, 100f);
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004B13 File Offset: 0x00002D13
		public override void OnAcceptKeyPressed()
		{
			base.OnAcceptKeyPressed();
			this.SpawnOne();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004B24 File Offset: 0x00002D24
		public override void DoWindowContents(Rect inRect)
		{
			Text.Anchor = 1;
			Widgets.Label(inRect, "EnterCharacterCode".Translate());
			Text.Anchor = 3;
			this.defName = Widgets.TextField(new Rect(inRect.x, inRect.y + this.lineHeight + this.margin, 175f, 30f), this.defName);
			if (Widgets.ButtonText(new Rect(inRect.x + 180f, inRect.y + this.lineHeight + this.margin, 50f, 30f), "OK".Translate(), true, true, true, null))
			{
				this.SpawnOne();
				this.Close(true);
			}
			Text.Anchor = 0;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004BF0 File Offset: 0x00002DF0
		private void SpawnOne()
		{
			FixedPawnDef named = DefDatabase<FixedPawnDef>.GetNamed(this.defName, false);
			if (named != null)
			{
				Pawn pawn;
				FPG_BuleArchiveUtility.TryGeneratePawn(Current.Game.CurrentMap, this.fee, out pawn, named, false);
				return;
			}
			Messages.Message("WrongDefName".Translate(), MessageTypeDefOf.RejectInput, true);
		}

		// Token: 0x04000054 RID: 84
		private readonly float margin = 10f;

		// Token: 0x04000055 RID: 85
		private float lineHeight;

		// Token: 0x04000056 RID: 86
		private string defName;

		// Token: 0x04000057 RID: 87
		private int fee;
	}
}
