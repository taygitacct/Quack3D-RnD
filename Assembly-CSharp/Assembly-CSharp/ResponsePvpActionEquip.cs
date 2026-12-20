using System;
using System.Collections.Generic;

// Token: 0x02000551 RID: 1361
public class ResponsePvpActionEquip : Response
{
	// Token: 0x0600221D RID: 8733 RVA: 0x000CBD47 File Offset: 0x000C9F47
	public ResponsePvpActionEquip()
	{
		this.type = 17;
		this.cmd = 31;
	}

	// Token: 0x0600221E RID: 8734 RVA: 0x000CBD5F File Offset: 0x000C9F5F
	public ResponsePvpActionEquip(Dictionary<int, int> pvpActionIDs)
	{
		this.type = 17;
		this.cmd = 31;
		this.PvpActionIDs = pvpActionIDs;
	}

	// Token: 0x04001F3D RID: 7997
	public Dictionary<int, int> PvpActionIDs;
}
