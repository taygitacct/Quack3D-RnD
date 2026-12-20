using System;

// Token: 0x0200044C RID: 1100
public class RequestItemTransfer : Request
{
	// Token: 0x060020CA RID: 8394 RVA: 0x000C976B File Offset: 0x000C796B
	public RequestItemTransfer()
	{
		this.type = 32;
		this.cmd = 2;
	}

	// Token: 0x060020CB RID: 8395 RVA: 0x000C9782 File Offset: 0x000C7982
	public RequestItemTransfer(long id, int from, int to)
	{
		this.type = 32;
		this.cmd = 2;
		this.CharItemID = id;
		this.FromBankID = from;
		this.ToBankID = to;
	}

	// Token: 0x04001B82 RID: 7042
	public long CharItemID;

	// Token: 0x04001B83 RID: 7043
	public int FromBankID;

	// Token: 0x04001B84 RID: 7044
	public int ToBankID;
}
