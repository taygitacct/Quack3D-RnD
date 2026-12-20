using System;

// Token: 0x02000419 RID: 1049
public class RequestBuyCollection : Request
{
	// Token: 0x0600208B RID: 8331 RVA: 0x000C8FC2 File Offset: 0x000C71C2
	public RequestBuyCollection(int shopID)
	{
		this.type = 11;
		this.cmd = 4;
		this.ShopID = shopID;
	}

	// Token: 0x04001AF0 RID: 6896
	public int ShopID;
}
