using System;
using LudeonTK;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200001E RID: 30
	public static class DebugActions
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004991 File Offset: 0x00002B91
		private static GameComponent_FPG_BuleArchive Manager
		{
			get
			{
				return Current.Game.GetComponent<GameComponent_FPG_BuleArchive>();
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000049A0 File Offset: 0x00002BA0
		[DebugAction("BlueArchive", "BA: Spawn All Characters", false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
		private static void SpawnAllCharacters()
		{
			GameComponent_FPG_BuleArchive component = Current.Game.GetComponent<GameComponent_FPG_BuleArchive>();
			int num = 0;
			while (component.RemainStudents.Count > 0)
			{
				num++;
				Pawn pawn;
				FPG_BuleArchiveUtility.TryGeneratePawn(Current.Game.CurrentMap, 0, out pawn, null, true);
			}
			Log.Warning(string.Format("Spawnd {0} BlueArchive pawns", num));
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000049F8 File Offset: 0x00002BF8
		[DebugAction("BlueArchive", "BA: Spawn One Character", false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
		private static void SpawnOneCharacter()
		{
			Pawn pawn;
			FPG_BuleArchiveUtility.TryGeneratePawn(Current.Game.CurrentMap, 0, out pawn, null, true);
			Log.Warning("Spawnd 1 BlueArchive pawn");
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004A24 File Offset: 0x00002C24
		[DebugAction("BlueArchive", "BA: Spawn Fixed Character", false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
		private static void SpawnFixedCharacter()
		{
			Find.WindowStack.Add(new Dialog_EnterCharacterDef(0));
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004A36 File Offset: 0x00002C36
		[DebugAction("BlueArchive", "BA: Log infomation", false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
		private static void LogInfo()
		{
			DebugActions.Manager.LogInfo();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004A44 File Offset: 0x00002C44
		[DebugAction("BlueArchive", "BA: Gacha Once", false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
		private static void GachaOnce()
		{
			Pawn pawn;
			FPG_BuleArchiveUtility.TryGeneratePawn(Current.Game.CurrentMap, 0, out pawn, null, false);
		}
	}
}
