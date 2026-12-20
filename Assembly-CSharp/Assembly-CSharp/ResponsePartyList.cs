using System;
using System.Collections.Generic;

// Token: 0x02000538 RID: 1336
public class ResponsePartyList : Response
{
	// Token: 0x060021FB RID: 8699 RVA: 0x000CBA1C File Offset: 0x000C9C1C
	public ResponsePartyList()
	{
		this.type = 31;
		this.cmd = 5;
	}

	// Token: 0x04001F07 RID: 7943
	public Dictionary<int, PlayerPartyData> Data;

	// Token: 0x04001F08 RID: 7944
	public int LeaderID;

	// Token: 0x04001F09 RID: 7945
	public bool IsPrivate;
}
