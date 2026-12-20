using System;
using System.Collections.Generic;

// Token: 0x02000407 RID: 1031
public class ResponseLogEngineRequest : Response
{
	// Token: 0x06002071 RID: 8305 RVA: 0x000C8CA0 File Offset: 0x000C6EA0
	public ResponseLogEngineRequest()
	{
		this.type = 46;
		this.cmd = 90;
	}

	// Token: 0x04001AC2 RID: 6850
	public bool Ok;

	// Token: 0x04001AC3 RID: 6851
	public string Message;

	// Token: 0x04001AC4 RID: 6852
	public string Id;

	// Token: 0x04001AC5 RID: 6853
	public List<ComEngineRequest> Similar = new List<ComEngineRequest>();
}
