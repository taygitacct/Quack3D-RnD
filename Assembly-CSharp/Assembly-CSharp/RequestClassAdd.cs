using System;

// Token: 0x0200041D RID: 1053
public class RequestClassAdd : Request
{
	// Token: 0x06002092 RID: 8338 RVA: 0x000C9076 File Offset: 0x000C7276
	public RequestClassAdd()
	{
		this.type = 26;
		this.cmd = 1;
	}

	// Token: 0x04001AF9 RID: 6905
	public int ClassID;
}
