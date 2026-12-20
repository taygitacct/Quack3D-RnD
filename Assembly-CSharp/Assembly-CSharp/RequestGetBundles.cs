using System;

// Token: 0x02000402 RID: 1026
public class RequestGetBundles : Request
{
	// Token: 0x0600206C RID: 8300 RVA: 0x000C8C20 File Offset: 0x000C6E20
	public RequestGetBundles()
	{
		this.type = 46;
		this.cmd = 75;
	}

	// Token: 0x04001AAD RID: 6829
	public string Search;
}
