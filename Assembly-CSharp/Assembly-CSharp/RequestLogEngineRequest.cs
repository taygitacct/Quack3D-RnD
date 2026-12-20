using System;

// Token: 0x02000406 RID: 1030
public class RequestLogEngineRequest : Request
{
	// Token: 0x06002070 RID: 8304 RVA: 0x000C8C81 File Offset: 0x000C6E81
	public RequestLogEngineRequest(ComEngineRequest Req)
	{
		this.type = 46;
		this.cmd = 89;
		this.Req = Req;
	}

	// Token: 0x04001AC1 RID: 6849
	public ComEngineRequest Req;
}
