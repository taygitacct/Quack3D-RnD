using System;

// Token: 0x02000458 RID: 1112
public class RequestMachineHarpoonSync : Request
{
	// Token: 0x060020DC RID: 8412 RVA: 0x000C9979 File Offset: 0x000C7B79
	public RequestMachineHarpoonSync()
	{
		this.type = 19;
		this.cmd = 14;
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x000C9991 File Offset: 0x000C7B91
	public RequestMachineHarpoonSync(int machineID, float verticalRotation, float horizontalRotation)
	{
		this.type = 19;
		this.cmd = 14;
		this.machineID = machineID;
		this.verticalRotation = verticalRotation;
		this.horizontalRotation = horizontalRotation;
	}

	// Token: 0x04001B94 RID: 7060
	public int machineID;

	// Token: 0x04001B95 RID: 7061
	public float verticalRotation;

	// Token: 0x04001B96 RID: 7062
	public float horizontalRotation;
}
