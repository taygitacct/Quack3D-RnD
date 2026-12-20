using System;

// Token: 0x0200055D RID: 1373
public class ResponseSaveSpell : Response
{
	// Token: 0x0600222A RID: 8746 RVA: 0x000CBE56 File Offset: 0x000CA056
	public ResponseSaveSpell(bool Ok, string Message, int SpellID)
	{
		this.type = 46;
		this.cmd = 44;
		this.Ok = Ok;
		this.Message = Message;
		this.SpellID = SpellID;
	}

	// Token: 0x04001F64 RID: 8036
	public bool Ok;

	// Token: 0x04001F65 RID: 8037
	public string Message;

	// Token: 0x04001F66 RID: 8038
	public string Hash;

	// Token: 0x04001F67 RID: 8039
	public bool Conflict;

	// Token: 0x04001F68 RID: 8040
	public int SpellID;
}
