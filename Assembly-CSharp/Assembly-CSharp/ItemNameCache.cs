using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020005E4 RID: 1508
public static class ItemNameCache
{
	// Token: 0x060025AC RID: 9644 RVA: 0x000DC888 File Offset: 0x000DAA88
	public static string Name(int itemID)
	{
		return ItemNameCache.Find(itemID) ?? ("Item " + itemID.ToString());
	}

	// Token: 0x060025AD RID: 9645 RVA: 0x000DC8A8 File Offset: 0x000DAAA8
	public static string Find(int itemID)
	{
		if (itemID <= 0)
		{
			return null;
		}
		Item item = Items.Get(itemID);
		if (item != null && !string.IsNullOrEmpty(item.Name))
		{
			return item.Name;
		}
		MyPlayerData myPlayerData = Session.MyPlayerData;
		InventoryItem inventoryItem;
		if (myPlayerData == null)
		{
			inventoryItem = null;
		}
		else
		{
			List<InventoryItem> items = myPlayerData.items;
			inventoryItem = ((items != null) ? items.FirstOrDefault((InventoryItem i) => i.ID == itemID) : null);
		}
		InventoryItem inventoryItem2 = inventoryItem;
		if (inventoryItem2 != null && !string.IsNullOrEmpty(inventoryItem2.Name))
		{
			return inventoryItem2.Name;
		}
		string result;
		if (ItemNameCache.names.TryGetValue(itemID, out result))
		{
			return result;
		}
		if (!ItemNameCache.inFlight.Contains(itemID) && !ItemNameCache.notFound.Contains(itemID))
		{
			ItemNameCache.wanted.Add(itemID);
		}
		return null;
	}

	// Token: 0x060025AE RID: 9646 RVA: 0x000DC980 File Offset: 0x000DAB80
	public static void Remember(Item item)
	{
		if (item != null && item.ID > 0 && !string.IsNullOrEmpty(item.Name))
		{
			ItemNameCache.names[item.ID] = item.Name;
			ItemNameCache.wanted.Remove(item.ID);
		}
	}

	// Token: 0x060025AF RID: 9647 RVA: 0x000DC9D0 File Offset: 0x000DABD0
	public static void Remember(IEnumerable<Item> items)
	{
		if (items == null)
		{
			return;
		}
		foreach (Item item in items)
		{
			ItemNameCache.Remember(item);
		}
	}

	// Token: 0x060025B0 RID: 9648 RVA: 0x000DCA1C File Offset: 0x000DAC1C
	public static void Rename(int itemID, string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			ItemNameCache.names[itemID] = name;
		}
	}

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x060025B1 RID: 9649 RVA: 0x000DCA32 File Offset: 0x000DAC32
	public static bool Awaiting
	{
		get
		{
			return ItemNameCache.inFlight.Count > 0 && Time.unscaledTime - ItemNameCache.sentAt < 10f;
		}
	}

	// Token: 0x060025B2 RID: 9650 RVA: 0x000DCA58 File Offset: 0x000DAC58
	public static void Tick()
	{
		if (ItemNameCache.inFlight.Count > 0)
		{
			if (Time.unscaledTime - ItemNameCache.sentAt < 10f)
			{
				return;
			}
			ItemNameCache.notFound.UnionWith(ItemNameCache.inFlight);
			ItemNameCache.inFlight.Clear();
		}
		if (ItemNameCache.wanted.Count == 0 || Game.Instance == null || Game.Instance.aec == null)
		{
			return;
		}
		List<int> list = ItemNameCache.wanted.Take(100).ToList<int>();
		foreach (int item in list)
		{
			ItemNameCache.wanted.Remove(item);
			ItemNameCache.inFlight.Add(item);
		}
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Ids = list
		});
		ItemNameCache.sentAt = Time.unscaledTime;
	}

	// Token: 0x060025B3 RID: 9651 RVA: 0x000DCB54 File Offset: 0x000DAD54
	public static void OnResults(ResponseGetItemVisuals response)
	{
		ItemNameCache.Remember(response.Items);
		foreach (int item in from id in ItemNameCache.inFlight
		where !ItemNameCache.names.ContainsKey(id)
		select id)
		{
			ItemNameCache.notFound.Add(item);
		}
		ItemNameCache.inFlight.Clear();
	}

	// Token: 0x04002395 RID: 9109
	private const float Timeout = 10f;

	// Token: 0x04002396 RID: 9110
	private const int MaxBatch = 100;

	// Token: 0x04002397 RID: 9111
	private static readonly Dictionary<int, string> names = new Dictionary<int, string>();

	// Token: 0x04002398 RID: 9112
	private static readonly HashSet<int> wanted = new HashSet<int>();

	// Token: 0x04002399 RID: 9113
	private static readonly HashSet<int> inFlight = new HashSet<int>();

	// Token: 0x0400239A RID: 9114
	private static readonly HashSet<int> notFound = new HashSet<int>();

	// Token: 0x0400239B RID: 9115
	private static float sentAt = -1f;
}
