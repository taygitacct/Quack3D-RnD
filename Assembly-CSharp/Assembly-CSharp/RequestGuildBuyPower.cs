using System;

// Token: 0x02000443 RID: 1091
public class RequestGuildBuyPower : Request
{
	// Token: 0x060020C0 RID: 8384 RVA: 0x000C9647 File Offset: 0x000C7847
	public RequestGuildBuyPower()
	{
		this.type = 40;
		this.cmd = 12;
	}

	// Token: 0x04001B72 RID: 7026
	public int GuildID;

	// Token: 0x04001B73 RID: 7027
	public int ItemID;
}
