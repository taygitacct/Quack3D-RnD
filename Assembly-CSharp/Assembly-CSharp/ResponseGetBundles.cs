using System;
using System.Collections.Generic;

// Token: 0x02000404 RID: 1028
public class ResponseGetBundles : Response
{
	// Token: 0x0600206E RID: 8302 RVA: 0x000C8C40 File Offset: 0x000C6E40
	public ResponseGetBundles()
	{
		this.type = 46;
		this.cmd = 76;
	}

	// Token: 0x04001AB0 RID: 6832
	public string Search;

	// Token: 0x04001AB1 RID: 6833
	public List<ComBundleSummary> Bundles = new List<ComBundleSummary>();

	// Token: 0x04001AB2 RID: 6834
	public string Message;
}
