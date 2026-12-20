using System;

// Token: 0x020004CA RID: 1226
public class ResponseDeleteMachineSpell : Response
{
	// Token: 0x06002163 RID: 8547 RVA: 0x000CAA16 File Offset: 0x000C8C16
	public ResponseDeleteMachineSpell(bool Ok, string Message, int SpellID)
	{
		this.type = 46;
		this.cmd = 52;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
	}

	// Token: 0x04001D78 RID: 7544
	public bool Ok;

	// Token: 0x04001D79 RID: 7545
	public string Message;

	// Token: 0x04001D7A RID: 7546
	public int SpellID;
}
