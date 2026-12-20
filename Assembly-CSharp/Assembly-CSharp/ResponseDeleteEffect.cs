using System;

// Token: 0x020004C9 RID: 1225
public class ResponseDeleteEffect : Response
{
	// Token: 0x06002162 RID: 8546 RVA: 0x000CA9E9 File Offset: 0x000C8BE9
	public ResponseDeleteEffect(bool Ok, string Message, int EffectID)
	{
		this.type = 46;
		this.cmd = 60;
		this.Ok = Ok;
		this.Message = Message;
		this.EffectID = EffectID;
	}

	// Token: 0x04001D75 RID: 7541
	public bool Ok;

	// Token: 0x04001D76 RID: 7542
	public string Message;

	// Token: 0x04001D77 RID: 7543
	public int EffectID;
}
