using System;

// Token: 0x02000505 RID: 1285
public class ResponseItemUpdate : Response
{
	// Token: 0x060021BA RID: 8634 RVA: 0x000CB313 File Offset: 0x000C9513
	public ResponseItemUpdate()
	{
		this.type = 10;
		this.cmd = 3;
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x000CB32A File Offset: 0x000C952A
	public ResponseItemUpdate(long charItemID, int quantity, int bankID)
	{
		this.type = 10;
		this.cmd = 3;
		this.CharItemID = charItemID;
		this.Quantity = quantity;
		this.BankID = bankID;
	}

	// Token: 0x04001E46 RID: 7750
	public long CharItemID;

	// Token: 0x04001E47 RID: 7751
	public int Quantity;

	// Token: 0x04001E48 RID: 7752
	public int BankID;
}
