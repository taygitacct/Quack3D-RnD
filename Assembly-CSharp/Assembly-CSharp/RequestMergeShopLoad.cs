using System;

// Token: 0x02000465 RID: 1125
public class RequestMergeShopLoad : Request
{
	// Token: 0x060020EF RID: 8431 RVA: 0x000C9B8D File Offset: 0x000C7D8D
	public RequestMergeShopLoad()
	{
		this.type = 28;
		this.cmd = 2;
	}

	// Token: 0x04001BAA RID: 7082
	public int MergeShopID;
}
