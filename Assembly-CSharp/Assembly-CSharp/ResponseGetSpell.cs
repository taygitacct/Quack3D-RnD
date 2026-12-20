using System;

// Token: 0x020004F0 RID: 1264
public class ResponseGetSpell : Response
{
	// Token: 0x0600219D RID: 8605 RVA: 0x000CB0D3 File Offset: 0x000C92D3
	public ResponseGetSpell(bool Ok, string Message, int SpellID, string Data)
	{
		this.type = 46;
		this.cmd = 42;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
		this.Data = Data;
	}

	// Token: 0x04001E06 RID: 7686
	public bool Ok;

	// Token: 0x04001E07 RID: 7687
	public string Message;

	// Token: 0x04001E08 RID: 7688
	public string Hash;

	// Token: 0x04001E09 RID: 7689
	public int SpellID;

	// Token: 0x04001E0A RID: 7690
	public string Data;
}
