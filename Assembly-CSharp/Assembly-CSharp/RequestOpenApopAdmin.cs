using System;
using System.Collections.Generic;

// Token: 0x0200046A RID: 1130
public class RequestOpenApopAdmin : Request
{
	// Token: 0x060020F6 RID: 8438 RVA: 0x000C9C3B File Offset: 0x000C7E3B
	public RequestOpenApopAdmin(List<int> Apops)
	{
		this.type = 46;
		this.cmd = 22;
		this.Apops = new List<int>(Apops);
	}

	// Token: 0x04001BB5 RID: 7093
	public List<int> Apops;
}
