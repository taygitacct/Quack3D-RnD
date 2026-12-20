using System;

// Token: 0x02000430 RID: 1072
public class RequestEffectRemove : Request
{
	// Token: 0x060020A6 RID: 8358 RVA: 0x000C93A8 File Offset: 0x000C75A8
	public RequestEffectRemove()
	{
		this.type = 12;
		this.cmd = 9;
	}

	// Token: 0x060020A7 RID: 8359 RVA: 0x000C93C0 File Offset: 0x000C75C0
	public RequestEffectRemove(int effectID)
	{
		this.type = 12;
		this.cmd = 9;
		this.effectID = effectID;
	}

	// Token: 0x04001B55 RID: 6997
	public int effectID;
}
