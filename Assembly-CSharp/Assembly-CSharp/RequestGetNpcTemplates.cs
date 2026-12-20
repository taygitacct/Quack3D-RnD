using System;

// Token: 0x020003FD RID: 1021
public class RequestGetNpcTemplates : Request
{
	// Token: 0x06002067 RID: 8295 RVA: 0x000C8BAD File Offset: 0x000C6DAD
	public RequestGetNpcTemplates()
	{
		this.type = 46;
		this.cmd = 69;
	}

	// Token: 0x04001A9B RID: 6811
	public string Search;

	// Token: 0x04001A9C RID: 6812
	public bool Prefab;
}
