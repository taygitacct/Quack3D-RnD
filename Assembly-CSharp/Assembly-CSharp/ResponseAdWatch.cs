using System;

// Token: 0x020004A5 RID: 1189
public class ResponseAdWatch : Response
{
	// Token: 0x06002139 RID: 8505 RVA: 0x000CA4B8 File Offset: 0x000C86B8
	public ResponseAdWatch()
	{
		this.type = 35;
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x000CA4C8 File Offset: 0x000C86C8
	public ResponseAdWatch(bool success)
	{
		this.type = 35;
		this.Success = success;
	}

	// Token: 0x04001CD4 RID: 7380
	public bool Success;
}
