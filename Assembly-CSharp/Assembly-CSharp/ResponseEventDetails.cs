using System;

// Token: 0x020004E2 RID: 1250
public class ResponseEventDetails : Response
{
	// Token: 0x06002182 RID: 8578 RVA: 0x000CAE1D File Offset: 0x000C901D
	public ResponseEventDetails()
	{
		this.type = 27;
		this.cmd = 4;
	}

	// Token: 0x04001DE2 RID: 7650
	public float XPMultiplier;

	// Token: 0x04001DE3 RID: 7651
	public float GoldMultiplier;

	// Token: 0x04001DE4 RID: 7652
	public float CXPMultiplier;

	// Token: 0x04001DE5 RID: 7653
	public float DailyQuestMultiplier;

	// Token: 0x04001DE6 RID: 7654
	public float DailyTaskMultiplier;
}
