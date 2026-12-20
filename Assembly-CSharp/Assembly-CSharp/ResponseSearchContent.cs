using System;

// Token: 0x020003F0 RID: 1008
public class ResponseSearchContent : Response
{
	// Token: 0x0600205A RID: 8282 RVA: 0x000C8970 File Offset: 0x000C6B70
	public ResponseSearchContent()
	{
		this.type = 46;
		this.cmd = 96;
	}

	// Token: 0x04001A5F RID: 6751
	public bool Ok;

	// Token: 0x04001A60 RID: 6752
	public string Message;

	// Token: 0x04001A61 RID: 6753
	public string Kind;

	// Token: 0x04001A62 RID: 6754
	public int Seq;

	// Token: 0x04001A63 RID: 6755
	public int Total;

	// Token: 0x04001A64 RID: 6756
	public int Page;

	// Token: 0x04001A65 RID: 6757
	public int PageSize;

	// Token: 0x04001A66 RID: 6758
	public string Data;
}
