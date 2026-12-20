using System;

// Token: 0x02000502 RID: 1282
public class ResponseItemRemove : Response
{
	// Token: 0x060021B6 RID: 8630 RVA: 0x000CB2C7 File Offset: 0x000C94C7
	public ResponseItemRemove()
	{
		this.type = 10;
		this.cmd = 4;
	}

	// Token: 0x060021B7 RID: 8631 RVA: 0x000CB2DE File Offset: 0x000C94DE
	public ResponseItemRemove(long charItemID, int bankID)
	{
		this.type = 10;
		this.cmd = 4;
		this.CharItemID = charItemID;
		this.BankID = bankID;
	}

	// Token: 0x04001E3B RID: 7739
	public long CharItemID;

	// Token: 0x04001E3C RID: 7740
	public int BankID;
}
