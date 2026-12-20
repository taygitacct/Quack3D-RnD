using System;

// Token: 0x02000254 RID: 596
internal class ResponseExtract : Response
{
	// Token: 0x06001004 RID: 4100 RVA: 0x0005DC7D File Offset: 0x0005BE7D
	public ResponseExtract(InventoryItem charItem)
	{
		this.cItem = charItem;
		this.type = 10;
		this.cmd = 17;
	}

	// Token: 0x04000BD0 RID: 3024
	public InventoryItem cItem;
}
