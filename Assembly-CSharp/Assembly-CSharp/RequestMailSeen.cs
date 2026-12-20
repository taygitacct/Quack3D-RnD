using System;

// Token: 0x0200045E RID: 1118
public class RequestMailSeen : Request
{
	// Token: 0x060020E7 RID: 8423 RVA: 0x000C9AC6 File Offset: 0x000C7CC6
	public RequestMailSeen()
	{
		this.type = 51;
		this.cmd = 7;
	}

	// Token: 0x04001B9F RID: 7071
	public int MailID;
}
