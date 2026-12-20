using System;

// Token: 0x0200055C RID: 1372
public class ResponseSaveMachineSpell : Response
{
	// Token: 0x06002229 RID: 8745 RVA: 0x000CBE29 File Offset: 0x000CA029
	public ResponseSaveMachineSpell(bool Ok, string Message, int SpellID)
	{
		this.type = 46;
		this.cmd = 50;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
	}

	// Token: 0x04001F5F RID: 8031
	public bool Ok;

	// Token: 0x04001F60 RID: 8032
	public string Message;

	// Token: 0x04001F61 RID: 8033
	public string Hash;

	// Token: 0x04001F62 RID: 8034
	public bool Conflict;

	// Token: 0x04001F63 RID: 8035
	public int SpellID;
}
