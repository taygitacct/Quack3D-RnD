using System;

// Token: 0x02000444 RID: 1092
public class RequestGuildInfo : Request
{
	// Token: 0x060020C1 RID: 8385 RVA: 0x000C965F File Offset: 0x000C785F
	public RequestGuildInfo(int GuildID)
	{
		this.GuildID = GuildID;
		this.type = 40;
		this.cmd = 2;
	}

	// Token: 0x04001B74 RID: 7028
	public int GuildID;
}
