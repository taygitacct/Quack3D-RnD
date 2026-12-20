using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;

// Token: 0x02000352 RID: 850
public static class SpellTemplates
{
	// Token: 0x1400008C RID: 140
	// (add) Token: 0x06001D05 RID: 7429 RVA: 0x000B4F14 File Offset: 0x000B3114
	// (remove) Token: 0x06001D06 RID: 7430 RVA: 0x000B4F48 File Offset: 0x000B3148
	public static event Action SpellsLoaded;

	// Token: 0x06001D07 RID: 7431 RVA: 0x000B4F7B File Offset: 0x000B317B
	static SpellTemplates()
	{
		SpellTemplates.table = new Dictionary<int, List<SpellVersion>>();
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000B4FA5 File Offset: 0x000B31A5
	public static void Init(Dictionary<int, List<SpellVersion>> spellVersions)
	{
		SpellTemplates.table = spellVersions;
		SpellTemplates.CachePvpActions();
		SpellTemplates.CacheBaseActions();
		SpellTemplates.CacheHeroicSkills();
		Action spellsLoaded = SpellTemplates.SpellsLoaded;
		if (spellsLoaded == null)
		{
			return;
		}
		spellsLoaded();
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x000B4FCC File Offset: 0x000B31CC
	private static void CachePvpActions()
	{
		SpellTemplates.basePvpSpells.Clear();
		foreach (KeyValuePair<int, List<SpellVersion>> keyValuePair in SpellTemplates.table)
		{
			SpellVersion spellVersion = keyValuePair.Value.FirstOrDefault<SpellVersion>();
			if (spellVersion != null && spellVersion.spellTemplate.isPvpAction)
			{
				SpellTemplates.basePvpSpells.Add(SpellTemplates.GetBaseSpell(keyValuePair.Key));
			}
		}
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000B5054 File Offset: 0x000B3254
	private static void CacheBaseActions()
	{
		SpellTemplates.baseSpells.Clear();
		foreach (KeyValuePair<int, List<SpellVersion>> keyValuePair in SpellTemplates.table)
		{
			SpellVersion spellVersion = keyValuePair.Value.FirstOrDefault<SpellVersion>();
			if (spellVersion != null && spellVersion.spellTemplate.isBaseAction)
			{
				SpellTemplates.baseSpells.Add(SpellTemplates.GetBaseSpell(keyValuePair.Key));
			}
		}
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x000B50DC File Offset: 0x000B32DC
	private static void CacheHeroicSkills()
	{
		SpellTemplates.heroicSkills.Clear();
		foreach (KeyValuePair<int, List<SpellVersion>> keyValuePair in SpellTemplates.table)
		{
			SpellVersion spellVersion = keyValuePair.Value.FirstOrDefault<SpellVersion>();
			if (spellVersion != null && spellVersion.spellTemplate.heroicSkillBadgeID > 0)
			{
				SpellTemplates.heroicSkills.Add(SpellTemplates.GetBaseSpell(keyValuePair.Key));
			}
		}
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000B5168 File Offset: 0x000B3368
	public static bool InsertBaseIfMissing(SpellVersion version)
	{
		if (version == null || version.spellTemplate == null || SpellTemplates.table.ContainsKey(version.spellTemplate.ID))
		{
			return false;
		}
		SpellTemplates.table[version.spellTemplate.ID] = new List<SpellVersion>
		{
			version
		};
		SpellTemplates.CachePvpActions();
		SpellTemplates.CacheBaseActions();
		SpellTemplates.CacheHeroicSkills();
		return true;
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x000B51CC File Offset: 0x000B33CC
	public static List<SpellTemplate> GetAllBaseSpells()
	{
		return (from s in SpellTemplates.table.Keys.Select(new Func<int, SpellTemplate>(SpellTemplates.GetBaseSpell))
		where s != null
		select s).ToList<SpellTemplate>();
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x000B5220 File Offset: 0x000B3420
	public static List<string> GetUpgradeNames(int spellId)
	{
		List<string> list = new List<string>();
		List<SpellVersion> list2;
		if (!SpellTemplates.table.TryGetValue(spellId, out list2) || list2 == null)
		{
			return list;
		}
		SpellTemplate baseSpell = SpellTemplates.GetBaseSpell(spellId);
		string b = (baseSpell != null) ? baseSpell.name : null;
		foreach (SpellVersion spellVersion in list2)
		{
			string text;
			if (spellVersion == null)
			{
				text = null;
			}
			else
			{
				SpellTemplate spellTemplate = spellVersion.spellTemplate;
				text = ((spellTemplate != null) ? spellTemplate.name : null);
			}
			string text2 = text;
			if (!string.IsNullOrEmpty(text2) && !(text2 == b) && !list.Contains(text2))
			{
				list.Add(text2);
			}
		}
		return list;
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x000B52D8 File Offset: 0x000B34D8
	public static List<SpellTemplate> GetPvpActions()
	{
		return SpellTemplates.basePvpSpells;
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x000B52DF File Offset: 0x000B34DF
	public static List<SpellTemplate> GetBaseActions()
	{
		return SpellTemplates.baseSpells;
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x000B52E6 File Offset: 0x000B34E6
	public static List<SpellTemplate> GetHeroicSkills()
	{
		return SpellTemplates.heroicSkills;
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x000B52ED File Offset: 0x000B34ED
	public static SpellTemplate GetBaseSpell(int spellId)
	{
		return SpellTemplates.Get(spellId, null, 0, 0, 0);
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x000B52FC File Offset: 0x000B34FC
	public static List<SpellTemplate> GetOverrideSpells(int spellId, int classRank, int classId, int combo)
	{
		List<SpellTemplate> list = new List<SpellTemplate>();
		foreach (int item in SpellTemplates.GetOverrideEffectIDs(spellId, classRank))
		{
			List<int> effectIds = new List<int>
			{
				item
			};
			SpellTemplate spellFromEffectIDs = SpellTemplates.GetSpellFromEffectIDs(spellId, effectIds, classRank, classId, combo);
			if (spellFromEffectIDs != null)
			{
				list.Add(spellFromEffectIDs);
			}
		}
		return list;
	}

	// Token: 0x06001D14 RID: 7444 RVA: 0x000B5378 File Offset: 0x000B3578
	public static List<int> GetOverrideEffectIDs(int spellId, int classRank)
	{
		List<SpellVersion> source;
		if (!SpellTemplates.table.TryGetValue(spellId, out source))
		{
			return new List<int>();
		}
		return (from v in source
		where v.reqClassRank <= classRank && v.isSpellOverride && v.reqEffectIds.Count > 0
		select v).SelectMany((SpellVersion v) => v.reqEffectIds).Distinct<int>().ToList<int>();
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x000B53E8 File Offset: 0x000B35E8
	public static SpellTemplate Get(int spellId, List<Effect> effects, int classRank, int classId, int combo)
	{
		List<int> effectIds = new List<int>();
		if (effects != null && effects.Count > 0)
		{
			effectIds = (from e in effects
			select e.template.ID).ToList<int>();
		}
		return SpellTemplates.GetSpellFromEffectIDs(spellId, effectIds, classRank, classId, combo);
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x000B543D File Offset: 0x000B363D
	public static SpellTemplate Get(int spellId, Entity caster)
	{
		return SpellTemplates.Get(spellId, caster.effects, caster.ScaledClassRank, caster.EquippedClassID, caster.comboState.Get(spellId));
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x000B5464 File Offset: 0x000B3664
	private static SpellTemplate GetSpellFromEffectIDs(int spellId, List<int> effectIds, int classRank, int classId, int combo)
	{
		List<SpellVersion> list;
		if (!SpellTemplates.table.TryGetValue(spellId, out list))
		{
			return null;
		}
		foreach (SpellVersion spellVersion in list)
		{
			bool flag = spellVersion.reqEffectIds.All(new Func<int, bool>(effectIds.Contains));
			bool flag2 = classRank >= spellVersion.reqClassRank;
			bool flag3 = spellVersion.reqClass == 0 || classId == spellVersion.reqClass;
			bool flag4 = spellVersion.combo == 0 || spellVersion.combo == combo;
			if (flag && flag2 && flag3 && flag4)
			{
				return spellVersion.spellTemplate;
			}
		}
		return null;
	}

	// Token: 0x04001633 RID: 5683
	private static Dictionary<int, List<SpellVersion>> table;

	// Token: 0x04001634 RID: 5684
	private static List<SpellTemplate> basePvpSpells = new List<SpellTemplate>();

	// Token: 0x04001635 RID: 5685
	private static List<SpellTemplate> baseSpells = new List<SpellTemplate>();

	// Token: 0x04001636 RID: 5686
	private static List<SpellTemplate> heroicSkills = new List<SpellTemplate>();
}
