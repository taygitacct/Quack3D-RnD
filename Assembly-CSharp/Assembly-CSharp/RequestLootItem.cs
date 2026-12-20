using System;

// Token: 0x02000453 RID: 1107
public class RequestLootItem : Request
{
	// Token: 0x060020D3 RID: 8403 RVA: 0x000C9875 File Offset: 0x000C7A75
	public RequestLootItem(int lootBagID, int lootItemID)
	{
		this.type = 16;
		this.cmd = 3;
		this.LootBagID = lootBagID;
		this.LootItemID = lootItemID;
	}

	// Token: 0x04001B8D RID: 7053
	public int LootBagID;

	// Token: 0x04001B8E RID: 7054
	public int LootItemID;
}
