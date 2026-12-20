using System;

// Token: 0x020004CF RID: 1231
public class ResponseDeleteSpell : Response
{
	// Token: 0x06002168 RID: 8552 RVA: 0x000CAACD File Offset: 0x000C8CCD
	public ResponseDeleteSpell(bool Ok, string Message, int SpellID)
	{
		this.type = 46;
		this.cmd = 46;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
	}

	// Token: 0x04001D81 RID: 7553
	public bool Ok;

	// Token: 0x04001D82 RID: 7554
	public string Message;

	// Token: 0x04001D83 RID: 7555
	public int SpellID;
}
