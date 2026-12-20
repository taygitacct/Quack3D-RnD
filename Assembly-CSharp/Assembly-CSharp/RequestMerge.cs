using System;

// Token: 0x02000462 RID: 1122
public class RequestMerge : Request
{
	// Token: 0x060020EC RID: 8428 RVA: 0x000C9B48 File Offset: 0x000C7D48
	public RequestMerge()
	{
		this.type = 28;
		this.cmd = 1;
	}

	// Token: 0x04001BA5 RID: 7077
	public int ShopID;

	// Token: 0x04001BA6 RID: 7078
	public int MergeID;
}
