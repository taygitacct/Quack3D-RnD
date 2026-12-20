using System;
using System.Collections.Generic;

// Token: 0x020004A9 RID: 1193
public class ResponseCommandDialog : Response
{
	// Token: 0x0600213E RID: 8510 RVA: 0x000CA595 File Offset: 0x000C8795
	public ResponseCommandDialog()
	{
		this.type = 34;
		this.cmd = 2;
	}

	// Token: 0x04001CE2 RID: 7394
	public List<string> args;
}
