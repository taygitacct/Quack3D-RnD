using System;
using System.Collections.Generic;

// Token: 0x02000534 RID: 1332
public class ResponseOpenLootBox : Response
{
	// Token: 0x060021F4 RID: 8692 RVA: 0x000CB989 File Offset: 0x000C9B89
	public ResponseOpenLootBox()
	{
		this.type = 10;
		this.cmd = 9;
	}

	// Token: 0x060021F5 RID: 8693 RVA: 0x000CB9A1 File Offset: 0x000C9BA1
	public ResponseOpenLootBox(List<LootBoxRewardItem> items, int mc, int mctotal)
	{
		this.type = 10;
		this.cmd = 9;
		this.Items = items;
		this.MC = mc;
		this.MCTotal = mctotal;
	}

	// Token: 0x04001EFE RID: 7934
	public List<LootBoxRewardItem> Items;

	// Token: 0x04001EFF RID: 7935
	public int MC;

	// Token: 0x04001F00 RID: 7936
	public int MCTotal;
}
