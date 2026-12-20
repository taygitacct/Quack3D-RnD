using System;

// Token: 0x02000473 RID: 1139
public class RequestPartyRemove : Request
{
	// Token: 0x06002101 RID: 8449 RVA: 0x000C9D66 File Offset: 0x000C7F66
	public RequestPartyRemove()
	{
		this.type = 31;
		this.cmd = 3;
	}

	// Token: 0x04001BBE RID: 7102
	public int CharID;
}
