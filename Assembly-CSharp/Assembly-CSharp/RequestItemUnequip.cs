using System;

// Token: 0x0200044D RID: 1101
public class RequestItemUnequip : Request
{
	// Token: 0x060020CC RID: 8396 RVA: 0x000C97AE File Offset: 0x000C79AE
	public RequestItemUnequip()
	{
		this.type = 10;
		this.cmd = 2;
	}

	// Token: 0x04001B85 RID: 7045
	public long CharItemID;
}
