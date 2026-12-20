using System;

// Token: 0x0200055A RID: 1370
public class ResponseSaveEffect : Response
{
	// Token: 0x06002227 RID: 8743 RVA: 0x000CBDE4 File Offset: 0x000C9FE4
	public ResponseSaveEffect(bool Ok, string Message, int EffectID)
	{
		this.type = 46;
		this.cmd = 58;
		this.Ok = Ok;
		this.Message = Message;
		this.EffectID = EffectID;
	}

	// Token: 0x04001F55 RID: 8021
	public bool Ok;

	// Token: 0x04001F56 RID: 8022
	public string Message;

	// Token: 0x04001F57 RID: 8023
	public string Hash;

	// Token: 0x04001F58 RID: 8024
	public bool Conflict;

	// Token: 0x04001F59 RID: 8025
	public int EffectID;
}
