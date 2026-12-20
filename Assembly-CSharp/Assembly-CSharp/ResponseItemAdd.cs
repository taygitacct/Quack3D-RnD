using System;

// Token: 0x020004FC RID: 1276
public class ResponseItemAdd : Response
{
	// Token: 0x060021AD RID: 8621 RVA: 0x000CB1F0 File Offset: 0x000C93F0
	public ResponseItemAdd()
	{
		this.type = 10;
		this.cmd = 5;
	}

	// Token: 0x060021AE RID: 8622 RVA: 0x000CB207 File Offset: 0x000C9407
	public ResponseItemAdd(InventoryItem item)
	{
		this.type = 10;
		this.cmd = 5;
		this.Item = item;
	}

	// Token: 0x04001E2D RID: 7725
	public InventoryItem Item;
}
