using System;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200003B RID: 59
	public class ItemData : IExposable
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006524 File Offset: 0x00004724
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006532 File Offset: 0x00004732
		public ThingDef def
		{
			get
			{
				return DefDatabase<ThingDef>.GetNamed(this.defName, false);
			}
			set
			{
				if (value != null)
				{
					this.defName = value.defName;
					return;
				}
				this.defName = "";
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000654F File Offset: 0x0000474F
		public ItemData()
		{
			this.def = null;
			this.amount = 0;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006565 File Offset: 0x00004765
		public ItemData(ThingDef _def, int _amount)
		{
			this.def = _def;
			this.amount = _amount;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000657B File Offset: 0x0000477B
		public ItemData(string _defName, int _amount)
		{
			this.defName = _defName;
			this.amount = _amount;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006591 File Offset: 0x00004791
		public void ExposeData()
		{
			Scribe_Values.Look<string>(ref this.defName, "defName", "Steel", false);
			Scribe_Values.Look<int>(ref this.amount, "amount", 0, false);
		}

		// Token: 0x04000068 RID: 104
		private string defName;

		// Token: 0x04000069 RID: 105
		public int amount;
	}
}
