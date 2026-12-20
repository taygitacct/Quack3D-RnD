using System;
using System.Collections.Generic;

// Token: 0x020004AB RID: 1195
public class ResponseAggroDebug : Response
{
	// Token: 0x06002141 RID: 8513 RVA: 0x000CA5E8 File Offset: 0x000C87E8
	public ResponseAggroDebug()
	{
		this.type = 46;
		this.cmd = 64;
	}

	// Token: 0x04001CE5 RID: 7397
	public List<ComAggroDebugNpc> Npcs = new List<ComAggroDebugNpc>();
}
