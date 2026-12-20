using System;

// Token: 0x0200045D RID: 1117
public class RequestMailDelete : Request
{
	// Token: 0x060020E6 RID: 8422 RVA: 0x000C9AAF File Offset: 0x000C7CAF
	public RequestMailDelete()
	{
		this.type = 51;
		this.cmd = 4;
	}

	// Token: 0x04001B9E RID: 7070
	public int MailID;
}
