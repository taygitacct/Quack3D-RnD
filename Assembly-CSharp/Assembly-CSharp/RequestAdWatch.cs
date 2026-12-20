using System;

// Token: 0x0200040D RID: 1037
public class RequestAdWatch : Request
{
	// Token: 0x0600207A RID: 8314 RVA: 0x000C8D65 File Offset: 0x000C6F65
	public RequestAdWatch()
	{
		this.type = 35;
	}

	// Token: 0x0600207B RID: 8315 RVA: 0x000C8D75 File Offset: 0x000C6F75
	public RequestAdWatch(string adToken)
	{
		this.type = 35;
		this.AdToken = adToken;
	}

	// Token: 0x04001AD4 RID: 6868
	public string AdToken;
}
