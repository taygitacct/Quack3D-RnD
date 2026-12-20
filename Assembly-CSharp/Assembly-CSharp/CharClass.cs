using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;

// Token: 0x020003D0 RID: 976
public class CharClass
{
	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x06001FAA RID: 8106 RVA: 0x000C4223 File Offset: 0x000C2423
	public int ClassRank
	{
		get
		{
			return ClassRanks.GetRank(this.ClassXP);
		}
	}

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x06001FAB RID: 8107 RVA: 0x000C4230 File Offset: 0x000C2430
	public int ClassGloryRank
	{
		get
		{
			return ClassRanks.GetGloryRank(this.ClassGlory);
		}
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x000C4240 File Offset: 0x000C2440
	public CombatClass ToCombatClass()
	{
		List<CombatClass> list = (from c in Session.MyPlayerData.combatClassList
		where c.ID == this.ClassID
		select c).ToList<CombatClass>();
		if (list == null || list.Count == 0)
		{
			return null;
		}
		return list[0];
	}

	// Token: 0x040018E7 RID: 6375
	public int CharID;

	// Token: 0x040018E8 RID: 6376
	public int ClassID;

	// Token: 0x040018E9 RID: 6377
	public int ClassGlory;

	// Token: 0x040018EA RID: 6378
	public int ClassXP;

	// Token: 0x040018EB RID: 6379
	public bool bEquip;
}
