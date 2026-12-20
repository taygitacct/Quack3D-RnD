using System;

// Token: 0x020004EE RID: 1262
public class ResponseGetEffect : Response
{
	// Token: 0x0600219B RID: 8603 RVA: 0x000CB069 File Offset: 0x000C9269
	public ResponseGetEffect(bool Ok, string Message, int EffectID, string Data)
	{
		this.type = 46;
		this.cmd = 56;
		this.Ok = Ok;
		this.Message = Message;
		this.EffectID = EffectID;
		this.Data = Data;
	}

	// Token: 0x04001DFC RID: 7676
	public bool Ok;

	// Token: 0x04001DFD RID: 7677
	public string Message;

	// Token: 0x04001DFE RID: 7678
	public string Hash;

	// Token: 0x04001DFF RID: 7679
	public int EffectID;

	// Token: 0x04001E00 RID: 7680
	public string Data;
}
