using System;

// Token: 0x02000498 RID: 1176
public class RequestTradeSell : Request
{
	// Token: 0x06002129 RID: 8489 RVA: 0x000CA22C File Offset: 0x000C842C
	public RequestTradeSell()
	{
		this.type = 11;
		this.cmd = 2;
	}

	// Token: 0x04001CAE RID: 7342
	public long CharItemID;

	// Token: 0x04001CAF RID: 7343
	public int Qty = 1;
}
