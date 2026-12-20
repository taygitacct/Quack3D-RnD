using System;

// Token: 0x0200044B RID: 1099
public class RequestItemRemove : Request
{
	// Token: 0x060020C8 RID: 8392 RVA: 0x000C972F File Offset: 0x000C792F
	public RequestItemRemove()
	{
		this.type = 10;
		this.cmd = 4;
	}

	// Token: 0x060020C9 RID: 8393 RVA: 0x000C9746 File Offset: 0x000C7946
	public RequestItemRemove(long charItemID, int bankID)
	{
		this.type = 10;
		this.cmd = 4;
		this.CharItemID = charItemID;
		this.BankID = bankID;
	}

	// Token: 0x04001B80 RID: 7040
	public long CharItemID;

	// Token: 0x04001B81 RID: 7041
	public int BankID;
}
