using System;
using System.Collections.Generic;

// Token: 0x020003CF RID: 975
public class ApiResponseLootBoxData : APIResponse
{
	// Token: 0x040018E2 RID: 6370
	public int ItemID;

	// Token: 0x040018E3 RID: 6371
	public string Name;

	// Token: 0x040018E4 RID: 6372
	public string Info;

	// Token: 0x040018E5 RID: 6373
	public int Rarity;

	// Token: 0x040018E6 RID: 6374
	public Dictionary<int, List<Item>> items;
}
