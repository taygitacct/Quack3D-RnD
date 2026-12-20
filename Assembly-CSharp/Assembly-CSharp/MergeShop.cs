using System;
using System.Collections.Generic;

// Token: 0x0200031E RID: 798
public class MergeShop
{
	// Token: 0x040013DA RID: 5082
	public int MergeShopID;

	// Token: 0x040013DB RID: 5083
	public string Name;

	// Token: 0x040013DC RID: 5084
	public string BitFlagName;

	// Token: 0x040013DD RID: 5085
	public byte BitFlagIndex;

	// Token: 0x040013DE RID: 5086
	public int ScaleMapOverride;

	// Token: 0x040013DF RID: 5087
	public DateTime? TS;

	// Token: 0x040013E0 RID: 5088
	public Dictionary<int, Merge> Merges = new Dictionary<int, Merge>();
}
