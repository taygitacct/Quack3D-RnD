using System;

// Token: 0x02000452 RID: 1106
public class RequestLootBag : Request
{
	// Token: 0x060020D2 RID: 8402 RVA: 0x000C9857 File Offset: 0x000C7A57
	public RequestLootBag(int lootBagID)
	{
		this.type = 16;
		this.cmd = 4;
		this.LootBagID = lootBagID;
	}

	// Token: 0x04001B8C RID: 7052
	public int LootBagID;
}
