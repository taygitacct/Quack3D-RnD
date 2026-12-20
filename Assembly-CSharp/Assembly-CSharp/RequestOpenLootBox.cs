using System;

// Token: 0x0200046D RID: 1133
public class RequestOpenLootBox : Request
{
	// Token: 0x060020F9 RID: 8441 RVA: 0x000C9C96 File Offset: 0x000C7E96
	public RequestOpenLootBox()
	{
		this.type = 10;
		this.cmd = 9;
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x000C9CAE File Offset: 0x000C7EAE
	public RequestOpenLootBox(int itemID)
	{
		this.type = 10;
		this.cmd = 9;
		this.ItemID = itemID;
	}

	// Token: 0x04001BB7 RID: 7095
	public int ItemID;
}
