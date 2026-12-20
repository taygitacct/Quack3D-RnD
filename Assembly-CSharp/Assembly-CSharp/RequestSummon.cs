using System;

// Token: 0x02000494 RID: 1172
public class RequestSummon : Request
{
	// Token: 0x06002124 RID: 8484 RVA: 0x000CA186 File Offset: 0x000C8386
	public RequestSummon()
	{
		this.type = 29;
		this.cmd = 5;
	}

	// Token: 0x04001CA1 RID: 7329
	public int CharID;

	// Token: 0x04001CA2 RID: 7330
	public int TargetCharID;

	// Token: 0x04001CA3 RID: 7331
	public string From;
}
