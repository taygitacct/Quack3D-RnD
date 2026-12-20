using System;
using System.Collections.Generic;

// Token: 0x02000347 RID: 839
public static class Shops
{
	// Token: 0x06001C87 RID: 7303 RVA: 0x000B1F23 File Offset: 0x000B0123
	public static void Clear()
	{
		Shops.map = new Dictionary<int, Shop>();
		Shops.LootBoxItemShop = new Dictionary<int, Shop>();
	}

	// Token: 0x06001C88 RID: 7304 RVA: 0x000B1F39 File Offset: 0x000B0139
	public static Shop Get(int ID, ShopType shopType)
	{
		if (shopType == ShopType.Shop && Shops.map.ContainsKey(ID))
		{
			return Shops.map[ID];
		}
		if (shopType == ShopType.LootBoxItemShop && Shops.LootBoxItemShop.ContainsKey(ID))
		{
			return Shops.LootBoxItemShop[ID];
		}
		return null;
	}

	// Token: 0x06001C89 RID: 7305 RVA: 0x000B1F78 File Offset: 0x000B0178
	public static void Add(Shop item)
	{
		if (item.Type == ShopType.Shop && !Shops.map.ContainsKey(item.ID))
		{
			Shops.map.Add(item.ID, item);
		}
		if (item.Type == ShopType.LootBoxItemShop && !Shops.LootBoxItemShop.ContainsKey(item.ID))
		{
			Shops.LootBoxItemShop.Add(item.ID, item);
		}
	}

	// Token: 0x040015C2 RID: 5570
	private static Dictionary<int, Shop> map = new Dictionary<int, Shop>();

	// Token: 0x040015C3 RID: 5571
	private static Dictionary<int, Shop> LootBoxItemShop = new Dictionary<int, Shop>();
}
