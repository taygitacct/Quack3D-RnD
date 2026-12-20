using System;

// Token: 0x02000497 RID: 1175
public class RequestTradeBuy : Request
{
	// Token: 0x06002128 RID: 8488 RVA: 0x000CA20E File Offset: 0x000C840E
	public RequestTradeBuy()
	{
		this.type = 11;
		this.cmd = 1;
	}

	// Token: 0x04001CAA RID: 7338
	public int ShopID;

	// Token: 0x04001CAB RID: 7339
	public ShopType ShopType;

	// Token: 0x04001CAC RID: 7340
	public int ShopItemID;

	// Token: 0x04001CAD RID: 7341
	public int Qty = 1;
}
