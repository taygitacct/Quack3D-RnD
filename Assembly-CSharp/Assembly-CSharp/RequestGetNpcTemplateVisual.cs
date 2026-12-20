using System;

// Token: 0x02000400 RID: 1024
public class RequestGetNpcTemplateVisual : Request
{
	// Token: 0x0600206A RID: 8298 RVA: 0x000C8BF0 File Offset: 0x000C6DF0
	public RequestGetNpcTemplateVisual()
	{
		this.type = 46;
		this.cmd = 71;
	}

	// Token: 0x04001AA4 RID: 6820
	public int NpcID;

	// Token: 0x04001AA5 RID: 6821
	public bool Random;

	// Token: 0x04001AA6 RID: 6822
	public bool Prefab;
}
