using System;

// Token: 0x02000513 RID: 1299
public class ResponseMachineHarpoonFire : Response
{
	// Token: 0x060021C9 RID: 8649 RVA: 0x000CB4D3 File Offset: 0x000C96D3
	public ResponseMachineHarpoonFire()
	{
		this.type = 19;
		this.cmd = 15;
	}

	// Token: 0x060021CA RID: 8650 RVA: 0x000CB4EB File Offset: 0x000C96EB
	public ResponseMachineHarpoonFire(int machineID)
	{
		this.type = 19;
		this.cmd = 15;
		this.machineID = machineID;
	}

	// Token: 0x04001EA7 RID: 7847
	public int machineID;
}
