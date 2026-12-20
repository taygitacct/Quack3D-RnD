using System;

// Token: 0x02000435 RID: 1077
public class RequestEntityPortraitUpdate : Request
{
	// Token: 0x060020AE RID: 8366 RVA: 0x000C9455 File Offset: 0x000C7655
	public RequestEntityPortraitUpdate()
	{
		this.type = 17;
		this.cmd = 16;
	}

	// Token: 0x060020AF RID: 8367 RVA: 0x000C946D File Offset: 0x000C766D
	public RequestEntityPortraitUpdate(int portrait)
	{
		this.type = 17;
		this.cmd = 16;
		this.Portrait = portrait;
	}

	// Token: 0x04001B59 RID: 7001
	public int Portrait;
}
