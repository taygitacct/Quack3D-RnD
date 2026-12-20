using System;

// Token: 0x02000499 RID: 1177
public class RequestUpdateGuildTax : Request
{
	// Token: 0x0600212A RID: 8490 RVA: 0x000CA24A File Offset: 0x000C844A
	public RequestUpdateGuildTax(int newTax, int guildID)
	{
		this.type = 40;
		this.cmd = 14;
		this.newTax = newTax;
		this.guildID = guildID;
	}

	// Token: 0x04001CB0 RID: 7344
	public int newTax;

	// Token: 0x04001CB1 RID: 7345
	public int guildID;
}
