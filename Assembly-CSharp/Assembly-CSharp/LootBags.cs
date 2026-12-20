using System;
using System.Collections.Generic;

// Token: 0x02000319 RID: 793
public static class LootBags
{
	// Token: 0x14000055 RID: 85
	// (add) Token: 0x06001A38 RID: 6712 RVA: 0x000A7088 File Offset: 0x000A5288
	// (remove) Token: 0x06001A39 RID: 6713 RVA: 0x000A70BC File Offset: 0x000A52BC
	public static event Action<int> BagAdded;

	// Token: 0x14000056 RID: 86
	// (add) Token: 0x06001A3A RID: 6714 RVA: 0x000A70F0 File Offset: 0x000A52F0
	// (remove) Token: 0x06001A3B RID: 6715 RVA: 0x000A7124 File Offset: 0x000A5324
	public static event Action<int> BagRemoved;

	// Token: 0x14000057 RID: 87
	// (add) Token: 0x06001A3C RID: 6716 RVA: 0x000A7158 File Offset: 0x000A5358
	// (remove) Token: 0x06001A3D RID: 6717 RVA: 0x000A718C File Offset: 0x000A538C
	public static event Action<int, int> LootItemRemoved;

	// Token: 0x14000058 RID: 88
	// (add) Token: 0x06001A3E RID: 6718 RVA: 0x000A71C0 File Offset: 0x000A53C0
	// (remove) Token: 0x06001A3F RID: 6719 RVA: 0x000A71F4 File Offset: 0x000A53F4
	public static event Action Cleared;

	// Token: 0x06001A40 RID: 6720 RVA: 0x000A7227 File Offset: 0x000A5427
	public static void AddLoot(ComLoot loot)
	{
		LootBags.Bags.Add(loot.ID, loot);
		Action<int> bagAdded = LootBags.BagAdded;
		if (bagAdded == null)
		{
			return;
		}
		bagAdded(loot.ID);
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x000A7250 File Offset: 0x000A5450
	public static void RemoveItem(int lootBagID, int lootItemID, int itemID)
	{
		if (LootBags.Bags.ContainsKey(lootBagID))
		{
			LootBags.Bags[lootBagID].Items.RemoveAll((LootItem p) => p.LootItemID == lootItemID);
			Action<int, int> lootItemRemoved = LootBags.LootItemRemoved;
			if (lootItemRemoved != null)
			{
				lootItemRemoved(lootBagID, lootItemID);
			}
			Session.MyPlayerData.AutoEquipPotion(lootBagID, itemID);
			if (LootBags.Bags[lootBagID].Items.Count == 0)
			{
				LootBags.RemoveLoot(lootBagID);
			}
		}
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x000A72D9 File Offset: 0x000A54D9
	public static void RemoveLoot(int lootID)
	{
		if (LootBags.Bags.ContainsKey(lootID))
		{
			LootBags.Bags.Remove(lootID);
			Action<int> bagRemoved = LootBags.BagRemoved;
			if (bagRemoved == null)
			{
				return;
			}
			bagRemoved(lootID);
		}
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x000A7304 File Offset: 0x000A5504
	public static void Clear()
	{
		LootBags.Bags.Clear();
		Action cleared = LootBags.Cleared;
		if (cleared == null)
		{
			return;
		}
		cleared();
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x000A731F File Offset: 0x000A551F
	public static int Count()
	{
		return LootBags.Bags.Count;
	}

	// Token: 0x040013C1 RID: 5057
	public static Dictionary<int, ComLoot> Bags = new Dictionary<int, ComLoot>();
}
