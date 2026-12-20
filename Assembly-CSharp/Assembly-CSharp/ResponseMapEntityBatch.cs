using System;
using System.Collections.Generic;

// Token: 0x020003FA RID: 1018
public class ResponseMapEntityBatch : Response
{
	// Token: 0x06002064 RID: 8292 RVA: 0x000C8B32 File Offset: 0x000C6D32
	public ResponseMapEntityBatch()
	{
		this.type = 46;
		this.cmd = 105;
	}

	// Token: 0x04001A8C RID: 6796
	public List<ComMapEntityAdded> Added = new List<ComMapEntityAdded>();

	// Token: 0x04001A8D RID: 6797
	public List<ComMapEntity> Updated = new List<ComMapEntity>();

	// Token: 0x04001A8E RID: 6798
	public List<int> Deleted = new List<int>();
}
