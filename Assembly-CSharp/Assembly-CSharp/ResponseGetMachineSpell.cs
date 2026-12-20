using System;

// Token: 0x020004EF RID: 1263
public class ResponseGetMachineSpell : Response
{
	// Token: 0x0600219C RID: 8604 RVA: 0x000CB09E File Offset: 0x000C929E
	public ResponseGetMachineSpell(bool Ok, string Message, int SpellID, string Data)
	{
		this.type = 46;
		this.cmd = 48;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
		this.Data = Data;
	}

	// Token: 0x04001E01 RID: 7681
	public bool Ok;

	// Token: 0x04001E02 RID: 7682
	public string Message;

	// Token: 0x04001E03 RID: 7683
	public string Hash;

	// Token: 0x04001E04 RID: 7684
	public int SpellID;

	// Token: 0x04001E05 RID: 7685
	public string Data;
}
