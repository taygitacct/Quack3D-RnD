using System;

// Token: 0x02000442 RID: 1090
public class RequestGoto : Request
{
	// Token: 0x060020BE RID: 8382 RVA: 0x000C960B File Offset: 0x000C780B
	public RequestGoto()
	{
		this.type = 29;
		this.cmd = 6;
	}

	// Token: 0x060020BF RID: 8383 RVA: 0x000C9622 File Offset: 0x000C7822
	public RequestGoto(int charID, string code)
	{
		this.type = 29;
		this.cmd = 6;
		this.charID = charID;
		this.link = code;
	}

	// Token: 0x04001B70 RID: 7024
	public int charID;

	// Token: 0x04001B71 RID: 7025
	public string link;
}
