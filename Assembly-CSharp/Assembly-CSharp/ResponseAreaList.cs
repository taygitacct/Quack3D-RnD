using System;
using System.Collections.Generic;

// Token: 0x020004AF RID: 1199
public class ResponseAreaList : Response
{
	// Token: 0x06002145 RID: 8517 RVA: 0x000CA63A File Offset: 0x000C883A
	public ResponseAreaList()
	{
		this.type = 7;
		this.cmd = 3;
	}

	// Token: 0x04001CEB RID: 7403
	public List<AreaData> areas;

	// Token: 0x04001CEC RID: 7404
	public List<RegionData> regions;
}
