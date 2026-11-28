using System;
using System.Collections.Generic;
using System.Linq;
using FixedPawnGenerate;
using RimWorld;
using Verse;

namespace FPG_BlueArchive
{
	// Token: 0x0200003A RID: 58
	[StaticConstructorOnStartup]
	public static class ModFixer
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000061BC File Offset: 0x000043BC
		private static ModContentPack BAMod
		{
			get
			{
				return LoadedModManager.RunningMods.FirstOrDefault((ModContentPack x) => x.PackageId == "mlmlmlm.cosplayequipmentbluearchive");
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000061E8 File Offset: 0x000043E8
		static ModFixer()
		{
			ModFixer.GenerateNPCPawnDefs();
			foreach (HairDef hairDef in from x in DefDatabase<HairDef>.AllDefs
			where x.modContentPack == ModFixer.BAMod
			select x)
			{
				hairDef.styleTags = new List<string>
				{
					"BA_Hair"
				};
			}
			CompProperties_PawnPowerUp item = DefDatabase<FixedPawnDef>.GetNamed("Shiroko", true).comps.FirstOrDefault((CompProperties x) => x is CompProperties_PawnPowerUp) as CompProperties_PawnPowerUp;
			foreach (FixedPawnDef fixedPawnDef in from x in DefDatabase<FixedPawnDef>.AllDefs
			where x.tags.Contains("BlueArchive")
			select x)
			{
				if (!fixedPawnDef.comps.Any((CompProperties x) => x is CompProperties_PawnPowerUp))
				{
					fixedPawnDef.comps.Add(item);
				}
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000062F8 File Offset: 0x000044F8
		private static void GenerateNPCPawnDefs()
		{
			foreach (FixedPawnDef originalDef in (from x in DefDatabase<FixedPawnDef>.AllDefs
			where x.tags.Contains("BlueArchive")
			select x).ToList<FixedPawnDef>())
			{
				FixedPawnDef def = new FixedPawnDef();
				ModFixer.CopyPawnDefValues(def, originalDef);
				DefDatabase<FixedPawnDef>.Add(def);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006380 File Offset: 0x00004580
		private static void CopyPawnDefValues(FixedPawnDef def, FixedPawnDef originalDef)
		{
			def.defName = originalDef.defName + "_NPC";
			def.generateRate = 1f;
			def.isUnique = false;
			def.tags = new List<string>
			{
				"BA_NPC"
			};
			def.faction = FPGDefOf.BA_Kivotos;
			def.comps = new List<CompProperties>();
			def.generateWeight = originalDef.generateWeight;
			def.race = originalDef.race;
			def.xenotype = originalDef.xenotype;
			def.gender = originalDef.gender;
			def.firstName = originalDef.firstName;
			def.lastName = originalDef.lastName;
			def.nickName = originalDef.nickName;
			def.chronologicalAge = originalDef.chronologicalAge;
			def.faceTattoo = originalDef.faceTattoo;
			def.bodyTattoo = originalDef.bodyTattoo;
			def.hairColor = originalDef.hairColor;
			def.beard = originalDef.beard;
			def.hair = originalDef.hair;
			def.age = originalDef.age;
			def.headType = originalDef.headType;
			def.bodyType = originalDef.bodyType;
			def.childHood = originalDef.childHood;
			def.adultHood = originalDef.adultHood;
			def.skinColor = originalDef.skinColor;
			def.equipment = originalDef.equipment;
			def.apparel = originalDef.apparel;
			def.inventory = originalDef.inventory;
			def.skills = originalDef.skills;
			def.hediffs = originalDef.hediffs;
			def.traits = originalDef.traits;
			def.abilities = new List<AbilityDef>();
			def.facialAnimationProps = originalDef.facialAnimationProps;
		}
	}
}
