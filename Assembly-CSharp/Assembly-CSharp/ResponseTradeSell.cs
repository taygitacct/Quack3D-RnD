using System;

// Token: 0x0200056E RID: 1390
public class ResponseTradeSell : Response
{
	// Token: 0x06002240 RID: 8768 RVA: 0x000CC01F File Offset: 0x000CA21F
	public ResponseTradeSell()
	{
		this.type = 11;
		this.cmd = 2;
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x000CC03D File Offset: 0x000CA23D
	public ResponseTradeSell(long charItemID, int amount, short quantity)
	{
		this.type = 11;
		this.cmd = 2;
		this.CharItemID = charItemID;
		this.Amount = amount;
		this.Quantity = quantity;
	}

	// Token: 0x04001F8C RID: 8076
	public long CharItemID;

	// Token: 0x04001F8D RID: 8077
	public int Amount;

	// Token: 0x04001F8E RID: 8078
	public short Quantity = 1;
}
