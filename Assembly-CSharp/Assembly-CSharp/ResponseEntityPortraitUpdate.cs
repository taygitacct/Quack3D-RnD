using System;

// Token: 0x020004DC RID: 1244
public class ResponseEntityPortraitUpdate : Response
{
	// Token: 0x0600217A RID: 8570 RVA: 0x000CAD7A File Offset: 0x000C8F7A
	public ResponseEntityPortraitUpdate()
	{
		this.type = 17;
		this.cmd = 16;
	}

	// Token: 0x0600217B RID: 8571 RVA: 0x000CAD92 File Offset: 0x000C8F92
	public ResponseEntityPortraitUpdate(int entityID, int portrait)
	{
		this.type = 17;
		this.cmd = 16;
		this.EntityID = entityID;
		this.Portrait = portrait;
	}

	// Token: 0x04001DD0 RID: 7632
	public int EntityID;

	// Token: 0x04001DD1 RID: 7633
	public int Portrait;
}
