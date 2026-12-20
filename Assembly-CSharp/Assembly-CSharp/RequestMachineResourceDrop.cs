using System;

// Token: 0x0200045A RID: 1114
public class RequestMachineResourceDrop : Request
{
	// Token: 0x060020E0 RID: 8416 RVA: 0x000C9A03 File Offset: 0x000C7C03
	public RequestMachineResourceDrop()
	{
		this.type = 19;
		this.cmd = 20;
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x000C9A1B File Offset: 0x000C7C1B
	public RequestMachineResourceDrop(int machineID)
	{
		this.type = 19;
		this.cmd = 20;
		this.MachineID = machineID;
	}

	// Token: 0x04001B9A RID: 7066
	public int MachineID;
}
