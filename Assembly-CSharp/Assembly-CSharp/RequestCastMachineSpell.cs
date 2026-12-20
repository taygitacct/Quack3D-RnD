using System;

// Token: 0x0200041A RID: 1050
public class RequestCastMachineSpell : Request
{
	// Token: 0x0600208C RID: 8332 RVA: 0x000C8FE0 File Offset: 0x000C71E0
	public RequestCastMachineSpell(int MachineUniqueID, int SpellID)
	{
		this.type = 46;
		this.cmd = 53;
		this.MachineUniqueID = MachineUniqueID;
		this.SpellID = SpellID;
	}

	// Token: 0x04001AF1 RID: 6897
	public int MachineUniqueID;

	// Token: 0x04001AF2 RID: 6898
	public int SpellID;
}
