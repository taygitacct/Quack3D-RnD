using System;
using System.Collections.Generic;

// Token: 0x020003FC RID: 1020
public class ResponseGetItemVisuals : Response
{
	// Token: 0x06002066 RID: 8294 RVA: 0x000C8B8A File Offset: 0x000C6D8A
	public ResponseGetItemVisuals()
	{
		this.type = 46;
		this.cmd = 68;
	}

	// Token: 0x04001A97 RID: 6807
	public List<Item> Items = new List<Item>();

	// Token: 0x04001A98 RID: 6808
	public string Message;

	// Token: 0x04001A99 RID: 6809
	public bool Random;

	// Token: 0x04001A9A RID: 6810
	public bool ByIds;
}
