using System;
using System.Collections.Generic;

// Token: 0x020003FF RID: 1023
public class ResponseGetNpcTemplates : Response
{
	// Token: 0x06002069 RID: 8297 RVA: 0x000C8BCD File Offset: 0x000C6DCD
	public ResponseGetNpcTemplates()
	{
		this.type = 46;
		this.cmd = 70;
	}

	// Token: 0x04001AA2 RID: 6818
	public List<ComNpcTemplateSummary> Templates = new List<ComNpcTemplateSummary>();

	// Token: 0x04001AA3 RID: 6819
	public string Message;
}
