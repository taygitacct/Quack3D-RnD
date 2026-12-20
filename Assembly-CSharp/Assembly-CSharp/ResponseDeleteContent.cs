using System;
using System.Collections.Generic;

// Token: 0x020003F4 RID: 1012
public class ResponseDeleteContent : Response
{
	// Token: 0x0600205E RID: 8286 RVA: 0x000C8A65 File Offset: 0x000C6C65
	public ResponseDeleteContent()
	{
		this.type = 46;
		this.cmd = 100;
	}

	// Token: 0x04001A78 RID: 6776
	public bool Ok;

	// Token: 0x04001A79 RID: 6777
	public string Message;

	// Token: 0x04001A7A RID: 6778
	public string Kind;

	// Token: 0x04001A7B RID: 6779
	public int Seq;

	// Token: 0x04001A7C RID: 6780
	public List<ComContentResult> Results = new List<ComContentResult>();
}
