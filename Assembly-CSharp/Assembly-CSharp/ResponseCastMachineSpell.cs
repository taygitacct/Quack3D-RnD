using System;

// Token: 0x020004B5 RID: 1205
public class ResponseCastMachineSpell : Response
{
	// Token: 0x0600214D RID: 8525 RVA: 0x000CA6FC File Offset: 0x000C88FC
	public ResponseCastMachineSpell(bool Ok, string Message, int SpellID)
	{
		this.type = 46;
		this.cmd = 54;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
	}

	// Token: 0x04001CFB RID: 7419
	public bool Ok;

	// Token: 0x04001CFC RID: 7420
	public string Message;

	// Token: 0x04001CFD RID: 7421
	public int SpellID;
}
