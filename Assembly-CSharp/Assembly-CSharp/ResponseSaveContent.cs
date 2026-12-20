using System;
using System.Collections.Generic;

// Token: 0x020003F2 RID: 1010
public class ResponseSaveContent : Response
{
	// Token: 0x0600205C RID: 8284 RVA: 0x000C89E5 File Offset: 0x000C6BE5
	public ResponseSaveContent()
	{
		this.type = 46;
		this.cmd = 98;
	}

	// Token: 0x04001A6D RID: 6765
	public bool Ok;

	// Token: 0x04001A6E RID: 6766
	public string Message;

	// Token: 0x04001A6F RID: 6767
	public string Kind;

	// Token: 0x04001A70 RID: 6768
	public int Seq;

	// Token: 0x04001A71 RID: 6769
	public List<ComContentResult> Results = new List<ComContentResult>();
}
