using System;

// Token: 0x02000471 RID: 1137
public class RequestPartyJoin : Request
{
	// Token: 0x060020FF RID: 8447 RVA: 0x000C9D31 File Offset: 0x000C7F31
	public RequestPartyJoin()
	{
		this.type = 31;
		this.cmd = 2;
	}

	// Token: 0x04001BBB RID: 7099
	public int LeaderID;

	// Token: 0x04001BBC RID: 7100
	public bool Accept = true;
}
