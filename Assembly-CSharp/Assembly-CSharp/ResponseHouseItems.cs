using System;
using System.Collections.Generic;

// Token: 0x020004FB RID: 1275
public class ResponseHouseItems : Response
{
	// Token: 0x04001E28 RID: 7720
	public int HouseID;

	// Token: 0x04001E29 RID: 7721
	public List<ComHouseItem> ItemsToAdd;

	// Token: 0x04001E2A RID: 7722
	public List<ComHouseItem> ItemsToRemove;

	// Token: 0x04001E2B RID: 7723
	public Dictionary<int, int> HouseItemCounts;

	// Token: 0x04001E2C RID: 7724
	public Dictionary<int, HouseItemInfo> HouseItemInfos;
}
