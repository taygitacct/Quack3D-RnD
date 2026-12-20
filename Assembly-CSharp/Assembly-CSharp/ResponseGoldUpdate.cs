using System;

// Token: 0x020004F1 RID: 1265
public class ResponseGoldUpdate : Response
{
	// Token: 0x0600219E RID: 8606 RVA: 0x000CB108 File Offset: 0x000C9308
	public ResponseGoldUpdate()
	{
		this.type = 17;
		this.cmd = 8;
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x000CB11F File Offset: 0x000C931F
	public ResponseGoldUpdate(int gold)
	{
		this.type = 17;
		this.cmd = 8;
		this.Gold = gold;
	}

	// Token: 0x04001E0B RID: 7691
	public int Gold;
}
