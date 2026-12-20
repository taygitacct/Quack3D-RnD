using System;
using System.Collections.Generic;

// Token: 0x020003E0 RID: 992
public class ComLoot
{
	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x06002039 RID: 8249 RVA: 0x000C849A File Offset: 0x000C669A
	public float TimeRemaining
	{
		get
		{
			return this.Duration - (GameTime.realtimeSinceServerStartup - this.timeStamp);
		}
	}

	// Token: 0x040019C2 RID: 6594
	public int ID;

	// Token: 0x040019C3 RID: 6595
	public int AreaID;

	// Token: 0x040019C4 RID: 6596
	public int CellID;

	// Token: 0x040019C5 RID: 6597
	public ComVector3 Position;

	// Token: 0x040019C6 RID: 6598
	public float Duration;

	// Token: 0x040019C7 RID: 6599
	public List<LootItem> Items;

	// Token: 0x040019C8 RID: 6600
	public float timeStamp;
}
