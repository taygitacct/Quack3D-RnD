using System;

// Token: 0x02000457 RID: 1111
public class RequestMachineHarpoonFire : Request
{
	// Token: 0x060020DA RID: 8410 RVA: 0x000C9942 File Offset: 0x000C7B42
	public RequestMachineHarpoonFire()
	{
		this.type = 19;
		this.cmd = 15;
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x000C995A File Offset: 0x000C7B5A
	public RequestMachineHarpoonFire(int machineID)
	{
		this.type = 19;
		this.cmd = 15;
		this.machineID = machineID;
	}

	// Token: 0x04001B93 RID: 7059
	public int machineID;
}
