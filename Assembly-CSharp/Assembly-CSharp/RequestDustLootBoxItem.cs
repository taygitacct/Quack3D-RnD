using System;

// Token: 0x0200042E RID: 1070
public class RequestDustLootBoxItem : Request
{
	// Token: 0x060020A3 RID: 8355 RVA: 0x000C9345 File Offset: 0x000C7545
	public RequestDustLootBoxItem()
	{
		this.type = 10;
		this.cmd = 11;
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x000C935D File Offset: 0x000C755D
	public RequestDustLootBoxItem(long charItemID)
	{
		this.type = 10;
		this.cmd = 11;
		this.CharItemID = charItemID;
	}

	// Token: 0x04001B37 RID: 6967
	public long CharItemID;
}
