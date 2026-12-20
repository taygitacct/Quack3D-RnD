using System;

// Token: 0x02000466 RID: 1126
public class RequestMergeSpeedup : Request
{
	// Token: 0x060020F0 RID: 8432 RVA: 0x000C9BA4 File Offset: 0x000C7DA4
	public RequestMergeSpeedup()
	{
		this.type = 28;
		this.cmd = 5;
	}

	// Token: 0x04001BAB RID: 7083
	public int MergeID;
}
