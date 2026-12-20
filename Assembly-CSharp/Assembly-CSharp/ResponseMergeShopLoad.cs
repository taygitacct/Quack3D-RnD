using System;

// Token: 0x02000525 RID: 1317
public class ResponseMergeShopLoad : Response
{
	// Token: 0x060021E4 RID: 8676 RVA: 0x000CB876 File Offset: 0x000C9A76
	public ResponseMergeShopLoad()
	{
		this.type = 28;
		this.cmd = 2;
	}

	// Token: 0x060021E5 RID: 8677 RVA: 0x000CB88D File Offset: 0x000C9A8D
	public ResponseMergeShopLoad(MergeShop shop, string message)
	{
		this.type = 28;
		this.cmd = 2;
		this.mergeShop = shop;
		this.Message = message;
	}

	// Token: 0x04001ED4 RID: 7892
	public MergeShop mergeShop;

	// Token: 0x04001ED5 RID: 7893
	public string Message;
}
