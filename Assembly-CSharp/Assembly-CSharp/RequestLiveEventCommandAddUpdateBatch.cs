using System;
using System.Collections.Generic;

// Token: 0x02000396 RID: 918
public class RequestLiveEventCommandAddUpdateBatch : Request
{
	// Token: 0x06001EB8 RID: 7864 RVA: 0x000BD6BB File Offset: 0x000BB8BB
	public RequestLiveEventCommandAddUpdateBatch(List<RequestLiveEventCommandAddUpdate> commands)
	{
		this.type = 54;
		this.cmd = 5;
		this.Commands = commands;
	}

	// Token: 0x040017F1 RID: 6129
	public List<RequestLiveEventCommandAddUpdate> Commands;
}
