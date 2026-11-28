using System;
using System.Collections.Generic;
using System.Linq;
using FixedPawnGenerate;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x02000024 RID: 36
	public class GameComponent_FPG_BuleArchive : GameComponent
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005630 File Offset: 0x00003830
		public List<FixedPawnDef> RemainStudents
		{
			get
			{
				return new List<FixedPawnDef>(this.AllStudents.Except(this.spawnedStudents));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005648 File Offset: 0x00003848
		private List<FixedPawnDef> AllStudents
		{
			get
			{
				return DefDatabase<FixedPawnDef>.AllDefsListForReading.FindAll((FixedPawnDef x) => x.tags.Contains("BlueArchive"));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005673 File Offset: 0x00003873
		private List<FixedPawnDef> spawnedStudents
		{
			get
			{
				return new List<FixedPawnDef>(FixedPawnUtility.SpawnedPawnWithTag("BlueArchive"));
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005684 File Offset: 0x00003884
		public GameComponent_FPG_BuleArchive(Game game)
		{
			this.game = game;
			this.dropBonus = new DropBonus();
			Mod_FPG_BlueArchive.settings.ApplySenseiPortraitSettings();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000056B0 File Offset: 0x000038B0
		public override void FinalizeInit()
		{
			base.FinalizeInit();
			if (this.isFirstFrame)
			{
				Find.Storyteller.incidentQueue.Add(FPGDefOf.FPG_BuleArchiveDailyBonus, Find.TickManager.TicksGame + DropBonus.TicksOffset, StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.Misc, DropBonus.PlayerHome), 0);
				this.isFirstFrame = false;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005707 File Offset: 0x00003907
		public override void ExposeData()
		{
			base.ExposeData();
			this.dropBonus.ExposeData();
			Scribe_Values.Look<bool>(ref this.isFirstFrame, "isFirstFrame", false, false);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000572C File Offset: 0x0000392C
		internal bool IsSpawned(FixedPawnDef def)
		{
			return this.spawnedStudents.Contains(def);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000573C File Offset: 0x0000393C
		public void LogInfo()
		{
			string text = "============Blue Archive=================\n";
			int num = 0;
			foreach (FixedPawnDef fixedPawnDef in this.spawnedStudents)
			{
				text += string.Format("[{0}]{1}\n", num++, fixedPawnDef.defName);
			}
			Log.Warning(text);
		}

		// Token: 0x04000060 RID: 96
		public Game game;

		// Token: 0x04000061 RID: 97
		internal DropBonus dropBonus;

		// Token: 0x04000062 RID: 98
		private bool isFirstFrame = true;
	}
}
