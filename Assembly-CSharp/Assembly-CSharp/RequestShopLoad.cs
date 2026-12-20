using System;

// Token: 0x02000493 RID: 1171
public class RequestShopLoad : Request
{
	// Token: 0x06002122 RID: 8482 RVA: 0x000CA14A File Offset: 0x000C834A
	public RequestShopLoad()
	{
		this.type = 11;
		this.cmd = 3;
	}

	// Token: 0x06002123 RID: 8483 RVA: 0x000CA161 File Offset: 0x000C8361
	public RequestShopLoad(int shopID, ShopType shopType)
	{
		this.type = 11;
		this.cmd = 3;
		this.ShopID = shopID;
		this.ShopType = shopType;
	}

	// Token: 0x04001C9F RID: 7327
	public int ShopID;

	// Token: 0x04001CA0 RID: 7328
	public ShopType ShopType;
}
