using System;

// Token: 0x0200053A RID: 1338
public class ResponsePartyReconnect : Response
{
	// Token: 0x060021FD RID: 8701 RVA: 0x000CBA4B File Offset: 0x000C9C4B
	public ResponsePartyReconnect(int playerID)
	{
		this.type = 31;
		this.cmd = 13;
		this.playerID = playerID;
	}

	// Token: 0x04001F0B RID: 7947
	public int playerID;
}
