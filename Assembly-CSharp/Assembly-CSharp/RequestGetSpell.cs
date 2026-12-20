using System;

// Token: 0x02000441 RID: 1089
public class RequestGetSpell : Request
{
	// Token: 0x060020BD RID: 8381 RVA: 0x000C95EC File Offset: 0x000C77EC
	public RequestGetSpell(int SpellID)
	{
		this.type = 46;
		this.cmd = 41;
		this.SpellID = SpellID;
	}

	// Token: 0x04001B6F RID: 7023
	public int SpellID;
}
