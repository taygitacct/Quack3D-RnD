using System;

// Token: 0x02000472 RID: 1138
public class RequestPartyPromote : Request
{
	// Token: 0x06002100 RID: 8448 RVA: 0x000C9D4F File Offset: 0x000C7F4F
	public RequestPartyPromote()
	{
		this.type = 31;
		this.cmd = 4;
	}

	// Token: 0x04001BBD RID: 7101
	public int CharID;
}
