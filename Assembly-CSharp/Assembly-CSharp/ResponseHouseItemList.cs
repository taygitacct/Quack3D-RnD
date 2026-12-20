using System;
using System.Collections.Generic;
using Assets.Scripts.NetworkClient.CommClasses;

// Token: 0x020004F8 RID: 1272
public class ResponseHouseItemList : Response
{
	// Token: 0x04001E21 RID: 7713
	public int ItemID;

	// Token: 0x04001E22 RID: 7714
	public List<ComHouseItemListData> hItems;
}
