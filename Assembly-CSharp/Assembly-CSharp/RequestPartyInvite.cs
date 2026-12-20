using System;

// Token: 0x02000470 RID: 1136
public class RequestPartyInvite : Request
{
	// Token: 0x060020FE RID: 8446 RVA: 0x000C9D1A File Offset: 0x000C7F1A
	public RequestPartyInvite()
	{
		this.type = 31;
		this.cmd = 1;
	}

	// Token: 0x04001BB9 RID: 7097
	public int FromID;

	// Token: 0x04001BBA RID: 7098
	public string To;
}
