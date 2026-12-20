using System;
using System.Collections.Generic;

// Token: 0x020004FF RID: 1279
public class ResponseItemLoad : Response
{
	// Token: 0x060021B1 RID: 8625 RVA: 0x000CB235 File Offset: 0x000C9435
	public ResponseItemLoad()
	{
		this.type = 10;
		this.cmd = 7;
	}

	// Token: 0x060021B2 RID: 8626 RVA: 0x000CB24C File Offset: 0x000C944C
	public ResponseItemLoad(List<Item> items)
	{
		this.type = 10;
		this.cmd = 7;
		this.Items = items;
	}

	// Token: 0x04001E34 RID: 7732
	public List<Item> Items;
}
