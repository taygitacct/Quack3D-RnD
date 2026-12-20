using System;
using System.Collections.Generic;

// Token: 0x02000311 RID: 785
public static class Items
{
	// Token: 0x060019EF RID: 6639 RVA: 0x000A4D5D File Offset: 0x000A2F5D
	public static void Clear()
	{
		Items.map = new Dictionary<int, Item>();
		Items.OnItemAddedToMap = null;
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x000A4D6F File Offset: 0x000A2F6F
	public static void Add(Item item)
	{
		if (!Items.map.ContainsKey(item.ID))
		{
			Items.map.Add(item.ID, item);
		}
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x000A4D94 File Offset: 0x000A2F94
	public static Item Get(int ID)
	{
		if (Items.map.ContainsKey(ID))
		{
			return Items.map[ID];
		}
		return null;
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x000A4DB0 File Offset: 0x000A2FB0
	public static void Add(List<Item> items)
	{
		foreach (Item item in items)
		{
			if (!Items.map.ContainsKey(item.ID))
			{
				Items.map.Add(item.ID, item);
				Action<Item> onItemAddedToMap = Items.OnItemAddedToMap;
				if (onItemAddedToMap != null)
				{
					onItemAddedToMap(item);
				}
			}
		}
	}

	// Token: 0x0400136F RID: 4975
	public static Action<Item> OnItemAddedToMap;

	// Token: 0x04001370 RID: 4976
	private static Dictionary<int, Item> map = new Dictionary<int, Item>();
}
