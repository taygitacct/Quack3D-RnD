using System;
using System.Collections.Generic;

// Token: 0x02000308 RID: 776
public class TravelParams
{
	// Token: 0x17000345 RID: 837
	// (get) Token: 0x060019B2 RID: 6578 RVA: 0x000A3AA0 File Offset: 0x000A1CA0
	public string SpeedText
	{
		get
		{
			return (100f + this.speedBonus * 100f).ToString("0") + "%";
		}
	}

	// Token: 0x0400131C RID: 4892
	public float speedBonus;

	// Token: 0x0400131D RID: 4893
	public int mNpcID;

	// Token: 0x0400131E RID: 4894
	public int fNpcID;

	// Token: 0x0400131F RID: 4895
	public List<int> NpcIDPool = new List<int>();
}
