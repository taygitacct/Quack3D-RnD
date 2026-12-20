using System;

// Token: 0x0200044E RID: 1102
public class RequestItemUse : Request
{
	// Token: 0x060020CD RID: 8397 RVA: 0x000C97C5 File Offset: 0x000C79C5
	public RequestItemUse()
	{
		this.type = 10;
		this.cmd = 6;
	}

	// Token: 0x060020CE RID: 8398 RVA: 0x000C97DC File Offset: 0x000C79DC
	public RequestItemUse(long charItemID)
	{
		this.type = 10;
		this.cmd = 6;
		this.CharItemID = charItemID;
	}

	// Token: 0x04001B86 RID: 7046
	public long CharItemID;
}
