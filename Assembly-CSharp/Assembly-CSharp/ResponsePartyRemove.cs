using System;
using System.Collections.Generic;

// Token: 0x0200053B RID: 1339
public class ResponsePartyRemove : Response
{
	// Token: 0x060021FE RID: 8702 RVA: 0x000CBA6A File Offset: 0x000C9C6A
	public ResponsePartyRemove()
	{
		this.type = 31;
		this.cmd = 3;
	}

	// Token: 0x04001F0C RID: 7948
	public Dictionary<int, string> PlayerData;
}
