using System;

// Token: 0x02000461 RID: 1121
public class RequestMapAssets : Request
{
	// Token: 0x060020EB RID: 8427 RVA: 0x000C9B29 File Offset: 0x000C7D29
	public RequestMapAssets(int assetBundleID)
	{
		this.type = 46;
		this.cmd = 33;
		this.assetBundleID = assetBundleID;
	}

	// Token: 0x04001BA4 RID: 7076
	public int assetBundleID;
}
