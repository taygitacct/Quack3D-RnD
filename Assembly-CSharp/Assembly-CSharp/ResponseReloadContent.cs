using System;

// Token: 0x020003F8 RID: 1016
public class ResponseReloadContent : Response
{
	// Token: 0x06002062 RID: 8290 RVA: 0x000C8B12 File Offset: 0x000C6D12
	public ResponseReloadContent()
	{
		this.type = 46;
		this.cmd = 104;
	}

	// Token: 0x04001A87 RID: 6791
	public bool Ok;

	// Token: 0x04001A88 RID: 6792
	public string Message;

	// Token: 0x04001A89 RID: 6793
	public int Seq;
}
