using System;
using System.Collections.Generic;

// Token: 0x02000409 RID: 1033
public class ResponseGetEngineRequests : Response
{
	// Token: 0x06002073 RID: 8307 RVA: 0x000C8CF0 File Offset: 0x000C6EF0
	public ResponseGetEngineRequests()
	{
		this.type = 46;
		this.cmd = 92;
	}

	// Token: 0x04001AC9 RID: 6857
	public bool Ok;

	// Token: 0x04001ACA RID: 6858
	public string Message;

	// Token: 0x04001ACB RID: 6859
	public int Total;

	// Token: 0x04001ACC RID: 6860
	public int Page;

	// Token: 0x04001ACD RID: 6861
	public int PageSize;

	// Token: 0x04001ACE RID: 6862
	public List<ComEngineRequest> Requests = new List<ComEngineRequest>();
}
