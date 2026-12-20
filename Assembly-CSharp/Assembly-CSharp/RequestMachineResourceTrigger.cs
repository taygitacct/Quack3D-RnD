using System;

// Token: 0x0200045B RID: 1115
public class RequestMachineResourceTrigger : Request
{
	// Token: 0x060020E2 RID: 8418 RVA: 0x000C9A3A File Offset: 0x000C7C3A
	public RequestMachineResourceTrigger()
	{
		this.type = 19;
		this.cmd = 24;
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x000C9A52 File Offset: 0x000C7C52
	public RequestMachineResourceTrigger(int machineID)
	{
		this.type = 19;
		this.cmd = 24;
		this.machineID = machineID;
	}

	// Token: 0x04001B9B RID: 7067
	public int machineID;
}
