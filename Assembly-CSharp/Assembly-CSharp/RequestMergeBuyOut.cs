using System;

// Token: 0x02000463 RID: 1123
public class RequestMergeBuyOut : Request
{
	// Token: 0x060020ED RID: 8429 RVA: 0x000C9B5F File Offset: 0x000C7D5F
	public RequestMergeBuyOut()
	{
		this.type = 28;
		this.cmd = 4;
	}

	// Token: 0x04001BA7 RID: 7079
	public int ShopID;

	// Token: 0x04001BA8 RID: 7080
	public int MergeID;
}
