using System;

// Token: 0x02000459 RID: 1113
public class RequestMachineResourceCollect : Request
{
	// Token: 0x060020DE RID: 8414 RVA: 0x000C99BE File Offset: 0x000C7BBE
	public RequestMachineResourceCollect()
	{
		this.type = 19;
		this.cmd = 18;
	}

	// Token: 0x060020DF RID: 8415 RVA: 0x000C99D6 File Offset: 0x000C7BD6
	public RequestMachineResourceCollect(int machineID, int primaryItemID, int rareItemID)
	{
		this.type = 19;
		this.cmd = 18;
		this.MachineID = machineID;
		this.PrimaryItemID = primaryItemID;
		this.RareItemID = rareItemID;
	}

	// Token: 0x04001B97 RID: 7063
	public int MachineID;

	// Token: 0x04001B98 RID: 7064
	public int PrimaryItemID;

	// Token: 0x04001B99 RID: 7065
	public int RareItemID;
}
