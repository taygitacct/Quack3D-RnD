using System;

// Token: 0x02000251 RID: 593
internal class RequestItemModifierReroll : Request
{
	// Token: 0x06000FFE RID: 4094 RVA: 0x0005DBDD File Offset: 0x0005BDDD
	public RequestItemModifierReroll()
	{
		this.type = 10;
		this.cmd = 19;
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x0005DBF5 File Offset: 0x0005BDF5
	public RequestItemModifierReroll(long charItemID)
	{
		this.type = 10;
		this.cmd = 19;
		this.CharItemID = charItemID;
	}

	// Token: 0x04000BCC RID: 3020
	public long CharItemID;
}
