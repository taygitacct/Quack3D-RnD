using System;

// Token: 0x02000464 RID: 1124
public class RequestMergeClaim : Request
{
	// Token: 0x060020EE RID: 8430 RVA: 0x000C9B76 File Offset: 0x000C7D76
	public RequestMergeClaim()
	{
		this.type = 28;
		this.cmd = 3;
	}

	// Token: 0x04001BA9 RID: 7081
	public int MergeID;
}
