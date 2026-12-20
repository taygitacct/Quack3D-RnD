using System;

// Token: 0x02000524 RID: 1316
public class ResponseMergeRemove : Response
{
	// Token: 0x060021E3 RID: 8675 RVA: 0x000CB85F File Offset: 0x000C9A5F
	public ResponseMergeRemove()
	{
		this.type = 28;
		this.cmd = 7;
	}

	// Token: 0x04001ED3 RID: 7891
	public int MergeID;
}
