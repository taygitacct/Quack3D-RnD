using System;

// Token: 0x0200046F RID: 1135
public class RequestPartyGoto : Request
{
	// Token: 0x060020FC RID: 8444 RVA: 0x000C9CE5 File Offset: 0x000C7EE5
	public RequestPartyGoto()
	{
		this.type = 31;
		this.cmd = 7;
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x000C9CFC File Offset: 0x000C7EFC
	public RequestPartyGoto(int charID)
	{
		this.type = 31;
		this.cmd = 7;
		this.CharID = charID;
	}

	// Token: 0x04001BB8 RID: 7096
	public int CharID;
}
