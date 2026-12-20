using System;

// Token: 0x02000535 RID: 1333
public class ResponsePartyDisconnect : Response
{
	// Token: 0x060021F6 RID: 8694 RVA: 0x000CB9CE File Offset: 0x000C9BCE
	public ResponsePartyDisconnect(int playerID)
	{
		this.type = 31;
		this.cmd = 12;
		this.playerID = playerID;
	}

	// Token: 0x04001F01 RID: 7937
	public int playerID;
}
