using System;

// Token: 0x020004C1 RID: 1217
public class ResponseClassAdd : Response
{
	// Token: 0x0600215A RID: 8538 RVA: 0x000CA902 File Offset: 0x000C8B02
	public ResponseClassAdd()
	{
		this.type = 26;
		this.cmd = 1;
	}

	// Token: 0x04001D31 RID: 7473
	public int ClassID;

	// Token: 0x04001D32 RID: 7474
	public CharClass charClass;
}
