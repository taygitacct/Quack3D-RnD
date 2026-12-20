using System;

// Token: 0x0200041B RID: 1051
public class RequestChannelJoin : Request
{
	// Token: 0x0600208D RID: 8333 RVA: 0x000C9006 File Offset: 0x000C7206
	public RequestChannelJoin()
	{
		this.type = 6;
		this.cmd = 1;
	}

	// Token: 0x04001AF3 RID: 6899
	public int channelID;
}
