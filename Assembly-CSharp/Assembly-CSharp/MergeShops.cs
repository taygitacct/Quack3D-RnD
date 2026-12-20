using System;
using System.Collections.Generic;

// Token: 0x0200031F RID: 799
public static class MergeShops
{
	// Token: 0x06001A5E RID: 6750 RVA: 0x000A7766 File Offset: 0x000A5966
	public static void Add(MergeShop shop)
	{
		if (MergeShops.Get(shop.MergeShopID) == null)
		{
			MergeShops.map[shop.MergeShopID] = shop;
		}
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x000A7786 File Offset: 0x000A5986
	public static void Clear()
	{
		MergeShops.map = new Dictionary<int, MergeShop>();
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x000A7792 File Offset: 0x000A5992
	public static MergeShop Get(int ID)
	{
		if (MergeShops.map.ContainsKey(ID))
		{
			return MergeShops.map[ID];
		}
		return null;
	}

	// Token: 0x040013E1 RID: 5089
	public static Dictionary<int, MergeShop> map = new Dictionary<int, MergeShop>();
}
