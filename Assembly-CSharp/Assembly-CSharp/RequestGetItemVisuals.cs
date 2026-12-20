using System;
using System.Collections.Generic;

// Token: 0x020003FB RID: 1019
public class RequestGetItemVisuals : Request
{
	// Token: 0x06002065 RID: 8293 RVA: 0x000C8B6B File Offset: 0x000C6D6B
	public RequestGetItemVisuals()
	{
		this.type = 46;
		this.cmd = 67;
	}

	// Token: 0x04001A8F RID: 6799
	public string Search;

	// Token: 0x04001A90 RID: 6800
	public int Slot = -1;

	// Token: 0x04001A91 RID: 6801
	public bool Random;

	// Token: 0x04001A92 RID: 6802
	public List<int> Slots;

	// Token: 0x04001A93 RID: 6803
	public bool MountableOnly;

	// Token: 0x04001A94 RID: 6804
	public bool IncludeTravel;

	// Token: 0x04001A95 RID: 6805
	public List<int> Ids;

	// Token: 0x04001A96 RID: 6806
	public bool IncludeHouse;
}
