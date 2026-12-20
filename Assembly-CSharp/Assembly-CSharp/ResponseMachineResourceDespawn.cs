using System;

// Token: 0x02000518 RID: 1304
public class ResponseMachineResourceDespawn : Response
{
	// Token: 0x060021D1 RID: 8657 RVA: 0x000CB605 File Offset: 0x000C9805
	public ResponseMachineResourceDespawn(int machineID)
	{
		this.type = 19;
		this.cmd = 19;
		this.MachineID = machineID;
	}

	// Token: 0x04001EB5 RID: 7861
	public int MachineID;
}
