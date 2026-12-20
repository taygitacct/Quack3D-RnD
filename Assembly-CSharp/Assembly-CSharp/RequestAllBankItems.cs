using System;
using System.Collections.Generic;

// Token: 0x02000412 RID: 1042
public class RequestAllBankItems : Request
{
	// Token: 0x06002081 RID: 8321 RVA: 0x000C8EA4 File Offset: 0x000C70A4
	public RequestAllBankItems(List<int> requestedids)
	{
		this.type = 32;
		this.cmd = 4;
		this.requestedIDs = requestedids;
	}

	// Token: 0x04001AE8 RID: 6888
	public List<int> requestedIDs;
}
