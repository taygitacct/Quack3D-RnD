using System;

// Token: 0x02000523 RID: 1315
public class ResponseMergeAdd : Response
{
	// Token: 0x060021E2 RID: 8674 RVA: 0x000CB848 File Offset: 0x000C9A48
	public ResponseMergeAdd()
	{
		this.type = 28;
		this.cmd = 6;
	}

	// Token: 0x04001ED1 RID: 7889
	public Merge merge;

	// Token: 0x04001ED2 RID: 7890
	public DateTime TSComplete;
}
