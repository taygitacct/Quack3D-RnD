using System;

// Token: 0x0200051A RID: 1306
public class ResponseMachineResourceInterrupt : Response
{
	// Token: 0x060021D3 RID: 8659 RVA: 0x000CB659 File Offset: 0x000C9859
	public ResponseMachineResourceInterrupt()
	{
		this.type = 19;
		this.cmd = 22;
	}

	// Token: 0x060021D4 RID: 8660 RVA: 0x000CB671 File Offset: 0x000C9871
	public ResponseMachineResourceInterrupt(int machineID)
	{
		this.type = 19;
		this.cmd = 22;
		this.MachineID = machineID;
	}

	// Token: 0x04001EBA RID: 7866
	public int MachineID;
}
