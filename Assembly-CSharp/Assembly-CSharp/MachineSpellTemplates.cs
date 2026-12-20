using System;
using System.Collections.Generic;

// Token: 0x020003BE RID: 958
public static class MachineSpellTemplates
{
	// Token: 0x06001F44 RID: 8004 RVA: 0x000C07D8 File Offset: 0x000BE9D8
	public static void Init(List<MachineSpellTemplate> spells)
	{
		foreach (MachineSpellTemplate spellT in spells)
		{
			MachineSpellTemplates.Add(spellT);
		}
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x000C0824 File Offset: 0x000BEA24
	public static void Add(MachineSpellTemplate spellT)
	{
		if (!MachineSpellTemplates.table.ContainsKey(spellT.ID))
		{
			MachineSpellTemplates.table.Add(spellT.ID, spellT);
		}
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x000C0849 File Offset: 0x000BEA49
	public static MachineSpellTemplate Get(int id)
	{
		if (MachineSpellTemplates.table.ContainsKey(id))
		{
			return MachineSpellTemplates.table[id];
		}
		return null;
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x000C0865 File Offset: 0x000BEA65
	public static List<MachineSpellTemplate> GetAll()
	{
		return new List<MachineSpellTemplate>(MachineSpellTemplates.table.Values);
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x000C0876 File Offset: 0x000BEA76
	public static void Upsert(MachineSpellTemplate spellT)
	{
		if (spellT == null)
		{
			return;
		}
		MachineSpellTemplates.table[spellT.ID] = spellT;
	}

	// Token: 0x0400186C RID: 6252
	private static Dictionary<int, MachineSpellTemplate> table = new Dictionary<int, MachineSpellTemplate>();
}
