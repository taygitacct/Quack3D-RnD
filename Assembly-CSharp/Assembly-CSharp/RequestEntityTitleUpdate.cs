using System;

// Token: 0x02000436 RID: 1078
public class RequestEntityTitleUpdate : Request
{
	// Token: 0x060020B0 RID: 8368 RVA: 0x000C948C File Offset: 0x000C768C
	public RequestEntityTitleUpdate()
	{
		this.type = 17;
		this.cmd = 17;
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x000C94A4 File Offset: 0x000C76A4
	public RequestEntityTitleUpdate(int title)
	{
		this.type = 17;
		this.cmd = 17;
		this.Title = title;
	}

	// Token: 0x04001B5A RID: 7002
	public int Title;
}
