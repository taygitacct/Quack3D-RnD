using System;

// Token: 0x020001C0 RID: 448
[Serializable]
public class NPCSpawnInfo
{
	// Token: 0x0600079F RID: 1951 RVA: 0x00026052 File Offset: 0x00024252
	public NPCSpawnInfo()
	{
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x00026061 File Offset: 0x00024261
	public NPCSpawnInfo(int npcid, int level, int rate)
	{
		this.NPCID = npcid;
		this.Level = level;
		this.Rate = rate;
	}

	// Token: 0x04000671 RID: 1649
	public int NPCID;

	// Token: 0x04000672 RID: 1650
	public int Level = 1;

	// Token: 0x04000673 RID: 1651
	public int Rate;
}
