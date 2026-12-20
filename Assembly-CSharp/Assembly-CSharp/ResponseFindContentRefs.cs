using System;

// Token: 0x020003F6 RID: 1014
public class ResponseFindContentRefs : Response
{
	// Token: 0x06002060 RID: 8288 RVA: 0x000C8AD4 File Offset: 0x000C6CD4
	public ResponseFindContentRefs()
	{
		this.type = 46;
		this.cmd = 102;
	}

	// Token: 0x04001A80 RID: 6784
	public bool Ok;

	// Token: 0x04001A81 RID: 6785
	public string Message;

	// Token: 0x04001A82 RID: 6786
	public string Kind;

	// Token: 0x04001A83 RID: 6787
	public int Seq;

	// Token: 0x04001A84 RID: 6788
	public string Data;
}
