using System;

// Token: 0x02000440 RID: 1088
public class RequestGetMachineSpell : Request
{
	// Token: 0x060020BC RID: 8380 RVA: 0x000C95CD File Offset: 0x000C77CD
	public RequestGetMachineSpell(int SpellID)
	{
		this.type = 46;
		this.cmd = 47;
		this.SpellID = SpellID;
	}

	// Token: 0x04001B6E RID: 7022
	public int SpellID;
}
