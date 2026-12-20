using System;

// Token: 0x0200043F RID: 1087
public class RequestGetEffect : Request
{
	// Token: 0x060020BB RID: 8379 RVA: 0x000C95AE File Offset: 0x000C77AE
	public RequestGetEffect(int EffectID)
	{
		this.type = 46;
		this.cmd = 55;
		this.EffectID = EffectID;
	}

	// Token: 0x04001B6D RID: 7021
	public int EffectID;
}
